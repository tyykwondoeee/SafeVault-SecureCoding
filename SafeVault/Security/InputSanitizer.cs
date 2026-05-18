using System.Text.RegularExpressions;

public static class InputSanitizer
{
    public static string SanitizeUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username)) return string.Empty;

        // Remove SQL comment markers
        username = username.Replace("--", "");

        // Remove any remaining dangerous characters
        return Regex.Replace(username, @"[^a-zA-Z0-9_\.-]", "");
    }

    public static string SanitizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return string.Empty;

        var cleaned = email.Trim();
        if (!Regex.IsMatch(cleaned, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("Invalid email format.");

        return cleaned;
    }

    public static string EncodeForHtml(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;

        return input
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&#x27;");
    }
}
