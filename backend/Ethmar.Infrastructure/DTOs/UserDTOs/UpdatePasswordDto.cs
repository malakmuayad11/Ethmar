using System.ComponentModel.DataAnnotations;
using Ethmar.Infrastructure.Validation;

namespace Ethmar.Infrastructure.DTOs.UserDTOs
{
    public class UpdatePasswordDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "UserId must be greater than 0.")]
        public int UserId { get; set; }

        [Required]
        [RegularExpression(ValidationRules.PASSWORD_REGX,
            ErrorMessage = "Password must contain at least one uppercase letter," +
            " one lowercase letter, one digit, and one special character.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string NewPassword { get; set; }
    }
}
