using Ethmar.Infrastructure.Validation;
using System.ComponentModel.DataAnnotations;

namespace Ethmar.Infrastructure.DTOs.UserDTOs
{
    public class AddUserDto
    {
        [Required]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "First name must be between 1 and 50 characters.")]
        public string FirstName { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Last name must be between 1 and 50 characters.")]
        public string LastName { get; set; }

        [StringLength(32, MinimumLength = 3, ErrorMessage = "Telegram username must be between 3 and 32 characters.")]
        public string TelegramUsername { get; set; }

        [Required]
        [RegularExpression(ValidationRules.PASSWORD_REGX,
            ErrorMessage = "Password must contain at least one uppercase letter," +
            " one lowercase letter, one digit, and one special character.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string Password { get; set; }
    }
}
