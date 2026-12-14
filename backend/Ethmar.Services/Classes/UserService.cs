using Ethmar.Data.Models;
using Ethmar.Infrastructure.DTOs.UserDTOs;
using Ethmar.Repository.Interfaces;
using Ethmar.Services.Interfaces;

namespace Ethmar.Services.Classes
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IHashService _hashService;
        public UserService(IUserRepository userRepository, IHashService hashService)
        {
            _userRepository = userRepository;
            _hashService = hashService;
        }

        public async Task<int?> AddUserAsync(AddUserDto addUserDto)
        {
            if (await _userRepository.DoesUserExistAsync(addUserDto.TelegramUsername))
                return null; // User already exists

            User user = new User
            {
                FirstName = addUserDto.FirstName,
                LastName = addUserDto.LastName,
                TelegramUsername = addUserDto.TelegramUsername,
                PasswordHash = _hashService.HashToken(addUserDto.Password)
            };

            return await _userRepository.AddUserAsync(user);
        }

        public async Task<UserDto?> GetUserByIdAsync(int userId)
        {
            User user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null) return null; // User not found

            return new UserDto
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                TelegramUsername = user.TelegramUsername
            };
        }

        public async Task<bool?> UpdatePasswordAsync(UpdatePasswordDto updatePasswordDto)
        {
            if(!await _userRepository.DoesUserExistAsync(updatePasswordDto.UserId))
                return null; // User does not exist
            return await _userRepository.UpdatePasswordAsync(updatePasswordDto.UserId, _hashService.HashToken(updatePasswordDto.NewPassword));
        }

        public async Task<bool?> UpdateUserAsync(UpdateUserDto updateUserDto)
        {
            if(!await _userRepository.DoesUserExistAsync(updateUserDto.UserId))
                return null; // User does not exist
            
            User newUser = new User
            {
                UserId = updateUserDto.UserId,
                FirstName = updateUserDto.FirstName,
                LastName = updateUserDto.LastName
            };

            return await _userRepository.UpdateUserAsync(newUser);
        }

        public async Task<bool?> UpdateTelegramUsernameAsync(UpdateTelegramUsernameDto updateTelegramUsernameDto) =>
            await _userRepository.UpdateTelegramUsernameAsync(updateTelegramUsernameDto.UserId, updateTelegramUsernameDto.TelegramUsername);

        public async Task<LoginUserDto?> FindUserByTelegramUsernameAsync(string telegramUsername)
        {
            User user = await _userRepository.GetUserByTelegramUsernameAsync(telegramUsername);

            if(user == null) return null; // User not found

            return new LoginUserDto
            {
                UserId = user.UserId,
                TelegramUsername = user.TelegramUsername,
                PasswordHash = user.PasswordHash
            };
        }

        public async Task<LoginUserDto?> FindUserByIdAsync(int userId)
        {
            User user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null) return null; // User not found

            return new LoginUserDto
            {
                UserId = user.UserId,
                TelegramUsername = user.TelegramUsername,
                PasswordHash = user.PasswordHash
            };
        }
    }
}
