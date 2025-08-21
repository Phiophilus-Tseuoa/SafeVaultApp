// Tests/TestInputValidation.cs
using NUnit.Framework;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;

[TestFixture]
public class TestInputValidation
{
    private InputSanitizer _sanitizer = null!;
    private HtmlEncoder _encoder = null!;

    [SetUp]
    public void SetUp()
    {
        _sanitizer = new InputSanitizer();
        _encoder = HtmlEncoder.Default;
    }

    [Test]
    public void TestForSQLInjection()
    {
        var payloads = new[]
        {
            "admin' OR '1'='1",
            "Robert'); DROP TABLE Users;--",
            "\"; EXEC xp_cmdshell('dir');--",
            "abc); DELETE FROM Users WHERE 'a'='a"
        };

        foreach (var p in payloads)
        {
            var s = _sanitizer.SanitizeUsername(p);

            // No quotes, semicolons, parentheses, or double-hyphen sequences should remain
            Assert.That(s, Does.Not.Contain("'"));
            Assert.That(s, Does.Not.Contain("\""));
            Assert.That(s, Does.Not.Contain(";"));
            Assert.That(Regex.IsMatch(s, @"--"), Is.False);
            Assert.That(Regex.IsMatch(s, @"[(){}

\[\]

]"), Is.False);

            // Only allowlisted chars remain
            Assert.That(Regex.IsMatch(s, @"^[\p{L}\p{N}._-]*$"));
        }
    }

    [Test]
    public void TestForXSS()
    {
        var payloads = new[]
        {
            "<script>alert(1)</script>",
            "<img src=x onerror=alert(1)>",
            "<svg onload=alert(1)>",
            "<a href=javascript:alert(1)>click</a>"
        };

        foreach (var p in payloads)
        {
            // Username sanitization removes tag syntax entirely
            var su = _sanitizer.SanitizeUsername(p);
            Assert.That(su, Does.Not.Contain("<"));
            Assert.That(su, Does.Not.Contain(">"));
            Assert.That(Regex.IsMatch(su, @"^[\p{L}\p{N}._-]*$"));

            // Email sanitization strips dangerous characters
            var se = _sanitizer.SanitizeEmail(p);
            Assert.That(se, Does.Not.Contain("<"));
            Assert.That(se, Does.Not.Contain(">"));
            Assert.That(se, Does.Not.Contain("\""));
            Assert.That(se, Does.Not.Contain("'"));

            // Output encoding guarantees safe reflection
            var encoded = _encoder.Encode(p);
            Assert.That(encoded, Does.Not.Contain("<"));
            Assert.That(encoded, Does.Not.Contain(">"));
        }
    }
}
