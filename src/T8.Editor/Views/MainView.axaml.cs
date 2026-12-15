using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using T8.Editor.ViewModels;

namespace T8.Editor.Views;

/// <summary>
/// The editor's whole UI. The desktop app shows it in <see cref="MainWindow"/>; the browser build hosts it as the
/// single view. Anything that needs a window (title, icon, activation) stays in <see cref="MainWindow"/>.
/// </summary>
public partial class MainView : UserControl
{
    // About two updates per 16th note at 300 BPM.
    private readonly DispatcherTimer _playheadTimer = new() { Interval = TimeSpan.FromMilliseconds(20) };
    private TopLevel? _topLevel;

    public MainView()
    {
        InitializeComponent();
        _playheadTimer.Tick += (_, _) => (DataContext as MainWindowViewModel)?.UpdatePlayhead();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        // Undo and redo are caught at the top level so they work wherever the focus is, as they did on the window.
        _topLevel = TopLevel.GetTopLevel(this);
        _topLevel?.AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel);
        _playheadTimer.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _playheadTimer.Stop();
        _topLevel?.RemoveHandler(KeyDownEvent, OnPreviewKeyDown);
        _topLevel = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Cmd/Ctrl+Z undoes the last change to the open patterns, and Shift+Cmd/Ctrl+Z redoes it.
    /// A text field keeps the key, so the seed box can still edit its own text.
    /// </summary>
    private void OnPreviewKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Z || IsTextInput(e.Source))
            return;
        var mods = e.KeyModifiers;
        if (!mods.HasFlag(KeyModifiers.Control) && !mods.HasFlag(KeyModifiers.Meta))
            return;
        if (DataContext is not MainWindowViewModel vm)
            return;

        var command = mods.HasFlag(KeyModifiers.Shift) ? vm.RedoCommand : vm.UndoCommand;
        if (!command.CanExecute(null))
            return;
        command.Execute(null);
        e.Handled = true;
    }

    private static bool IsTextInput(object? source)
    {
        for (var current = source as Visual; current is not null; current = current.GetVisualParent())
        {
            if (current is TextBox or NumericUpDown)
                return true;
        }
        return false;
    }
}
