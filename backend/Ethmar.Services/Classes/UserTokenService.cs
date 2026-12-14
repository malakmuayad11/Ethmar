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
    }
}
