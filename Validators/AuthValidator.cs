using System.Text.RegularExpressions;

namespace NexorHire.Validators;

public static partial class AuthValidator
{
    [GeneratedRegex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$")]
    private static partial Regex PasswordPattern();

    public static bool IsStrongPassword(string password)
    {
        return !string.IsNullOrWhiteSpace(password)
            && PasswordPattern().IsMatch(password);
    }
}
