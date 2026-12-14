using Ethmar.Infrastructure.DTOs.UserDTOs;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;

namespace Ethmar.Services.Interfaces
{
    public interface ITokenService
    {
        public string GenerateRefreshToken();

        public JwtSecurityToken GenerateJwtToken(LoginUserDto loginUserDto, IConfiguration Configuration);
    }
}
