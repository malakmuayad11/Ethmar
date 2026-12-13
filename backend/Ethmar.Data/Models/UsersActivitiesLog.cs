namespace Ethmar.Data.Models;

public partial class UsersActivitiesLog
{
    public int LogId { get; set; }

    public int UserId { get; set; }

    public int ActivityId { get; set; }

    public DateOnly Date { get; set; }

    public bool IsDone { get; set; }

    public virtual Activity Activity { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
