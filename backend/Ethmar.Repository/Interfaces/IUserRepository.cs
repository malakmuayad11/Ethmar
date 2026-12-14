using Ethmar.Data.Models;

namespace Ethmar.Repository.Interfaces
{
    public interface IUserRepository
    {
        public Task<int> AddUserAsync(User user);
        public Task<bool>UpdateUserAsync(User user);
        public Task<User> GetUserByIdAsync(int userId);
        public Task<bool> UpdatePasswordAsync(int userId, string newPassword);
        public Task<bool> DoesUserExistAsync(string telegramUsername);
        public Task<bool> DoesUserExistAsync(int userId);
        public Task<bool?>UpdateTelegramUsernameAsync(int userId, string newTelegramUsername);
        public Task<User?>GetUserByTelegramUsernameAsync(string telegramUsername);
    }
}
