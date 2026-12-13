using Ethmar.Infrastructure.DTOs.ActivityDTOs;

namespace Ethmar.Services.Interfaces
{
    public interface IActivityService
    {
        public Task<List<ActivityByCategoryDto>> GetActivitiesByCategoriesAsync();
    }
}
