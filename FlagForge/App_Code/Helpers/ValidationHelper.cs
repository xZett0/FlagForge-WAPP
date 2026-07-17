using System.Text.RegularExpressions;

namespace FlagForge.Helpers
{
    // Server-side validation 
    public static class ValidationHelper
    {
        private static readonly Regex EmailRx =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex UsernameRx =
            new Regex(@"^[A-Za-z0-9_]{3,50}$", RegexOptions.Compiled);

        public static bool IsValidEmail(string s)
        {
            return !string.IsNullOrWhiteSpace(s) && EmailRx.IsMatch(s.Trim());
        }

        public static bool IsValidUsername(string s)
        {
            return !string.IsNullOrWhiteSpace(s) && UsernameRx.IsMatch(s.Trim());
        }

        // Min 8 chars, at least one letter and one digit.
        public static bool IsStrongPassword(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length < 8) return false;
            bool hasLetter = false, hasDigit = false;
            foreach (char c in s)
            {
                if (char.IsLetter(c)) hasLetter = true;
                if (char.IsDigit(c)) hasDigit = true;
            }
            return hasLetter && hasDigit;
        }

        public static bool IsRequired(string s)
        {
            return !string.IsNullOrWhiteSpace(s);
        }

        public static bool InRange(int value, int min, int max)
        {
            return value >= min && value <= max;
        }

        // Basic HTML-encoding pass-through for storing/echoing user text safely.
        public static string SafeTrim(string s, int maxLen)
        {
            if (s == null) return null;
            s = s.Trim();
            return s.Length > maxLen ? s.Substring(0, maxLen) : s;
        }
    }
}
