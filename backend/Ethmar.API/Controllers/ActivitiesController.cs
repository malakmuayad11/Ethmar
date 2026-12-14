using Ethmar.Infrastructure.DTOs.ActivityDTOs;
using Ethmar.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Ethmar.API.Controllers
{
    [Route("api/ethmar/activities")]
    [ApiController]
    public class ActivitiesController : ControllerBase
    {
        private readonly IActivityService _activityService;
        private readonly IUserActivityLogService _userActivityLogService;
        private readonly IOwnershipAuthorizationService _ownershipAuthorizationService;

        public ActivitiesController(IActivityService activityService,
            IUserActivityLogService userActivityLogService, IOwnershipAuthorizationService ownershipAuthorizationService)
        {
            _activityService = activityService;
            _userActivityLogService = userActivityLogService;
            _ownershipAuthorizationService = ownershipAuthorizationService;
        }

        [EnableRateLimiting("LightOpsLimiter")]
        [HttpGet("by-categories")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<List<ActivityByCategoryDto>>> GetActivitiesByCategoriesAsync()
        {
            List<ActivityByCategoryDto> activitiesByCategories = await _activityService.GetActivitiesByCategoriesAsync();
            
            if(activitiesByCategories == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving activities.");
            }

            if (!activitiesByCategories.Any())
            {
                return NotFound("No activities found.");
            }

            return Ok(activitiesByCategories);
        }

        //[HttpPost("add-to-user")]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //public async Task<ActionResult<bool?>> AddActivityToUserAsync(AddActivityToUserDto addActivityToUserDto)
        //{
        //    bool? result = await _userActivityLogService.AddActivityToUserAsync(addActivityToUserDto);

        //    if (result == null)
        //    {
        //        return NotFound("User or activity not found.");
        //    }

        //    if(result == false)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while adding the activity to the user.");

        //    }

        //    return Ok(result);
        //}

        [Authorize]
        [EnableRateLimiting("CriticalOpsLimiter")]
        [HttpPut("update-user-activity-status")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<bool?>> UpdateUserActivityStatusAsync(UpdateUserActivityStatusDto updateUserActivityStatusDto)
        {
            if (!await _ownershipAuthorizationService.IsOwnerAsync(User, updateUserActivityStatusDto.UserId))
            {
                return Forbid();
            }

            bool? result = await _userActivityLogService.UpdateUserActivityStatusAsync(updateUserActivityStatusDto);
            if (result == null)
            {
                return NotFound("User not found.");
            }
            if (result == false)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the user activity status.");
            }
            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("LightOpsLimiter")]
        [HttpGet("user-points/{userId}/{date}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<byte?>> GetUserPointsForDateAsync(int userId, DateOnly date)
        {
            if (!await _ownershipAuthorizationService.IsOwnerAsync(User, userId))
            {
                return Forbid();
            }

            byte? points = await _userActivityLogService.GetUserPointsForDateAsync(userId, date);
            if (points == null)
            {
                return NotFound("User or activity not found.");
            }
            return Ok(points);
        }

        [Authorize]
        [EnableRateLimiting("LightOpsLimiter")]
        [HttpGet("user-points-range/{userId}/{startDate}/{endDate}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<short?>> GetUserPointsForRangeAsync(int userId, DateOnly startDate, DateOnly endDate)
        {
            if(!await _ownershipAuthorizationService.IsOwnerAsync(User, userId))
            {
                return Forbid();
            }

            if (endDate < startDate)
            {
                return BadRequest("End date cannot be earlier than start date.");
            }

            short? points = await _userActivityLogService.GetUserPointsForRangeAsync(userId, startDate, endDate);
            if (points == null)
            {
                return NotFound("User not found.");
            }
            return Ok(points);
        }
    }
}
