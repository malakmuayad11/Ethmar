using Ethmar.Infrastructure.DTOs.ActivityDTOs;
using Ethmar.Repository.Interfaces;
using Ethmar.Services.Interfaces;

namespace Ethmar.Services.Classes
{
    public class ActivityService : IActivityService
    {
        private readonly IActivityRepository _activityRepository;

        public ActivityService(IActivityRepository activityRepository)
        {
            _activityRepository = activityRepository;
        }

        public async Task<List<ActivityByCategoryDto>> GetActivitiesByCategoriesAsync() =>
            await _activityRepository.GetActivitiesByCategoriesAsync();
    }
}
