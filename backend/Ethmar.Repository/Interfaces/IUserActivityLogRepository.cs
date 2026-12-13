namespace Ethmar.Repository.Interfaces
{
    public interface IUserActivityLogRepository
    {
        //public Task<bool?>AddActivityToUser(int userId, int activityId);
        public Task<bool?>UpdateUserActivityStatus(int userId, int activityId, bool isDone, DateOnly date);
        public Task<byte>GetUserPointsForDate(int userId, DateOnly date);
        public Task<short>GetUserPointsForRange(int userId, DateOnly startDate, DateOnly endDate);
    }
}
