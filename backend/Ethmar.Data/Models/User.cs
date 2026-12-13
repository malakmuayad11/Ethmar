namespace Ethmar.Data.Models;

public partial class User
{
    public int UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string TelegramUsername { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public virtual ICollection<Token> Tokens { get; set; } = new List<Token>();

    public virtual ICollection<UsersActivitiesLog> UsersActivitiesLogs { get; set; } = new List<UsersActivitiesLog>();
}
