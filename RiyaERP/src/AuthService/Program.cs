using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AuthDb")));

// JWT Authentication - demo symmetric key
var key = builder.Configuration["Jwt:Key"] ?? "supersecretkey_demo_please_change";
var issuer = builder.Configuration["Jwt:Issuer"] ?? "RiyaERP";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdmin", policy => policy.RequireRole("Admin", "SuperAdmin"));
});

// Password hasher and token services
builder.Services.AddScoped<Microsoft.AspNetCore.Identity.IPasswordHasher<User>, Microsoft.AspNetCore.Identity.PasswordHasher<User>>();
builder.Services.AddSingleton<ITokenService>(new TokenService(key, issuer));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Minimal token endpoint for demo purposes
app.MapPost("/token", async (AuthDbContext db, LoginRequest req) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.UserName == req.UserName && !u.IsDeleted);
    if (user == null) return Results.Unauthorized();

    // NOTE: This demo stores plain password; in production use hashed passwords and a proper validator
    if (user.PasswordHash != req.Password) return Results.Unauthorized();

    var claims = new[] { new System.Security.Claims.Claim("sub", user.UserName), new System.Security.Claims.Claim("role", user.Role) };

    var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
    var keyBytes = Encoding.UTF8.GetBytes(key);
    var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
        issuer: issuer,
        audience: null,
        claims: claims,
        expires: DateTime.UtcNow.AddHours(8),
        signingCredentials: new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature)
    );

    var tokenString = tokenHandler.WriteToken(token);
    return Results.Ok(new { token = tokenString });
});

// Seed minimal admin user if none exists
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.IPasswordHasher<User>>();
    // Apply migrations
    db.Database.Migrate();

    if (!db.Users.Any())
    {
        var admin = new User { UserName = "superadmin", Role = "SuperAdmin", Branch = null };
        admin.PasswordHash = hasher.HashPassword(admin, "ChangeMe@123");
        db.Users.Add(admin);
        db.SaveChanges();
    }
}

app.Run();

public class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
}

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = default!;
    public string PasswordHash { get; set; } = default!; // stores hashed password
    public string Role { get; set; } = "Employee";
    public string? Branch { get; set; }
    public bool IsDeleted { get; set; }
}

public record LoginRequest(string UserName, string Password);
