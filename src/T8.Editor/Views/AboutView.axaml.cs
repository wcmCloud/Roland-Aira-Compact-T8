using Avalonia.Controls;
using Avalonia.Interactivity;

namespace T8.Editor.Views;

/// <summary>The About dialog's content; shown in <see cref="AboutWindow"/> on the desktop and as an overlay in the browser.</summary>
public partial class AboutView : UserControl
{
    public AboutView()
    {
        InitializeComponent();
        VersionText.Text = $"Version {AppInfo.FullVersion}";
    }

    /// <summary>Raised by the Close button.</summary>
    public event Action? CloseRequested;

    /// <summary>Runs "Check for updates" and returns the message to show; the button is hidden without it.</summary>
    public Func<Task<string>>? CheckForUpdates
    {
        get;
        set
        {
            field = value;
            UpdatePanel.IsVisible = value is not null;
        }
    }

    private void OnClose(object? sender, RoutedEventArgs e) => CloseRequested?.Invoke();

    private async void OnCheckForUpdates(object? sender, RoutedEventArgs e) => await RunUpdateCheckAsync();

    /// <summary>The "Check for updates" button.</summary>
    public async Task RunUpdateCheckAsync()
    {
        if (CheckForUpdates is null)
            return;
        CheckUpdatesButton.IsEnabled = false;
        UpdateResultText.Text = "Checking…";
        UpdateResultText.IsVisible = true;
        try
        {
            UpdateResultText.Text = await CheckForUpdates();
        }
        finally
        {
            CheckUpdatesButton.IsEnabled = true;
        }
    }

    private void OnWebsite(object? sender, RoutedEventArgs e) => UrlLauncher.Open(this, AppInfo.Website);
}
