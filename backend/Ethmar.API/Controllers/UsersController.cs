using Ethmar.Infrastructure.DTOs.UserDTOs;
using Ethmar.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Ethmar.API.Controllers
{
    [Authorize]
    [Route("api/ethmar/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IOwnershipAuthorizationService _ownershipAuthorizationService;

        public UsersController(IUserService userService, IOwnershipAuthorizationService ownershipAuthorizationService)
        {
            _userService = userService;
            _ownershipAuthorizationService = ownershipAuthorizationService;
        }

        [AllowAnonymous]
        [EnableRateLimiting("CriticalOpsLimiter")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<int?>>AddUserAsync(AddUserDto addUserDto)
        {
            int? result = await _userService.AddUserAsync(addUserDto);

            if(result == null)
            {
                return BadRequest("User with this username already exists.");
            }

            return Ok(result);
        }

        [EnableRateLimiting("LightOpsLimiter")]
        [HttpGet("{userId}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<UserDto?>> GetUserByIdAsync(int userId)
        {
            if (!await _ownershipAuthorizationService.IsOwnerAsync(User, userId))
            {
                return Forbid();
            }

            UserDto userDto = await _userService.GetUserByIdAsync(userId);

            if(userDto == null)
            {
                return NotFound($"User with ID {userId} not found.");
            }

            return Ok(userDto);
        }

        [EnableRateLimiting("CriticalOpsLimiter")]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> UpdateUserAsync(UpdateUserDto updateUserDto)
        {
            if (!await _ownershipAuthorizationService.IsOwnerAsync(User, updateUserDto.UserId))
            {
                return Forbid();
            }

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

        [EnableRateLimiting("AuthLimiter")]
        [HttpPut("update-password")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> UpdateUserPasswordAsync(UpdatePasswordDto updatePasswordDto)
        {
            if (!await _ownershipAuthorizationService.IsOwnerAsync(User, updatePasswordDto.UserId))
            {
                return Forbid();
            }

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

        [EnableRateLimiting("AuthLimiter")]
        [HttpPut("update-telegram-username")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> UpdateTelegramUsernameAsync(UpdateTelegramUsernameDto updateTelegramUsernameDto)
        {
            if (!await _ownershipAuthorizationService.IsOwnerAsync(User, updateTelegramUsernameDto.UserId))
            {
                return Forbid();
            }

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
