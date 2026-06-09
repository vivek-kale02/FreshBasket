using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FreshBasket.Models;
using Microsoft.IdentityModel.Tokens;

namespace FreshBasket.Security
{
    public class JwtHelper
    {
        private readonly IConfiguration _configuration;

        public JwtHelper(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(
                    "userId",
                    user.Id.ToString()),

                new Claim(
                    "email",
                    user.Email),

                new Claim(
                    "role",
                    user.Role?.ToString()
                        ?? "CUSTOMER")
            };

            var key =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        _configuration["Jwt:Key"]!));

            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var token =
                new JwtSecurityToken(
                    issuer:
                        _configuration["Jwt:Issuer"],

                    audience:
                        _configuration["Jwt:Audience"],

                    claims: claims,

                    expires:
                        DateTime.UtcNow
                            .AddHours(2),

                    signingCredentials:
                        credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}