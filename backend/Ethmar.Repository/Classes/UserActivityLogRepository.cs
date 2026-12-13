using Ethmar.Data;
using Ethmar.Data.Models;
using Ethmar.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ethmar.Repository.Classes
{
    public class UserActivityLogRepository : IUserActivityLogRepository
    {
        private readonly EthmarContext _context;
        public UserActivityLogRepository(EthmarContext context)
        {
            _context = context;
        }

        public async Task<byte> GetUserPointsForDate(int userId, DateOnly date) =>
        (byte)(await _context.Activities
            .Where(a => _context.UsersActivitiesLogs
                .Any(l => l.ActivityId == a.ActivityId
                    && l.UserId == userId
                    && l.IsDone
                    && l.Date == date))
            .SumAsync(a => (int?)a.Points) ?? 0);

        public async Task<short> GetUserPointsForRange(int userId, DateOnly startDate, DateOnly endDate) =>
            (short)(await _context.Activities
            .Where(a => _context.UsersActivitiesLogs
                .Any(l => l.ActivityId == a.ActivityId
                    && l.UserId == userId
                    && l.IsDone
                    && l.Date >= startDate
                    && l.Date <= endDate))
            .SumAsync(a => (int?)a.Points) ?? 0);


        //public async Task<bool?> AddActivityToUser(int userId, int activityId)
        //{
        //    if(await _context.UsersActivitiesLogs
        //        .AnyAsync(ual => ual.UserId == userId
        //    && ual.ActivityId == activityId)) return false;

        //    UsersActivitiesLog userActivityLog = new UsersActivitiesLog
        //    {
        //        UserId = userId,
        //        ActivityId = activityId,
        //        DayNumber = 1,
        //        IsDone = false,
        //    };
        //    await _context.UsersActivitiesLogs.AddAsync(userActivityLog);
        //    return await _context.SaveChangesAsync() > 0;
        //}

        public async Task<bool?> UpdateUserActivityStatus(int userId, int activityId, bool isDone, DateOnly date)
        {
            //if (dayNumber == 1)
            //{
            //    UsersActivitiesLog? userActivityLog = _context.UsersActivitiesLogs
            //        .FirstOrDefault(ual => ual.UserId == userId && ual.ActivityId == activityId && ual.DayNumber == dayNumber);

            //    if (userActivityLog == null)
            //    {
            //        return null;
            //    }

            //    userActivityLog.IsDone = isDone;
            //    return await _context.SaveChangesAsync() > 0;
            //}

            if(await _context.UsersActivitiesLogs.AnyAsync(ual => ual.UserId == userId && ual.ActivityId == activityId && ual.Date == date))
            {
                UsersActivitiesLog userActivityLog = await _context.UsersActivitiesLogs
                    .FirstOrDefaultAsync(ual => ual.UserId == userId && ual.ActivityId == activityId && ual.Date == date);

                userActivityLog.IsDone = isDone;
                return await _context.SaveChangesAsync() > 0;
            }

            UsersActivitiesLog newLog = new UsersActivitiesLog
            {
                UserId = userId,
                ActivityId = activityId,
                Date = date,
                IsDone = isDone
            };
            await _context.UsersActivitiesLogs.AddAsync(newLog);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
