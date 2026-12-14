using Ethmar.Infrastructure.DTOs.AuthDTOs;

namespace Ethmar.Services.Interfaces
{
    public interface IUserTokenService
    {
        public Task<bool?> LoginAsync(int userId, string refreshToken, DateTime refreshTokenExpiresAt);
        public Task<TokenDto> GetTokenDataForUserAsync(int userId);
        public  Task<bool?> RefreshAsync(int userId, string refreshToken, DateTime refreshTokenExpiresAt);
        public  Task<string> GetRefreshTokenHashForUserAsync(int userId);
        public  Task<bool?> LogoutAsync(int userId, DateTime refreshTokenRevokedAt);
    }
}
