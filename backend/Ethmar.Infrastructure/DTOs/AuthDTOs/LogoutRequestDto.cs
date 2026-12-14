using System.ComponentModel.DataAnnotations;

namespace Ethmar.Infrastructure.DTOs.AuthDTOs
{
    public class LogoutRequestDto
    {
        [Required]
        public string TelegramUsername { get; set; }

        [Required]
        public string RefreshToken { get; set; }
    }
}
