using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

namespace T8.Editor.Browser;

/// <summary>The functions in wwwroot/t8host.js.</summary>
[SupportedOSPlatform("browser")]
internal static partial class BrowserInterop
{
    private const string Module = "t8host";

    [JSImport("audioStart", Module)]
    public static partial Task AudioStartAsync();

    // MemoryView supports Span<int> but not Span<float>; the page reads the same bytes as float32.
    [JSImport("audioPost", Module)]
    private static partial void AudioPost([JSMarshalAs<JSType.MemoryView>] Span<int> interleavedStereoBits, int frames);

    public static void AudioPost(Span<float> interleavedStereo, int frames) =>
        AudioPost(System.Runtime.InteropServices.MemoryMarshal.Cast<float, int>(interleavedStereo), frames);

    [JSImport("audioStop", Module)]
    public static partial void AudioStop();

    [JSImport("pickFile", Module)]
    public static partial Task<string?> PickFileAsync(string accept);

    [JSImport("pickedData", Module)]
    public static partial string PickedData();

    [JSImport("download", Module)]
    public static partial void Download(string name, string base64, string mime);

    [JSImport("storageGet", Module)]
    public static partial string? StorageGet(string key);

    [JSImport("storageSet", Module)]
    public static partial bool StorageSet(string key, string value);

    [JSImport("driveSupported", Module)]
    public static partial bool DriveSupported();

    [JSImport("driveChoose", Module)]
    public static partial Task<string?> DriveChooseAsync();

    [JSImport("driveReadBackup", Module)]
    public static partial Task<string> DriveReadBackupAsync();

    [JSImport("driveWriteRestore", Module)]
    public static partial Task<int> DriveWriteRestoreAsync(string lines);
}
