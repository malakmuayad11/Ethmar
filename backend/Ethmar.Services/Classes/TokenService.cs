using Ethmar.Infrastructure.DTOs.UserDTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Ethmar.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Ethmar.Services.Classes
{
    public class TokenService : ITokenService
    {
        public string GenerateRefreshToken()
        {
            byte[] bytes = new byte[64];
            using RandomNumberGenerator rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        public JwtSecurityToken GenerateJwtToken(LoginUserDto loginUserDto, IConfiguration Configuration)
        {
            Claim[] claims =
            {
                new Claim(ClaimTypes.NameIdentifier, loginUserDto.UserId.ToString()),
            };

            string? secretKey = Configuration["JwtSigningKey"];

            if (string.IsNullOrWhiteSpace(secretKey))
                return null;

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            SigningCredentials creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            return new JwtSecurityToken(
                issuer: "EthmarAPI",
                audience: "EthmarAPIUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );
        }
    }
}
