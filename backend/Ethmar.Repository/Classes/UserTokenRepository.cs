using Ethmar.Data;
using Ethmar.Data.Models;
using Ethmar.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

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

        public async Task<(DateTime? expiresAt, DateTime? revokedAt, string hash)> GetTokenDataForUserAsync(int userId)
        {
            if (!await _context.Users.AnyAsync(u => u.UserId == userId))
                return (null, null, null);

            var tokenData = await _context.Tokens
                .Where(u => u.UserId == userId)
                .Select(ut => new { ut.ExpiresAt, ut.RevokedAt, ut.RefreshTokenHash })
                .OrderByDescending(ut => ut.ExpiresAt)
                .FirstOrDefaultAsync();

            if (tokenData is null)
                return (null, null, null);

            return (tokenData.ExpiresAt, tokenData.RevokedAt, tokenData.RefreshTokenHash);
        }

        public async Task<bool?> RefreshAsync(int userId, string refreshTokenHash, DateTime refreshTokenExpiresAt)
        {
            Token usersTokens = await _context.Tokens
                .OrderByDescending(ut => ut.ExpiresAt)
                .FirstOrDefaultAsync(ut => ut.UserId == userId);

            if (usersTokens is null)
                return null;

            usersTokens.ExpiresAt = refreshTokenExpiresAt;
            usersTokens.RefreshTokenHash = refreshTokenHash;
            usersTokens.RevokedAt = null;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<string> GetRefreshTokenHashForUserAsync(int userId) =>
             await _context.Tokens
                .Where(ut => ut.UserId == userId)
                .OrderByDescending(ut => ut.ExpiresAt)
                .Select(ut => ut.RefreshTokenHash)
                .FirstOrDefaultAsync();

        public async Task<bool?> LogoutAsync(int userId, DateTime refreshTokenRevokedAt)
        {
            Token usersTokens = await _context.Tokens
                .OrderByDescending(ut => ut.ExpiresAt)
                .FirstOrDefaultAsync(ut => ut.UserId == userId);

            if (usersTokens is null)
                return null;

            usersTokens.RevokedAt = refreshTokenRevokedAt;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
