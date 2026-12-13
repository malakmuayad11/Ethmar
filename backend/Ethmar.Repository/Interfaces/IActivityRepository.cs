using Ethmar.Infrastructure.DTOs.ActivityDTOs;

namespace Ethmar.Repository.Interfaces
{
    public interface IActivityRepository
    {
        public Task<List<ActivityByCategoryDto>> GetActivitiesByCategoriesAsync();
        public Task<bool> DoesActivityExistAsync(int activityId);   
    }
}
