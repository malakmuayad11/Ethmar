using Ethmar.Data;
using Ethmar.Data.Models;
using Ethmar.Repository.Interfaces;

namespace Ethmar.Repository.Classes
{
    public class UserTokenRepository : IUserTokenRepository
    {
        private readonly EthmarContext _context;
        public UserTokenRepository(EthmarContext context)
        {
            _context = context;
        }
        public async Task<bool?> LoginAsync(int userId, string refreshTokenHash, DateTime refreshTokenExpiresAt)
        {
            Token token = new Token
            {
                UserId = userId,
                RefreshTokenHash = refreshTokenHash,
                ExpiresAt = refreshTokenExpiresAt,
                RevokedAt = null
            };

            await _context.Tokens.AddAsync(token);

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
