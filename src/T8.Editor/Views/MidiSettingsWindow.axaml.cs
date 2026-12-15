using T8.Editor.Help;

namespace T8.Editor.Views;

public partial class MidiSettingsWindow : ContentWindow
{
    public MidiSettingsWindow()
    {
        InitializeComponent();
        Root.CloseRequested += saved => Close(saved);
        Root.HelpRequested += () => ShowHelp();
    }

    /// <summary>Opens the help window at the MIDI settings topic (F1).</summary>
    public HelpWindow ShowHelp() => HelpWindow.Open(this, HelpTopics.MidiSettings);
}
