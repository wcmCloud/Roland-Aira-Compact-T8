using System.Diagnostics;
using Avalonia.Controls;

namespace T8.Editor.Views;

/// <summary>Opens a web page: the platform launcher in the browser build, the default browser on the desktop.</summary>
internal static class UrlLauncher
{
    public static async void Open(Control? owner, string url)
    {
        try
        {
            if (OperatingSystem.IsBrowser())
            {
                if (TopLevel.GetTopLevel(owner)?.Launcher is { } launcher)
                    await launcher.LaunchUriAsync(new Uri(url));
                return;
            }
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception)
        {
            // No browser to open; the address is on the button.
        }
    }
}
