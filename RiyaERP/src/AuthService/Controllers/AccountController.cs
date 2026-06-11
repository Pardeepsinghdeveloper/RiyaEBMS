using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly AuthDbContext _db;
    private readonly IPasswordHasher<User> _hasher;
    private readonly ITokenService _tokens;

    public AccountController(AuthDbContext db, IPasswordHasher<User> hasher, ITokenService tokens)
    {
        _db = db;
        _hasher = hasher;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        if (await _db.Users.AnyAsync(u => u.UserName == req.UserName))
            return Conflict("User already exists");

        var user = new User { UserName = req.UserName, Role = req.Role ?? "Employee", Branch = req.Branch };
        user.PasswordHash = _hasher.HashPassword(user, req.Password);
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return CreatedAtAction(null, new { id = user.Id }, null);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == req.UserName && !u.IsDeleted);
        if (user == null) return Unauthorized();

        var res = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
        if (res == PasswordVerificationResult.Failed) return Unauthorized();

        var refresh = _tokens.CreateRefreshToken();
        refresh.CreatedByIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        refresh.Token = refresh.Token;
        _db.RefreshTokens.Add(refresh);
        await _db.SaveChangesAsync();

        var token = _tokens.CreateAccessToken(user, Array.Empty<System.Security.Claims.Claim>(), out var expires);
        return Ok(new AuthResponse { AccessToken = token, AccessTokenExpires = expires, RefreshToken = refresh.Token, RefreshTokenExpires = refresh.Expires });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest req)
    {
        var existing = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == req.RefreshToken);
        if (existing == null || !existing.IsActive) return Unauthorized();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.IsDeleted == false);
        if (user == null) return Unauthorized();

        // revoke old and add new
        existing.Revoked = DateTime.UtcNow;
        existing.RevokedByIp = HttpContext.Connection.RemoteIpAddress?.ToString();

        var newRt = _tokens.CreateRefreshToken();
        newRt.CreatedByIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        _db.RefreshTokens.Add(newRt);

        await _db.SaveChangesAsync();

        var token = _tokens.CreateAccessToken(user, Array.Empty<System.Security.Claims.Claim>(), out var expires);
        return Ok(new AuthResponse { AccessToken = token, AccessTokenExpires = expires, RefreshToken = newRt.Token, RefreshTokenExpires = newRt.Expires });
    }

    [HttpPost("revoke")]
    public async Task<IActionResult> Revoke(RefreshRequest req)
    {
        var existing = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == req.RefreshToken);
        if (existing == null) return NotFound();
        existing.Revoked = DateTime.UtcNow;
        existing.RevokedByIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public record RegisterRequest(string UserName, string Password, string? Role, string? Branch);
public record RefreshRequest(string RefreshToken);
public record AuthResponse(string AccessToken, DateTime AccessTokenExpires, string RefreshToken, DateTime RefreshTokenExpires);
