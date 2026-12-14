using Ethmar.Infrastructure.DTOs.UserDTOs;

namespace Ethmar.Services.Interfaces
{
    public interface IUserService
    {
        public Task<int?> AddUserAsync(AddUserDto user);
        public Task<bool?>UpdateUserAsync(UpdateUserDto updateUserDto);
        public Task<bool?> UpdatePasswordAsync(UpdatePasswordDto updatePasswordDto);
        public Task<UserDto?> GetUserByIdAsync(int userId);
        public Task<bool?> UpdateTelegramUsernameAsync(UpdateTelegramUsernameDto updateTelegramUsernameDto);
        public Task<LoginUserDto?> FindUserByTelegramUsernameAsync(string telegramUsername);
        public Task<LoginUserDto?> FindUserByIdAsync(int userId );
    }
}
