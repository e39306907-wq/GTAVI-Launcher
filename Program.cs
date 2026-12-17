using System.Diagnostics;
using System.Text.Json;

namespace GTAVI;

internal sealed class LauncherSettings
{
    public string? ExecutablePath { get; init; }
    public string? Arguments { get; init; }
    public string? WorkingDirectory { get; init; }
}

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        try
        {
            var settingsPath = Path.Combine(AppContext.BaseDirectory, "launcher.json");

            if (!File.Exists(settingsPath))
            {
                ShowError($"Missing configuration file:{Environment.NewLine}{settingsPath}");
                return;
            }

            var settings = JsonSerializer.Deserialize<LauncherSettings>(
                File.ReadAllText(settingsPath),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var configuredPath = settings?.ExecutablePath?.Trim();
            if (string.IsNullOrWhiteSpace(configuredPath))
            {
                ShowError("launcher.json must contain a valid ExecutablePath.");
                return;
            }

            var executablePath = Environment.ExpandEnvironmentVariables(configuredPath);

            if (Uri.TryCreate(executablePath, UriKind.Absolute, out var uri) && uri.Scheme != "file")
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = executablePath,
                    Arguments = settings?.Arguments ?? string.Empty,
                    UseShellExecute = true
                });
                return;
            }

            executablePath = Path.GetFullPath(executablePath);
            if (!File.Exists(executablePath))
            {
                ShowError($"Game executable not found:{Environment.NewLine}{executablePath}");
                return;
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = executablePath,
                Arguments = settings?.Arguments ?? string.Empty,
                UseShellExecute = true
            };

            var workingDirectory = settings?.WorkingDirectory?.Trim();
            if (!string.IsNullOrWhiteSpace(workingDirectory))
            {
                startInfo.WorkingDirectory = Environment.ExpandEnvironmentVariables(workingDirectory);
            }

            Process.Start(startInfo);
        }
        catch (Exception exception)
        {
            ShowError($"Could not start the game:{Environment.NewLine}{exception.Message}");
        }
    }

    private static void ShowError(string message)
    {
        System.Windows.Forms.MessageBox.Show(
            message,
            "GTAVI Launcher",
            System.Windows.Forms.MessageBoxButtons.OK,
            System.Windows.Forms.MessageBoxIcon.Error);
    }
}
