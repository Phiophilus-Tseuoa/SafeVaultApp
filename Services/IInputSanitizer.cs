// Services/IInputSanitizer.cs
public interface IInputSanitizer
{
    string SanitizeUsername(string input);
    string SanitizeEmail(string input);
}
