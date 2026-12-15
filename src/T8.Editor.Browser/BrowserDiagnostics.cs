using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Text;
using T8.Core.Patterns;
using T8.Editor.ViewModels;
using T8.Editor.Views;

namespace T8.Editor.Browser;

/// <summary>
/// A read-only snapshot of the editor's state for the page (window.__t8snapshot()), used by the Playwright check
/// because the editor draws to a canvas and has no DOM to inspect.
/// </summary>
[SupportedOSPlatform("browser")]
public static partial class BrowserDiagnostics
{
    private static MainWindowViewModel? _vm;
    private static OverlayHost? _overlay;

    internal static void Attach(OverlayHost overlay) => _overlay = overlay;

    internal static void Attach(MainWindowViewModel vm) => _vm = vm;

    [JSExport]
    public static string Snapshot()
    {
        if (_vm is not { } vm) return "{}";
        var rhythmOn = vm.CurrentRhythm.Steps.Sum(s => s.Cells.Count(c => c.On));
        var bassOn = vm.CurrentBass.Steps.Count(s => s.State != BassStepState.Off);
        var sb = new StringBuilder("{");
        sb.Append("\"status\":").Append(Quote(vm.Status));
        sb.Append(",\"library\":").Append(Quote(vm.LibraryLabel));
        sb.Append(",\"dirty\":").Append(vm.IsDirty ? "true" : "false");
        sb.Append(",\"playing\":").Append(vm.IsPlaying ? "true" : "false");
        sb.Append(",\"bank\":").Append(vm.SelectedBank).Append(",\"pattern\":").Append(vm.SelectedPattern);
        sb.Append(",\"rhythmOn\":").Append(rhythmOn).Append(",\"bassOn\":").Append(bassOn);
        sb.Append(",\"bpm\":").Append(vm.Bpm.ToString(System.Globalization.CultureInfo.InvariantCulture));
        sb.Append(",\"dialogs\":").Append(_overlay?.Count ?? 0);
        sb.Append(",\"t8Drive\":").Append(Quote(vm.T8DrivePath ?? ""));
        return sb.Append('}').ToString();
    }

    private static string Quote(string s) => "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ") + "\"";
}
