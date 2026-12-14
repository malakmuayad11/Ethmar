using Ethmar.Infrastructure.DTOs.AuthDTOs;
using Ethmar.Repository.Interfaces;
using Ethmar.Services.Interfaces;

namespace Ethmar.Services.Classes
{
    public class UserTokenService : IUserTokenService
    {
        private readonly IUserTokenRepository _userTokenRepository;
        private readonly IHashService _hashService;
        private readonly IUserRepository _userRepository;

        public UserTokenService(IUserTokenRepository usersTokensRepository,
            IHashService hashService, IUserRepository userRepository)
        {
            _userTokenRepository = usersTokensRepository;
            _hashService = hashService;
            _userRepository = userRepository;
        }
        public async Task<bool?> LoginAsync(int userId, string refreshToken, DateTime refreshTokenExpiresAt) 
        {
            if(! await _userRepository.DoesUserExistAsync(userId))
            {
                return null;
            }

            return await _userTokenRepository.LoginAsync(userId, _hashService.HashToken(refreshToken), refreshTokenExpiresAt);
        }

        public async Task<TokenDto> GetTokenDataForUserAsync(int userId)
        {
            (DateTime? expiresAt, DateTime? revokedAt, string hash) result =
                await _userTokenRepository.GetTokenDataForUserAsync(userId);

            if (result is (null, null, null))
                return null;

            return new TokenDto
            {
                ExpiresAt = result.expiresAt,
                RevokedAt = result.revokedAt,
                Hash = result.hash
            };
        }

        public async Task<bool?> RefreshAsync(int userId, string refreshToken, DateTime refreshTokenExpiresAt) =>
            await _userTokenRepository.RefreshAsync(userId, _hashService.HashToken(refreshToken), refreshTokenExpiresAt);

        public async Task<string> GetRefreshTokenHashForUserAsync(int userId) =>
            await _userTokenRepository.GetRefreshTokenHashForUserAsync(userId);

        public async Task<bool?> LogoutAsync(int userId, DateTime refreshTokenRevokedAt) =>
            await _userTokenRepository.LogoutAsync(userId, refreshTokenRevokedAt);
    }
}
