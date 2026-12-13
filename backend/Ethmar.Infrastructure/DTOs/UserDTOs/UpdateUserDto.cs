using System.ComponentModel.DataAnnotations;

namespace Ethmar.Infrastructure.DTOs.UserDTOs
{
    public class UpdateUserDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "UserId must be greater than 0.")]
        public int UserId { get; set; }
        
        [Required]
        [MaxLength(50, ErrorMessage = "First name must not exceed 50 characters.")]
        public string FirstName { get; set; }
        
        [Required]
        [MaxLength(50, ErrorMessage = "Last name must not exceed 50 characters.")]
        public string LastName { get; set; }
    }
}
