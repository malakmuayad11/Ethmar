namespace Ethmar.Data.Models;

public partial class Activity
{
    public int ActivityId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public byte Points { get; set; }

    public int CategoryId { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<UsersActivitiesLog> UsersActivitiesLogs { get; set; } = new List<UsersActivitiesLog>();
}
