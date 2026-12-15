using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace T8.Editor.Views;

/// <summary>The MIDI settings dialog's content, in <see cref="MidiSettingsWindow"/> or an in-page overlay.</summary>
public partial class MidiSettingsView : UserControl
{
    public MidiSettingsView()
    {
        InitializeComponent();
        // F1: the help at the MIDI settings topic.
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.F1)
            {
                HelpRequested?.Invoke();
                e.Handled = true;
            }
        };
    }

    /// <summary>Raised when the user presses Save (true) or Cancel (false).</summary>
    public event Action<bool>? CloseRequested;

    /// <summary>Raised by F1.</summary>
    public event Action? HelpRequested;

    private void OnSave(object? sender, RoutedEventArgs e) => CloseRequested?.Invoke(true);

    private void OnCancel(object? sender, RoutedEventArgs e) => CloseRequested?.Invoke(false);
}
