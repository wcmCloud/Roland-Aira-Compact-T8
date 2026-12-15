using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using T8.Editor.Help;
using T8.Editor.ViewModels;
using T8.Editor.Views;

namespace T8.Editor.Services;

/// <summary>
/// The dialogs that need no operating system: confirmations, MIDI settings, About and Help, shown as in-page
/// overlays. A host without windows (the browser) derives from this and adds file handling.
/// </summary>
public abstract class OverlayDialogService(OverlayHost host) : IDialogService
{
    protected OverlayHost Host { get; } = host;
    private HelpView? _help;

    public abstract Task<string?> PickFolderAsync(string title, string? startFolder = null);
    public abstract Task<string?> PickSongToOpenAsync();
    public abstract Task<string?> PickMidiToSaveAsync(string suggestedName);
    public abstract Task<string?> PickSongToSaveAsync(string suggestedName);

    public virtual Task<string?> PickLibraryToOpenAsync(string title, string? startFolder = null) => PickFolderAsync(title, startFolder);
    public virtual Task<string?> PickLibraryToSaveAsync(string title) => PickFolderAsync(title);
    public virtual Task LibrarySavedAsync(string folder) => Task.CompletedTask;
    public virtual Task FileSavedAsync(string path) => Task.CompletedTask;
    public virtual bool ChoosesT8Drive => false;
    public virtual Task<string?> ChooseT8DriveAsync() => Task.FromResult<string?>(null);
    public virtual Task PullT8DriveAsync(string drive) => Task.CompletedTask;
    public virtual Task PushT8DriveAsync(string drive) => Task.CompletedTask;

    public Task<bool> ConfirmAsync(string title, string message, string confirmText = "OK")
    {
        var completion = new TaskCompletionSource<bool>();
        var yes = new Button { Content = confirmText, Classes = { "primary" }, MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center, IsDefault = true };
        var no = new Button { Content = "Cancel", Classes = { "chip" }, MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center, IsCancel = true };
        yes.Click += (_, _) => completion.TrySetResult(true);
        no.Click += (_, _) => completion.TrySetResult(false);
        var content = new StackPanel
        {
            Margin = new(20),
            Spacing = 14,
            Children =
            {
                new TextBlock { Text = title, FontSize = 16, FontWeight = FontWeight.SemiBold },
                new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap },
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Spacing = 8,
                    Children = { no, yes },
                },
            },
        };
        return Host.ShowAsync(content, completion, false, 420);
    }

    /// <summary>A message with an OK button.</summary>
    public Task ShowMessageAsync(string title, string message)
    {
        var completion = new TaskCompletionSource<bool>();
        var ok = new Button { Content = "OK", Classes = { "primary" }, MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center, IsDefault = true, IsCancel = true };
        ok.Click += (_, _) => completion.TrySetResult(true);
        var content = new StackPanel
        {
            Margin = new(20),
            Spacing = 14,
            Children =
            {
                new TextBlock { Text = title, FontSize = 16, FontWeight = FontWeight.SemiBold },
                new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap },
                new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Children = { ok } },
            },
        };
        return Host.ShowAsync(content, completion, true, 460);
    }

    /// <summary>Asks for a line of text (a name); null when cancelled.</summary>
    public Task<string?> PromptAsync(string title, string message, string initial, string confirmText = "OK")
    {
        var completion = new TaskCompletionSource<string?>();
        var box = new TextBox { Text = initial, Name = "PromptBox" };
        var yes = new Button { Content = confirmText, Classes = { "primary" }, MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center, IsDefault = true };
        var no = new Button { Content = "Cancel", Classes = { "chip" }, MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center, IsCancel = true };
        yes.Click += (_, _) => completion.TrySetResult(box.Text);
        no.Click += (_, _) => completion.TrySetResult(null);
        var content = new StackPanel
        {
            Margin = new(20),
            Spacing = 12,
            Children =
            {
                new TextBlock { Text = title, FontSize = 16, FontWeight = FontWeight.SemiBold },
                new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap },
                box,
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Spacing = 8,
                    Children = { no, yes },
                },
            },
        };
        box.AttachedToVisualTree += (_, _) => { box.Focus(); box.SelectAll(); };
        return Host.ShowAsync(content, completion, null, 420);
    }

    public Task<bool> ShowMidiSettingsAsync(MidiSettingsViewModel settings)
    {
        var completion = new TaskCompletionSource<bool>();
        var view = new MidiSettingsView { DataContext = settings };
        view.CloseRequested += saved => completion.TrySetResult(saved);
        view.HelpRequested += () => ShowHelp(HelpTopics.MidiSettings);
        return Host.ShowAsync(view, completion, false, 900, scrollSideways: true);
    }

    public Task ShowAboutAsync(Func<Task<string>>? checkForUpdates = null)
    {
        var completion = new TaskCompletionSource<bool>();
        var view = new AboutView { CheckForUpdates = checkForUpdates };
        view.CloseRequested += () => completion.TrySetResult(true);
        return Host.ShowAsync(view, completion, true, 440);
    }

    public void ShowHelp(string? topic = null)
    {
        if (_help is not null)
        {
            _help.ShowTopic(topic);
            return;
        }
        var completion = new TaskCompletionSource<bool>();
        var view = _help = new HelpView { Height = 560 };
        view.CloseRequested += () => completion.TrySetResult(true);
        view.ShowTopic(topic);
        _ = ShowHelpAsync(view, completion);
    }

    private async Task ShowHelpAsync(HelpView view, TaskCompletionSource<bool> completion)
    {
        try { await Host.ShowAsync(view, completion, true, 880); }
        finally { _help = null; }
    }
}
