using System.ComponentModel.DataAnnotations;

namespace Ethmar.Infrastructure.DTOs.UserDTOs
{
    public class UpdateTelegramUsernameDto
    {
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "UserId must be greater than or equal to 0.")]
        public int UserId { get; set; }
        
        [Required]
        [StringLength(32, MinimumLength = 3, ErrorMessage = "Telegram username must be between 3 and 32 characters.")]
        public string TelegramUsername { get; set; }
    }
}
