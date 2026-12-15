using Melanchall.DryWetMidi.Multimedia;
using T8.Midi.Ports;

namespace T8.Editor.Services;

/// <summary>A port provider with no ports, for hosts without MIDI hardware access (the browser).</summary>
public sealed class EmptyMidiPorts : IMidiPortProvider
{
    public IReadOnlyList<MidiPortInfo> ListOutputs() => [];
    public IReadOnlyList<MidiPortInfo> ListInputs() => [];
    public IOutputDevice OpenOutput(MidiPortInfo port) => throw new PlatformNotSupportedException("MIDI ports aren't available here.");
    public IInputDevice OpenInput(MidiPortInfo port) => throw new PlatformNotSupportedException("MIDI ports aren't available here.");
}
