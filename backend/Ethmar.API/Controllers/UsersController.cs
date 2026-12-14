using Microsoft.AspNetCore.Mvc;
using Ethmar.Services.Interfaces;
using Ethmar.Infrastructure.DTOs.UserDTOs;
using Microsoft.AspNetCore.Authorization;

namespace Ethmar.API.Controllers
{
    [Authorize]
    [Route("api/ethmar/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{userId}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserDto?>> GetUserByIdAsync(int userId)
        {
            UserDto userDto = await _userService.GetUserByIdAsync(userId);

            if(userDto == null)
            {
                return NotFound($"User with ID {userId} not found.");
            }

            return Ok(userDto);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateUserAsync(UpdateUserDto updateUserDto)
        {
            bool? result = await _userService.UpdateUserAsync(updateUserDto);

            if(result == null)
            {
                return NotFound($"User with ID {updateUserDto.UserId} not found.");
            }
            if (result == false)
            {
                return BadRequest("Failed to update user.");
            }
            return Ok(true);
        }

        [HttpPut("update-password")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateUserPasswordAsync(UpdatePasswordDto updatePasswordDto)
        {
            bool? result = await _userService.UpdatePasswordAsync(updatePasswordDto);
            if (result == null)
            {
                return NotFound($"User with ID {updatePasswordDto.UserId} not found.");
            }
            if (result == false)
            {
                return BadRequest("Failed to update user password.");
            }
            return Ok(true);
        }


        [HttpPut("update-telegram-username")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateTelegramUsernameAsync(UpdateTelegramUsernameDto updateTelegramUsernameDto)
        {
            bool? result = await _userService.UpdateTelegramUsernameAsync(updateTelegramUsernameDto);
            if (result == null)
            {
                return BadRequest($"User with Username {updateTelegramUsernameDto.TelegramUsername} already exists.");
            }
            if (result == false)
            {
                return NotFound($"User with ID {updateTelegramUsernameDto.UserId} not found.");
            }
            return Ok(true);
        }
    }
}
