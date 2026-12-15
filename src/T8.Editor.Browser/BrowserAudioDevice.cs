using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using T8.Audio;

namespace T8.Editor.Browser;

/// <summary>
/// Plays T8.Audio's renderer through Web Audio. The page's script asks for blocks (<see cref="Pump"/>) to keep about
/// 120 ms queued in an AudioWorklet; everything runs on the one browser thread, so there is no callback thread.
/// </summary>
[SupportedOSPlatform("browser")]
public sealed partial class BrowserAudioDevice : IAudioDevice
{
    private static BrowserAudioDevice? _active;
    private const int MaxBlockFrames = 4096;
    private readonly float[] _block = new float[MaxBlockFrames * 2];
    private RenderAudio? _render;
    private bool _started, _disposed;
    private string? _error;

    public bool IsRunning => _started && !_disposed && _error is null;
    public string? Error => _error;

    public void Start(RenderAudio render)
    {
        if (_started) throw new InvalidOperationException("Audio device already started.");
        _render = render;
        _started = true;
        _active = this;
        _ = StartContextAsync();
    }

    // The AudioContext is made on the click that started playback, so the browser lets it run.
    private async Task StartContextAsync()
    {
        try
        {
            await BrowserInterop.AudioStartAsync();
        }
        catch (Exception ex)
        {
            _error = $"The browser could not start audio: {ex.Message}";
        }
    }

    /// <summary>Called from the page: renders <paramref name="frames"/> stereo frames and posts them to the audio worklet.</summary>
    [JSExport]
    public static void Pump(int frames)
    {
        if (_active is not { } device || device._disposed || device._render is not { } render)
            return;
        frames = Math.Clamp(frames, 1, MaxBlockFrames);
        var block = device._block.AsSpan(0, frames * 2);
        block.Clear();
        try
        {
            render(block);
        }
        catch (Exception)
        {
            block.Clear();
            device._error = "Audio rendering stopped. Press Play to retry.";
        }
        BrowserInterop.AudioPost(block, frames);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (ReferenceEquals(_active, this)) _active = null;
        _render = null;
        try { BrowserInterop.AudioStop(); } catch (Exception) { /* page already gone */ }
    }
}
