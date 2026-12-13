using Ethmar.Data;
using Ethmar.Infrastructure.DTOs.ActivityDTOs;
using Ethmar.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ethmar.Repository.Classes
{
    public class ActivityRepository : IActivityRepository
    {
        private readonly EthmarContext _context;

        public ActivityRepository(EthmarContext context)
        {
            _context = context;
        }

        public async Task<List<ActivityByCategoryDto>> GetActivitiesByCategoriesAsync()
        {
            List<ActivityDto> activities = await _context.Activities
            .Select(a => new ActivityDto
            {
                Category = a.Category.Title,
                Title = a.Title,
                Description = a.Description,
                Points = a.Points
            })
            .ToListAsync();

            return activities
                .GroupBy(a => a.Category)
                .Select(g => new ActivityByCategoryDto
                {
                    Category = g.Key,
                    Activities = g.ToList()
                })
                .ToList();
        }

        public async Task<bool> DoesActivityExistAsync(int activityId) =>
            await _context.Activities.AnyAsync(a => a.ActivityId == activityId);
    }
}
