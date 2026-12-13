namespace Ethmar.Services.Interfaces
{
    public interface IHashService
    {
        public string HashToken(string token);
        public bool VerifyPassword(string password, string hash);
    }
}
