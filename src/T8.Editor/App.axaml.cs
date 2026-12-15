using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using T8.Editor.Services;
using T8.Editor.ViewModels;
using T8.Editor.Views;
using T8.Midi.Ports;

namespace T8.Editor;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();
            var updates = new UpdateChecker(new HttpClient(), ReleaseVersion.From(AppInfo.Version));
            var viewModel = new MainWindowViewModel(MidiPorts.System, new AvaloniaDialogService(window), new JsonSettingsStore(),
                updateChecker: updates);
            window.DataContext = viewModel;
            desktop.MainWindow = window;
            desktop.Exit += (_, _) => viewModel.Dispose();
        }

        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
        {
            // The browser: one view in the page, dialogs as overlays.
            var main = new MainView();
            var overlay = new OverlayHost();
            var services = (SingleViewPlatform.Create ?? throw new InvalidOperationException("No single-view platform was registered."))(overlay);
            var viewModel = new MainWindowViewModel(services.Ports, services.Dialogs, services.Settings, services.DriveCandidates,
                offlineFactory: services.OfflineFactory);
            main.DataContext = viewModel;
            services.Started?.Invoke(viewModel);
            singleView.MainView = new Grid { Children = { new ScaleToFit { Child = main }, overlay } };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnAboutClicked(object? sender, EventArgs e)
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow.DataContext: MainWindowViewModel vm })
            vm.ShowAboutCommand.Execute(null);
    }

    private void OnCheckForUpdatesClicked(object? sender, EventArgs e)
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow.DataContext: MainWindowViewModel vm })
            vm.CheckForUpdatesCommand.Execute(null);
    }

    private void OnHelpClicked(object? sender, EventArgs e)
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow.DataContext: MainWindowViewModel vm })
            vm.ShowHelpCommand.Execute(null);
    }
}
