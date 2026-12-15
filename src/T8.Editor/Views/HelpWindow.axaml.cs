using T8.Editor.Help;

namespace T8.Editor.Views;

/// <summary>The help window: a searchable list of the help topics (docs/help) and the chosen one. One at a time.</summary>
public partial class HelpWindow : ContentWindow
{
    private static HelpWindow? _open;

    public HelpWindow()
    {
        InitializeComponent();
        Root.CloseRequested += Close;
    }

    /// <summary>The window that is open, if any.</summary>
    public static HelpWindow? Current => _open;

    /// <summary>The topic shown now.</summary>
    public HelpTopic? ShownTopic => Root.ShownTopic;

    /// <summary>Shows the help at a topic (docs/help file name), reusing the help window if it is already open.</summary>
    public static HelpWindow Open(Avalonia.Controls.Window? owner, string? topic = null)
    {
        if (_open is null)
        {
            _open = new HelpWindow();
            _open.Closed += (_, _) => _open = null;
            if (owner is not null && owner.IsVisible)
                _open.Show(owner);
            else
                _open.Show();
        }
        _open.ShowTopic(topic);
        _open.Activate();
        return _open;
    }

    public void ShowTopic(string? topic) => Root.ShowTopic(topic);

    /// <summary>Lists the topics matching the search; keeps the shown one if it still matches.</summary>
    public void Filter(string? query) => Root.Filter(query);
}
