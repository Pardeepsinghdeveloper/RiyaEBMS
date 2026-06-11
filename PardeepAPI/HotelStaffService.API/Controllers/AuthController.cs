using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HotelStaffService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        public AuthController(IConfiguration config) { _config = config; }

        [HttpPost("token")]
        public IActionResult Token([FromBody] LoginModel model)
        {
            // NOTE: production must validate users from DB or identity provider
            if (model.Username == "admin" && model.Password == "admin")
            {
                var token = GenerateToken("Admin");
                return Ok(new { token });
            }
            if (model.Username == "hr" && model.Password == "hr")
            {
                var token = GenerateToken("HR");
                return Ok(new { token });
            }
            if (model.Username == "manager" && model.Password == "manager")
            {
                var token = GenerateToken("Manager");
                return Ok(new { token });
            }
            return Unauthorized();
        }

        private string GenerateToken(string role)
        {
            var jwt = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.GetValue<string>("Key")));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[] {
                new Claim(ClaimTypes.Name, "seeduser"),
                new Claim(ClaimTypes.Role, role)
            };
            var token = new JwtSecurityToken(
                issuer: jwt.GetValue<string>("Issuer"),
                audience: jwt.GetValue<string>("Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(jwt.GetValue<int>("ExpiresInMinutes")),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class LoginModel { public string Username { get; set; } public string Password { get; set; } }
}