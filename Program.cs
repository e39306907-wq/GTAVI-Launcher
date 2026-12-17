using System.Diagnostics;

namespace GTAVI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        try
        {
            var launcherDirectory = AppContext.BaseDirectory;
            var executablePath = Path.Combine(launcherDirectory, "GTA6.exe");
            if (!File.Exists(executablePath))
            {
                ShowError($"Game executable not found:{Environment.NewLine}{executablePath}");
                return;
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = executablePath,
                UseShellExecute = true,
                WorkingDirectory = launcherDirectory
            };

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
