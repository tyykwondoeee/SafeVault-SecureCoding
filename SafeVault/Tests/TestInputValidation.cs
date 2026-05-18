using NUnit.Framework;
using System;

[TestFixture]
public class TestInputValidation
{
    [Test]
    public void SQLInjection_Sanitize_RemovesMaliciousCharacters()
    {
        var input = "admin'; DROP TABLE Users;--";
        var sanitized = InputSanitizer.SanitizeUsername(input);

        Assert.IsFalse(sanitized.Contains("'"));
        Assert.IsFalse(sanitized.Contains(";"));
        Assert.IsFalse(sanitized.Contains("--"));
    }

    [Test]
    public void XSS_EncodeForHtml_EncodesScriptTags()
    {
        var input = "<script>alert('xss');</script>";
        var encoded = InputSanitizer.EncodeForHtml(input);

        Assert.IsFalse(encoded.Contains("<script>"));
        Assert.IsTrue(encoded.Contains("&lt;script&gt;"));
    }

    [Test]
    public void EmailValidation_InvalidEmail_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
        {
            InputSanitizer.SanitizeEmail("not-an-email");
        });
    }

    [Test]
    public void EmailValidation_ValidEmail_Passes()
    {
        var email = "user@example.com";
        var sanitized = InputSanitizer.SanitizeEmail(email);

        Assert.AreEqual(email, sanitized);
    }
}
