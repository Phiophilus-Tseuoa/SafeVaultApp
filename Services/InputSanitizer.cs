// Services/InputSanitizer.cs
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

public sealed class InputSanitizer : IInputSanitizer
{
    private static readonly Regex ZeroWidth = new(@"\p{Cf}", RegexOptions.Compiled);
    private static readonly Regex Dangerous = new(@"[<>""'`;(){}

\[\]

]", RegexOptions.Compiled);
    private static readonly Regex MultiSpace = new(@"\s{2,}", RegexOptions.Compiled);

    public string SanitizeUsername(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var s = input.Trim()
                     .Normalize(NormalizationForm.FormKC);
        s = ZeroWidth.Replace(s, string.Empty);

        // Remove anything clearly dangerous for identifiers
        s = Dangerous.Replace(s, string.Empty);

        // Keep only letters, numbers, dot, underscore, hyphen
        var builder = new StringBuilder(s.Length);
        foreach (var ch in s)
        {
            if (char.IsLetterOrDigit(ch) || ch is '.' or '_' or '-')
                builder.Append(ch);
        }

        s = builder.ToString();
        return s.Length > 32 ? s[..32] : s;
    }

    public string SanitizeEmail(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var s = input.Trim()
                     .Normalize(NormalizationForm.FormKC);
        s = ZeroWidth.Replace(s, string.Empty);

        // Remove characters commonly used in injection payloads but not valid in emails
        s = Dangerous.Replace(s, string.Empty);

        // Collapse internal whitespace (illegal in normal addresses)
        s = MultiSpace.Replace(s, " ").Replace(" ", string.Empty);
        return s.Length > 254 ? s[..254] : s;
    }
}
