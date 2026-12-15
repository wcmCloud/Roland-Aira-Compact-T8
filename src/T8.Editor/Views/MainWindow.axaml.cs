using T8.Editor.ViewModels;

namespace T8.Editor.Views;

/// <summary>The desktop window around <see cref="MainView"/>.</summary>
public partial class MainWindow : ContentWindow
{
    public MainWindow()
    {
        InitializeComponent();
        // Coming back to the editor, e.g. after switching the T-8 into drive mode: look for its drive again.
        Activated += (_, _) => (DataContext as MainWindowViewModel)?.RefreshT8Drive();
    }
}
