namespace Ethmar.Repository.Interfaces
{
    public interface IUserTokenRepository
    {
        public Task<bool?> LoginAsync(int userId, string refreshTokenHash, DateTime refreshTokenExpiresAt);
    }
}
