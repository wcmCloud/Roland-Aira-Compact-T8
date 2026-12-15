Roland Aira Compact T-8 Editor - browser build (WebAssembly)
=============================================================

The same editor as the desktop app, running in a web page. It is a plain static site: no server code,
no special HTTP headers (no COOP/COEP), and every URL is relative, so it works from any folder or sub-path.

HOW TO RUN IT
-------------
1. Unzip this archive into a folder.
2. In that folder:   python -m http.server 8080
3. Open             http://localhost:8080

Any static web server works (nginx, GitHub Pages, S3 ...). It must serve .wasm as application/wasm
(python's server does). If it can serve the pre-compressed .br or .gz files next to each file (Content-Encoding),
downloads are about a quarter of the size. Opening index.html straight from disk (file://) does not work: browsers
block loading WebAssembly that way.

BROWSER SUPPORT
---------------
Tested in Chromium. Current Chrome, Edge, Firefox and Safari should all manage editing, playback, and importing and
exporting .zip files, but Firefox, Safari and real phones have not been tested yet. Opening the T-8 drive directly (Check / Load from T-8 / Write to T-8) needs the File System
Access API: desktop Chrome and Edge only. Where it is missing those buttons are hidden and the .zip route is the way
to move patterns. The page is laid out like the desktop window and scales down on small screens; it is usable on a
phone in landscape but small. Audio starts on your first click or tap (a browser rule).

WHAT YOU CAN DO
---------------
- Edit rhythm and bass patterns, use the generators, the Song tab, undo/redo, copy/paste.
- Play them: "Offline" playback through Web Audio, using the same drum samples and bass synth as the desktop app.
- Import a T-8 backup: a .zip with BASS and RHYTHM folders (PTN_BANK01.. with the T8_*.PRM files), either at the top
  of the zip or inside one folder (BACKUP, RESTORE, any name).
- Export: "Export .zip" downloads a .zip with BASS/ and RHYTHM/ at its top, the layout of the T-8's RESTORE folder.
  To load it: put the T-8 in drive mode (switch it on holding PLAY), unzip it into the T-8 drive's RESTORE folder,
  eject, press ACCENT on the T-8. In desktop Chrome/Edge you can instead use Check, then Write to T-8, which writes
  the RESTORE folder for you.
- Open and save .t8song files and export a song as a MIDI file; they arrive as normal downloads.
- Settings (tempo, sound settings, MIDI channel numbers) are kept in this browser's localStorage.

WHAT IS MISSING (compared with the desktop app)
-----------------------------------------------
- Live MIDI to the T-8 or to other software (Web MIDI is not used): the MIDI port pickers, "Test", "Detect from T-8",
  "Follow clock", "Follow DAW MIDI clock" and the T-8 sequencer mode are hidden. Output is always Offline.
- Choosing an audio output device (the browser uses its default output).
- Update check. Nothing is sent anywhere: the editor makes no network requests after it has loaded.
- The factory presets ("original presets", Roland's patterns) are NOT included. The editor starts with 64 blank
  patterns. Import your own T-8 backup to start from your patterns.
- Patterns are kept in the page's memory only. Export a .zip before closing or reloading the tab.

LICENSE AND ATTRIBUTION
-----------------------
Roland Aira Compact T-8 Editor, (c) 2026 Christos Christodoulidis, https://github.com/wcmCloud/Roland-Aira-Compact-T8
Dual-licensed: MIT (LICENSE-MIT) or GPL-3.0-only (LICENSE-GPL-3.0), at your option. The browser port is part of
that project and under the same licenses.

Drum samples: Roland TR-808 sample set by Michael Fischer / Technopolis, CC0 1.0 - see licenses/offline-samples/.
Built with .NET (MIT), Avalonia (MIT), SkiaSharp and HarfBuzzSharp (MIT; Skia BSD-3-Clause, HarfBuzz MIT),
CommunityToolkit.Mvvm (MIT), Melanchall.DryWetMidi (MIT), and the Inter font (SIL Open Font License 1.1).
"Roland", "AIRA" and "T-8" are trademarks of Roland Corporation; this is an unofficial tool.
