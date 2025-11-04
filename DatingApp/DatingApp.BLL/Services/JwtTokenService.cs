using DatingApp.BLL.Interfaces;
using DatingApp.DAL.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DatingApp.BLL.Services
{
    public class JwtTokenService(IConfiguration config) : IJwtTokenService
    {
        public string GenerateToken(User user)
        {
            var jwtTokenKey = config["JwtTokenKey"] ?? throw new Exception("Cannot access JwtTokenKey from appsettings");

            if (jwtTokenKey.Length < 64)
                throw new Exception("Your JwtTokenKey needs to be longer");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtTokenKey));

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Name)
            };

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
