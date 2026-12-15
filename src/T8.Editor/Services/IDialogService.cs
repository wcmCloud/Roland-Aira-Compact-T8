using T8.Editor.ViewModels;

namespace T8.Editor.Services;

/// <summary>File and confirmation dialogs, behind an interface so view models can be tested.</summary>
public interface IDialogService
{
    /// <summary>Asks for a folder. <paramref name="startFolder"/> is where the picker opens, when that folder exists.</summary>
    Task<string?> PickFolderAsync(string title, string? startFolder = null);

    Task<bool> ConfirmAsync(string title, string message, string confirmText = "OK");

    /// <summary>Shows the MIDI settings window. True when the user pressed Save.</summary>
    Task<bool> ShowMidiSettingsAsync(MidiSettingsViewModel settings);

    /// <summary>Shows the About window; <paramref name="checkForUpdates"/> runs its "Check for updates" button.</summary>
    Task ShowAboutAsync(Func<Task<string>>? checkForUpdates = null);

    /// <summary>Opens the help window at a topic (see <see cref="Help.HelpTopics"/>), or at the start.</summary>
    void ShowHelp(string? topic = null);

    /// <summary>Asks for a .t8song file to open; null if cancelled.</summary>
    Task<string?> PickSongToOpenAsync();

    Task<string?> PickMidiToSaveAsync(string suggestedName);

    /// <summary>Asks where to save a .t8song file; null if cancelled.</summary>
    Task<string?> PickSongToSaveAsync(string suggestedName);

    // ---- Hooks for hosts that have no real file system (the browser build). The defaults do what the desktop needs. ----

    /// <summary>Asks for a pattern folder to open. Defaults to <see cref="PickFolderAsync"/>.</summary>
    Task<string?> PickLibraryToOpenAsync(string title, string? startFolder = null) => PickFolderAsync(title, startFolder);

    /// <summary>Asks where to save the patterns. Defaults to <see cref="PickFolderAsync"/>.</summary>
    Task<string?> PickLibraryToSaveAsync(string title) => PickFolderAsync(title);

    /// <summary>Called after patterns were written to <paramref name="folder"/>; the browser build downloads them as a .zip.</summary>
    Task LibrarySavedAsync(string folder) => Task.CompletedTask;

    /// <summary>Called after a song or MIDI file was written to <paramref name="path"/>; the browser build downloads it.</summary>
    Task FileSavedAsync(string path) => Task.CompletedTask;

    /// <summary>
    /// True when the T-8 drive can't be found by looking at mount points but has to be chosen by the user
    /// (the browser's File System Access API).
    /// </summary>
    bool ChoosesT8Drive => false;

    /// <summary>Lets the user choose the T-8 drive; returns the path its BACKUP and RESTORE folders are mirrored at, or null.</summary>
    Task<string?> ChooseT8DriveAsync() => Task.FromResult<string?>(null);

    /// <summary>Copies the T-8's BACKUP folder into the mirror at <paramref name="drive"/> before it is read.</summary>
    Task PullT8DriveAsync(string drive) => Task.CompletedTask;

    /// <summary>Copies the mirror's RESTORE folder to the real T-8 drive after <see cref="T8.Core.Patterns.T8Drive.WriteRestore"/>.</summary>
    Task PushT8DriveAsync(string drive) => Task.CompletedTask;
}
