namespace T8.Editor.Views;

public partial class AboutWindow : ContentWindow
{
    public AboutWindow()
    {
        InitializeComponent();
        Root.CloseRequested += Close;
    }

    /// <summary>Runs "Check for updates" and returns the message to show; the button is hidden without it.</summary>
    public Func<Task<string>>? CheckForUpdates
    {
        get => Root.CheckForUpdates;
        set => Root.CheckForUpdates = value;
    }

    /// <summary>The "Check for updates" button.</summary>
    public Task RunUpdateCheckAsync() => Root.RunUpdateCheckAsync();
}
