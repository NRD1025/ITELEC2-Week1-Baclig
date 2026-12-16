using System.Text;

namespace StudentRecordsSystem;

internal static class AppLogger
{
    public static bool TryWrite(string level, string message, out string error)
    {
        string appDataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "StudentRecordsSystem");

        try
        {
            Directory.CreateDirectory(appDataDirectory);
            string logPath = Path.Combine(appDataDirectory, "app.log");
            string safeMessage = message.Replace('\r', ' ').Replace('\n', ' ');
            string entry = $"{DateTimeOffset.Now:O} | {level} | {Application.ProductVersion} | {safeMessage}{Environment.NewLine}";
            File.AppendAllText(logPath, entry, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            error = string.Empty;
            return true;
        }
        catch (UnauthorizedAccessException exception)
        {
            error = exception.Message;
            return false;
        }
        catch (IOException exception)
        {
            error = exception.Message;
            return false;
        }
    }
}
