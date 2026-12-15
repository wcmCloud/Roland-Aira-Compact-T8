using System.Runtime.Versioning;
using Avalonia;
using Avalonia.Browser;
using T8.Editor;

[assembly: SupportedOSPlatform("browser")]

internal static class Program
{
    private static async Task Main(string[] args)
    {
        T8.Editor.Services.SingleViewPlatform.Create = T8.Editor.Browser.BrowserPlatform.Create;
        await BuildAvaloniaApp().WithInterFont().StartBrowserAppAsync("out");
    }

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>();
}
