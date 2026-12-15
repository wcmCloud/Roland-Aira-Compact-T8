using System.Runtime.Versioning;
using System.Text;
using T8.Core.Patterns;
using T8.Core.Songs;
using T8.Editor.Services;
using T8.Editor.Views;

namespace T8.Editor.Browser;

/// <summary>
/// The editor's dialogs in the browser. Files live in the wasm in-memory file system, so the editor's path-based
/// code runs unchanged: picking a file copies it in and returns its virtual path, and saving writes there and then
/// hands the file to the browser as a download. Dialog windows are the in-page overlays of the base class.
/// </summary>
[SupportedOSPlatform("browser")]
public sealed class BrowserDialogService(OverlayHost host) : OverlayDialogService(host)
{
    public const string LibraryRoot = "/library";
    public const string SongRoot = "/songs";
    public const string ExportRoot = "/export";
    public const string DriveMirror = "/T-8";

    private string _libraryName = "T8 patterns";

    public override Task<string?> PickFolderAsync(string title, string? startFolder = null) => PickLibraryToOpenAsync(title, startFolder);

    // ---- Pattern libraries: .zip in, .zip out -------------------------------------------------

    public override async Task<string?> PickLibraryToOpenAsync(string title, string? startFolder = null)
    {
        var name = await BrowserInterop.PickFileAsync(".zip,application/zip");
        if (name is null) return null;
        var bytes = Convert.FromBase64String(BrowserInterop.PickedData());
        var folderName = Sanitize(Path.GetFileNameWithoutExtension(name), "T8 patterns");
        var destination = $"{LibraryRoot}/{folderName}";
        if (!LibraryZip.TryImport(bytes, destination, out var error))
        {
            await ShowMessageAsync("Can't import that .zip", error);
            return null;
        }
        _libraryName = folderName;
        return destination;
    }

    public override async Task<string?> PickLibraryToSaveAsync(string title)
    {
        var name = await PromptAsync("Export patterns", "Name for the .zip (BASS and RHYTHM folders for the T-8's RESTORE folder):", _libraryName, "Export");
        if (name is null) return null;
        _libraryName = Sanitize(name, "T8 patterns");
        return $"{LibraryRoot}/{_libraryName}";
    }

    public override Task LibrarySavedAsync(string folder)
    {
        var zip = LibraryZip.Export(folder);
        var name = Path.GetFileName(folder.TrimEnd('/'));
        BrowserInterop.Download($"{(string.IsNullOrEmpty(name) ? "T8 patterns" : name)}.zip", Convert.ToBase64String(zip), "application/zip");
        return Task.CompletedTask;
    }

    // ---- Songs and MIDI files ----------------------------------------------------------------

    public override async Task<string?> PickSongToOpenAsync()
    {
        var name = await BrowserInterop.PickFileAsync($"{Song.FileExtension},.json,application/json");
        if (name is null) return null;
        var path = $"{SongRoot}/{Sanitize(name, "song" + Song.FileExtension)}";
        Directory.CreateDirectory(SongRoot);
        File.WriteAllBytes(path, Convert.FromBase64String(BrowserInterop.PickedData()));
        return path;
    }

    public override Task<string?> PickSongToSaveAsync(string suggestedName)
    {
        Directory.CreateDirectory(SongRoot);
        return Task.FromResult<string?>($"{SongRoot}/{Sanitize(suggestedName, "Song")}{Song.FileExtension}");
    }

    public override Task<string?> PickMidiToSaveAsync(string suggestedName)
    {
        Directory.CreateDirectory(ExportRoot);
        return Task.FromResult<string?>($"{ExportRoot}/{Sanitize(suggestedName, "Song")}.mid");
    }

    public override Task FileSavedAsync(string path)
    {
        var mime = path.EndsWith(".mid", StringComparison.OrdinalIgnoreCase) ? "audio/midi" : "application/json";
        BrowserInterop.Download(Path.GetFileName(path), Convert.ToBase64String(File.ReadAllBytes(path)), mime);
        return Task.CompletedTask;
    }

    // ---- The T-8 drive (File System Access API) --------------------------------------------------

    public override bool ChoosesT8Drive => BrowserInterop.DriveSupported();

    public override async Task<string?> ChooseT8DriveAsync()
    {
        var name = await BrowserInterop.DriveChooseAsync();
        if (name is null) return null;
        if (!await MirrorBackupAsync())
        {
            await ShowMessageAsync("That isn't the T-8 drive",
                $"\"{name}\" has no BACKUP folder with BASS and RHYTHM folders. Put the T-8 in drive mode (switch it on while holding PLAY) and choose the drive that appears, named T-8.");
            return null;
        }
        return DriveMirror;
    }

    public override async Task PullT8DriveAsync(string drive)
    {
        if (!await MirrorBackupAsync())
            throw new IOException("the chosen folder no longer has a BACKUP folder with BASS and RHYTHM.");
    }

    public override async Task PushT8DriveAsync(string drive)
    {
        var restore = Path.Combine(drive, T8Drive.RestoreFolder);
        var lines = new StringBuilder();
        foreach (var (name, bytes) in LibraryZip.PatternFiles(restore))
            lines.Append(name).Append('\t').Append(Convert.ToBase64String(bytes)).Append('\n');
        var written = await BrowserInterop.DriveWriteRestoreAsync(lines.ToString());
        if (written != 2 * PatternLibrary.BankCount * PatternLibrary.PatternsPerBank)
            throw new IOException($"only {written} of 128 files were written.");
    }

    /// <summary>Copies the drive's BACKUP/BASS and BACKUP/RHYTHM into the mirror at <see cref="DriveMirror"/>.</summary>
    private static async Task<bool> MirrorBackupAsync()
    {
        var data = await BrowserInterop.DriveReadBackupAsync();
        if (string.IsNullOrEmpty(data)) return false;
        var backup = Path.Combine(DriveMirror, T8Drive.BackupFolder);
        if (Directory.Exists(backup)) Directory.Delete(backup, recursive: true);
        var count = 0;
        foreach (var line in data.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var tab = line.IndexOf('\t');
            var target = Path.Combine(backup, line[..tab]);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.WriteAllBytes(target, Convert.FromBase64String(line[(tab + 1)..]));
            count++;
        }
        Directory.CreateDirectory(Path.Combine(backup, "BASS"));
        Directory.CreateDirectory(Path.Combine(backup, "RHYTHM"));
        return count > 0;
    }

    private static string Sanitize(string name, string fallback)
    {
        var cleaned = string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) || c == '/' ? '_' : c)).Trim().Trim('.');
        return cleaned.Length == 0 ? fallback : cleaned.Length > 80 ? cleaned[..80] : cleaned;
    }
}
