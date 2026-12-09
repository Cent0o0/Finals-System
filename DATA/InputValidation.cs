using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Barangay_E_Service_System.DATA
{
    internal static class InputValidation
    {
        internal const int AccountTextLimit = 255;

        internal static bool IsName(string value)
        {
            return value.Length <= 50 &&
                Regex.IsMatch(value, @"\A\p{L}[\p{L}\p{M}]*(?:[ '\u2019-]+\p{L}[\p{L}\p{M}]*)*\z");
        }

        internal static bool IsSuffix(string value)
        {
            return value.Length == 0 || (value.Length <= 10 &&
                Regex.IsMatch(value, @"\A[A-Za-z0-9]+[A-Za-z0-9. ]*\z"));
        }

        internal static bool IsContactNumber(string value)
        {
            return Regex.IsMatch(value, @"\A09[0-9]{9}\z");
        }

        internal static bool IsEmail(string value)
        {
            return value.Length <= AccountTextLimit && !value.Any(char.IsWhiteSpace) &&
                MailAddress.TryCreate(value, out MailAddress? address) &&
                string.Equals(address.Address, value, StringComparison.Ordinal) &&
                address.Host.Contains('.');
        }

        internal static bool IsOtp(string value)
        {
            return Regex.IsMatch(value, @"\A[0-9]{6}\z");
        }

        internal static string? PasswordError(string password, string confirmation)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmation))
                return "Enter and confirm your password.";
            if (password.Length < 8)
                return "Password must be at least 8 characters.";
            if (System.Text.Encoding.UTF8.GetByteCount(password) > AccountTextLimit)
                return "The password is too long. Use a shorter password.";
            if (!password.Any(character => char.IsPunctuation(character) || char.IsSymbol(character)))
                return "Password must contain at least one symbol.";
            if (password != confirmation)
                return "Passwords do not match.";
            return null;
        }
    }
}

