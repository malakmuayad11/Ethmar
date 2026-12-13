using Ethmar.Infrastructure.DTOs.ActivityDTOs;
using Ethmar.Repository.Interfaces;
using Ethmar.Services.Interfaces;

namespace Ethmar.Services.Classes
{
    public class UserActivityLogService : IUserActivityLogService
    {
        private readonly IUserActivityLogRepository _userActivityLogRepository;
        private readonly IUserRepository _userRepository;
        private readonly IActivityRepository _activityRepository;

        public UserActivityLogService(IUserActivityLogRepository userActivityLogRepository,
            IUserRepository userRepository, IActivityRepository activityRepository)
        {
            _userActivityLogRepository = userActivityLogRepository;
            _userRepository = userRepository;
            _activityRepository = activityRepository;
        }

        public async Task<byte?> GetUserPointsForDateAsync(int userId, DateOnly date)
        {
           if(!await _userRepository.DoesUserExistAsync(userId))
            {
                return null; // User does not exist
            }
            return await _userActivityLogRepository.GetUserPointsForDate(userId, date);
        }

        public async Task<short?> GetUserPointsForRangeAsync(int userId, DateOnly startDate, DateOnly endDate)
        {
           if(!await _userRepository.DoesUserExistAsync(userId))
           {
                return null; // User does not exist
           }
           return await _userActivityLogRepository.GetUserPointsForRange(userId, startDate, endDate);
        }

        //public async Task<bool?> AddActivityToUserAsync(AddActivityToUserDto addActivityToUserDto)
        //{
        //    if(!await _userRepository.DoesUserExistAsync(addActivityToUserDto.UserId))
        //    {
        //        return null; // User does not exist
        //    }

        //    if(!await _activityRepository.DoesActivityExistAsync(addActivityToUserDto.ActivityId))
        //    {
        //        return null; // Activity does not exist
        //    }

        //    // Add the activity to the user activities
        //    return await _userActivityLogRepository.AddActivityToUser(addActivityToUserDto.UserId, addActivityToUserDto.ActivityId);
        //}

        public async Task<bool?> UpdateUserActivityStatusAsync(UpdateUserActivityStatusDto updateUserActivityStatusDto)
        {
            if (!await _userRepository.DoesUserExistAsync(updateUserActivityStatusDto.UserId))
            {
                return null; // User does not exist
            }

            if (!await _activityRepository.DoesActivityExistAsync(updateUserActivityStatusDto.ActivityId))
            {
                return null; // Activity does not exist
            }
            return await _userActivityLogRepository
                .UpdateUserActivityStatus(updateUserActivityStatusDto.UserId,
                updateUserActivityStatusDto.ActivityId, updateUserActivityStatusDto.IsDone, updateUserActivityStatusDto.Date);
        }
    }
}
