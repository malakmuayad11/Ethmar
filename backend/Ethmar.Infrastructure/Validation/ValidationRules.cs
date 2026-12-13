namespace Ethmar.Infrastructure.Validation
{
    public class ValidationRules
    {
        public const string PASSWORD_REGX = @"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[^A-Za-z\d\s]).{8,}$";
    }
}
