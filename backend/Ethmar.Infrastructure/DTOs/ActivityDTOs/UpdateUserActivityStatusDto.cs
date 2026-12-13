using System.ComponentModel.DataAnnotations;

namespace Ethmar.Infrastructure.DTOs.ActivityDTOs
{
    public class UpdateUserActivityStatusDto
    {
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "UserId must be a positive integer.")]
        public int UserId { get; set; }
        
        [Required]
        [Range(1, 19, ErrorMessage = "ActivityId must be between 1 and 19.")]
        public int ActivityId { get; set; }
        
        [Required]
        public bool IsDone { get; set; }

        [Required]
        public DateOnly Date { get; set; }
    }
}
