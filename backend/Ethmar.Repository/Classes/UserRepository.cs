using Ethmar.Data;
using Ethmar.Data.Models;
using Ethmar.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ethmar.Repository.Classes
{
    public class UserRepository : IUserRepository
    {
        private readonly EthmarContext _context;

        public UserRepository(EthmarContext context)
        {
            _context = context;
        }
        public async Task<int> AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            if(await _context.SaveChangesAsync() > 0)
            {
                return user.UserId;
            }
            return 0;
        }
        public async Task<bool> DoesUserExistAsync(string telegramUsername) =>
            await _context.Users.AnyAsync(u => u.TelegramUsername == telegramUsername);

        public async Task<bool> DoesUserExistAsync(int userId) =>
            await _context.Users.AnyAsync(u => u.UserId == userId);

        public async Task<User> GetUserByIdAsync(int userId) =>
            await _context.Users.FindAsync(userId);

        public async Task<bool> UpdatePasswordAsync(int userId, string newPassword)
        {
            User user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.PasswordHash = newPassword;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            User userToUpdate = await _context.Users.FindAsync(user.UserId);

            if (userToUpdate == null) return false;

            userToUpdate.FirstName = user.FirstName;
            userToUpdate.LastName = user.LastName;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool?> UpdateTelegramUsernameAsync(int userId, string newTelegramUsername)
        {
            if(_context.Users.Any(u => u.TelegramUsername == newTelegramUsername
            && u.UserId != userId))
            {
                return null; // Username already exists
            }

            User user = await _context.Users.FindAsync(userId);

            if(user == null) return false; // User does not exist

            user.TelegramUsername = newTelegramUsername;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<User?> GetUserByTelegramUsernameAsync(string telegramUsername) =>
            await _context.Users.SingleOrDefaultAsync(u => u.TelegramUsername == telegramUsername);
    }
}
