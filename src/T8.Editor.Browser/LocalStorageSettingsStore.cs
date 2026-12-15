using System.Runtime.Versioning;
using System.Text.Json;
using T8.Editor.Services;

namespace T8.Editor.Browser;

/// <summary>Settings in the page's localStorage as JSON. When storage is blocked or full they stay in memory for the session.</summary>
[SupportedOSPlatform("browser")]
public sealed class LocalStorageSettingsStore : ISettingsStore
{
    private const string Key = "t8editor.settings.v1";
    private string? _memory;

    public EditorSettings Load()
    {
        try
        {
            var json = _memory ?? BrowserInterop.StorageGet(Key);
            if (string.IsNullOrEmpty(json))
                return new EditorSettings();
            var settings = JsonSerializer.Deserialize(json, EditorSettingsJson.Default.EditorSettings) ?? new EditorSettings();
            settings.Offline ??= new();
            settings.Offline.Validate();
            if (!Enum.IsDefined(settings.OutputMode)) settings.OutputMode = OutputMode.Auto;
            if (settings.Midi.Validate().Count > 0) settings.Midi = new();
            return settings;
        }
        catch (Exception)
        {
            return new EditorSettings();
        }
    }

    public void Save(EditorSettings settings)
    {
        var json = JsonSerializer.Serialize(settings, EditorSettingsJson.Default.EditorSettings);
        _memory = json;
        try { BrowserInterop.StorageSet(Key, json); }
        catch (Exception) { /* keep the in-memory copy */ }
    }
}
