using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;

public class TokenService : ITokenService
{
    private readonly string _key;
    private readonly string _issuer;

    public TokenService(string key, string issuer)
    {
        _key = key;
        _issuer = issuer;
    }

    public string CreateAccessToken(User user, IEnumerable<System.Security.Claims.Claim> additionalClaims, out DateTime expires)
    {
        var claims = new List<System.Security.Claims.Claim>
        {
            new System.Security.Claims.Claim("sub", user.UserName),
            new System.Security.Claims.Claim("role", user.Role)
        };
        claims.AddRange(additionalClaims);

        var keyBytes = Encoding.UTF8.GetBytes(_key);
        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: null,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature)
        );

        expires = token.ValidTo;
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public RefreshToken CreateRefreshToken()
    {
        var rt = new RefreshToken
        {
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            Expires = DateTime.UtcNow.AddDays(30),
            Created = DateTime.UtcNow
        };
        return rt;
    }
}
