using Ethmar.Infrastructure.DTOs.ActivityDTOs;

namespace Ethmar.Services.Interfaces
{
    public interface IUserActivityLogService
    {
        //public Task<bool?>AddActivityToUserAsync(AddActivityToUserDto addActivityToUserDto);

        public Task<bool?> UpdateUserActivityStatusAsync(UpdateUserActivityStatusDto updateUserActivityStatusDto);

        public Task<byte?> GetUserPointsForDateAsync(int userId, DateOnly date);

        public Task<short?> GetUserPointsForRangeAsync(int userId, DateOnly startDate, DateOnly endDate);
    }
}
