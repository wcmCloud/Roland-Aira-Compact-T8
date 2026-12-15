using T8.Audio;
using T8.Midi;
using T8.Midi.Ports;
using T8.Editor.ViewModels;
using T8.Editor.Views;

namespace T8.Editor.Services;

/// <summary>What a single-view host (the browser) supplies in place of the desktop's windows, files, MIDI ports and audio device.</summary>
public sealed record SingleViewServices(
    IDialogService Dialogs,
    ISettingsStore Settings,
    IMidiPortProvider Ports,
    Func<T8MidiMap, OfflineSettings, OfflinePlayer> OfflineFactory,
    Func<IEnumerable<string>> DriveCandidates,
    Action<MainWindowViewModel>? Started = null);

/// <summary>Set by the browser's Program before the app starts; creates the services once the page's overlay layer exists.</summary>
public static class SingleViewPlatform
{
    public static Func<OverlayHost, SingleViewServices>? Create { get; set; }
}
