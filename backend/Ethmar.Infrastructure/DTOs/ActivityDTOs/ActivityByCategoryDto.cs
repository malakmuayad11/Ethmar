namespace Ethmar.Infrastructure.DTOs.ActivityDTOs
{
    public class ActivityByCategoryDto
    {
        public string Category { get; set; }
        public List<ActivityDto> Activities { get; set; }
    }
}
