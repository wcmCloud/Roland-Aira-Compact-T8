using System.Runtime.Versioning;
using T8.Audio;
using T8.Editor.Services;
using T8.Editor.Views;

namespace T8.Editor.Browser;

/// <summary>What the browser supplies where the desktop app uses windows, files, MIDI ports and a native audio device.</summary>
[SupportedOSPlatform("browser")]
internal static class BrowserPlatform
{
    public static SingleViewServices Create(OverlayHost overlay)
    {
        BrowserDiagnostics.Attach(overlay);
        return new(
        new BrowserDialogService(overlay),
        new LocalStorageSettingsStore(),
        new EmptyMidiPorts(),
        (map, settings) => new OfflinePlayer(map, settings, new BrowserAudioDevice()),
        () => [BrowserDialogService.DriveMirror],
        BrowserDiagnostics.Attach);
    }
}
