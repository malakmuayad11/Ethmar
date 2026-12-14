namespace Ethmar.Infrastructure.DTOs.UserDTOs
{
    public class LoginResponseDto
    {
        public int UserId { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}
