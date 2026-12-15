<div align="center">

<img src="assets/icon/app-icon.svg" width="128" alt="App icon">

# Roland Aira Compact T-8 Editor

**Edit and generate the patterns of your AIRA Compact T-8 — drums and bass — on your computer. Play them on the T-8 over USB, or listen on the computer when it isn't connected.**

[![Latest release](https://img.shields.io/github/v/release/wcmCloud/Roland-Aira-Compact-T8?label=release&color=FF7A1A&style=for-the-badge)](https://github.com/wcmCloud/Roland-Aira-Compact-T8/releases/latest)
[![Platforms](https://img.shields.io/badge/macOS%20·%20Windows%20·%20Linux-arm64%20%2B%20x64-2C2C32?style=for-the-badge)](#getting-started)
[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download)
[![CI](https://img.shields.io/github/actions/workflow/status/wcmCloud/Roland-Aira-Compact-T8/ci.yml?branch=master&label=tests&style=for-the-badge)](https://github.com/wcmCloud/Roland-Aira-Compact-T8/actions/workflows/ci.yml)
[![License: MIT or GPL-3.0](https://img.shields.io/badge/license-MIT%20or%20GPL--3.0-2C2C32?style=for-the-badge)](#license)

[**⬇&nbsp;Download**](https://github.com/wcmCloud/Roland-Aira-Compact-T8/releases/latest) &nbsp;·&nbsp;
[**📖&nbsp;User guide**](#getting-started) &nbsp;·&nbsp;
[**🎛&nbsp;Connect the T-8**](#connecting-the-t-8) &nbsp;·&nbsp;
[**🛠&nbsp;Build from source**](#build-packages)

<br>

<table>
  <tr>
    <td width="50%"><img src="docs/screenshots/main-rhythm.png" alt="Rhythm tab: a generated techno pattern with the step inspector and the rhythm generator"></td>
    <td width="50%"><img src="docs/screenshots/main-bass.png" alt="Bass tab: a generated E minor pentatonic line, the piano keyboard and the bass line generator"></td>
  </tr>
  <tr>
    <td align="center"><b>Rhythm</b> — 7-track step grid, step inspector, style-based generator and fills</td>
    <td align="center"><b>Bass</b> — piano-keyboard step entry and a key, scale and chord aware line generator</td>
  </tr>
  <tr>
    <td colspan="2"><img src="docs/screenshots/song-blues.png" alt="Song tab: the song Blues, seven parts with repeats and fills, and the song timeline"></td>
  </tr>
  <tr>
    <td colspan="2" align="center"><b>Song</b> — chain patterns from the banks with repeats and fill bridges, and play the whole song</td>
  </tr>
</table>

</div>

## Highlights

<table>
  <tr>
    <td width="33%" valign="top">
      <h3>🥁 Rhythm editing</h3>
      Click-to-edit grid for all seven T-8 drum tracks, with velocity, probability, sub steps and flams per step,
      and knobs for last step, shuffle and flam.
    </td>
    <td width="33%" valign="top">
      <h3>🎹 Bass editing</h3>
      Select a step and play the note on a C0–C7 piano keyboard; ties, slides and accents; a right-click menu with every note.
    </td>
    <td width="33%" valign="top">
      <h3>🎲 Generators</h3>
      Rhythms in 9 styles and bass lines in 13 scales, seeded so the same settings give the same pattern.
      Vary keeps what you lock; Fill bank writes eight related patterns into empty slots. Undo takes the last change back.
    </td>
  </tr>
  <tr>
    <td valign="top">
      <h3>🔥 Fills</h3>
      Make a build-up fill for any pattern and hear it with the <b>Fill</b> button, just like FILL TRG on the T-8.
    </td>
    <td valign="top">
      <h3>▶️ Play on the T-8</h3>
      Hear your edits through the T-8's own sounds, or drive its sequencer as clock master — with the playing step lit up.
    </td>
    <td valign="top">
      <h3>🎼 Songs</h3>
      Chain patterns from the banks with repeats and fills as bridges, see the song on a colour timeline, and
      play it through the T-8's sounds, on its own sequencer, or on the computer. Saved as <code>.t8song</code> files.
    </td>
  </tr>
  <tr>
    <td valign="top">
      <h3>💾 Load &amp; write</h3>
      Read all 64 patterns from the T-8's USB drive, save sets on your computer, and write them back.
    </td>
    <td valign="top">
      <h3>🎧 Hear it on the computer</h3>
      Leave <b>Output</b> on Auto, or choose Offline. Patterns and songs play here, with six drum kits,
      a simple bass, and a mix for each instrument, so you can write away from the T-8.
      <b>Save</b> and <b>Write to T-8</b> still send the pattern data. The T-8 plays its own sounds.
    </td>
  </tr>
</table>

> [!TIP]
> New here? Download the app and press Play: with no T-8 connected, **Output** on Auto already plays on the computer.
> When the instrument is plugged in, follow [Connecting the T-8](#connecting-the-t-8) —
> **Detect from T-8** sets up the MIDI channels.

## Contents

| Use the editor | Go further |
|---|---|
| [Getting started](#getting-started) | [Loading patterns from the T-8](#loading-patterns-from-the-t-8) (and the factory banks) |
| [Connecting the T-8](#connecting-the-t-8) | [Sending patterns back to the T-8](#sending-patterns-back-to-the-t-8) |
| [The window](#the-window) | [Command line](#command-line) · [Build packages](#build-packages) · [Browser build](#browser-build) |
| [Editing rhythms](#editing-rhythms) · [Generating rhythms](#generating-rhythms) · [Fills](#fills) | [For developers](#for-developers) |
| [Editing bass lines](#editing-bass-lines) · [Generating bass lines](#generating-bass-lines) | |
| [Songs](#songs) · [Playing patterns](#playing-patterns) · [On the computer](#play-on-the-computer) | |

## Getting started

Download the latest version from the [releases page](https://github.com/wcmCloud/Roland-Aira-Compact-T8/releases/latest).
The downloads are self-contained, so there is nothing else to install:

| Computer | Download |
|---|---|
| Mac with Apple Silicon (M1 and later) | `T8Editor-2.0.1-osx-arm64.zip` |
| Mac with Intel | `T8Editor-2.0.1-osx-x64.zip` |
| Windows PC (x64) | `T8Editor-2.0.1-win-x64.zip` |
| Windows on ARM | `T8Editor-2.0.1-win-arm64.zip` |
| Linux x64 | `T8Editor-2.0.1-linux-x64.tar.gz` |
| Linux ARM64 | `T8Editor-2.0.1-linux-arm64.tar.gz` |

- **macOS:** unzip and move *Roland Aira Compact T-8 Editor* to Applications, then open it. The app is signed with
  a Developer ID and notarized by Apple, so it opens without warnings.
- **Windows:** unzip and run `T8Editor.exe`. If SmartScreen warns, choose **More info → Run anyway**.
- **Linux:** unpack and run `./T8Editor`. Your user needs access to the MIDI devices (usually the `audio` group).
  For an app-menu entry with the icon: `cp -r icons ~/.local/share/`, and copy `T8Editor.desktop` to
  `~/.local/share/applications/` with `Exec=` set to the full path of `T8Editor`.

> [!NOTE]
> The macOS app is signed and notarized. On Windows, SmartScreen may ask once before the app opens.

Or run it from source with the [.NET 10 SDK](https://dotnet.microsoft.com/download):

```sh
dotnet run --project src/T8.Editor
```

The editor can also run in a web browser, without live MIDI: see [Browser build](#browser-build).

The version is shown in the title bar, and the ⓘ button in the top bar (or the app menu on macOS) opens the About window.

<img src="docs/screenshots/about.png" alt="The About window" width="440">

The editor opens with the default presets already loaded. An orange line in the status bar says so: the files
are the `original presets` folder shipped with the app, and **Open…** starts there. To edit your own, get the T-8's patterns with
[Load from T-8](#loading-patterns-from-the-t-8), or **Open…** a `BACKUP` folder you copied earlier.

## Connecting the T-8

Connect the T-8 to the computer with a USB cable. It shows up as a MIDI port called **T-8** (on macOS,
"T-8 MIDI IN"). Pick it under **Out** in the top bar; press the refresh button if it isn't listed.

The editor and the T-8 must use the same MIDI channels. Open the MIDI settings with the gear button:

![MIDI settings after detecting the T-8's channels](docs/screenshots/midi-settings.png)

- **Detect from T-8** finds the bass and rhythm channels for you: press it, then press Start on the T-8 and let a
  pattern with drums and bass play. It listens to the T-8 even when **MIDI out** is another port. The editor
  fills in the channels from the notes the T-8 sends. If MIDI out is still that other port, the result says so:
  set MIDI out to the T-8 for Play and Test.
- Or set them by hand to match the T-8's menu (hold SHIFT, press OCT+): bass `bACh` (default 2), rhythm `rhCh`
  (default 10) and pattern select `Pc.Ch` (default 16). Detect finds pattern select too if `tXPc` is on in the
  T-8's menu and you change pattern while it listens; otherwise set it by hand.
- **OFF** (first choice for Bass and Rhythm) works like OFF for `bACh`/`rhCh` on the T-8: the editor sends nothing
  for that part, so Play, audition and Test leave it silent. Use it to hear or play just the drums or just the bass,
  or when the T-8 has that part's channel set to OFF.
- **Test connection** plays kick, snare, closed hat, open hat and a bass note on those channels, and checks that the
  T-8 answers. If you hear nothing, the channels don't match.
- **Drum note numbers** are the notes for each drum (the T-8's defaults are filled in); each box shows the
  drum's icon and takes a number from 0 to 127. **Reset to T-8 defaults** puts back the T-8's channels and notes.
- **Play button** chooses what Play does (see [Playing patterns](#playing-patterns)).
- **Switch the T-8 to the pattern I pick in the editor** (on by default) sends a pattern change whenever you pick a pattern.
  It needs `rXPc` (receive program change) turned on in the T-8's menu.
- **Follow the T-8** (on by default) works the other way round: when you change pattern on the T-8, the editor
  switches to it (turn `tXPc`, transmit program change, on in the T-8's menu), and when you press Play on the T-8,
  the editor shows its playing step and tempo.

> [!TIP]
> The **On the T-8** card lists the T-8 menu settings that match the editor (bACh, rhCh, Pc.Ch, rXPc, tXPc, SYnC);
> hover over one to see what it's for.
>
> Every message in the T-8's MIDI Implementation Chart, and what the editor does with it, is listed in
> [docs/MIDI.md](docs/MIDI.md).

 Press **Save** to keep the settings;
they are remembered between runs.

## The window

The screenshots at the top show the whole window on each tab. From top to bottom:

- **Top bar:** New (64 blank patterns), Open…, Save, Save as…; Load from T-8, Write to T-8, Check and ? (T-8 drive); Copy, Paste and Clear
  for the current pattern (bass and rhythm together); and on the right the MIDI output, refresh, Test, settings, Help (?) and About (ⓘ).
- **Patterns** and **Playback** cards, described below. The Patterns card shows the open folder (e.g. BACKUP) and
  an orange dot and "unsaved changes" while there are unsaved edits; the title bar just shows the app name and version.
- **Rhythm**, **Bass** and **Song** tabs (a rounded selector with icons; the open tab is a raised orange pill): the editors,
  their generators, and songs.
- **Status bar:** what just happened on the left, the MIDI channels in use on the right, and an orange chip such as
  **v2.0.2 available** when a newer version is out (see [Updates](#updates)).

### Help

Press **F1** (or the **?** button in the top bar, or **Help** in the macOS app menu) to open the help at the topic
for the tab you're on; in the MIDI settings window F1 opens the MIDI settings topic. The help window has a search
box, the topics (getting started, loading and sending patterns, rhythm and bass editing, the generators, fills,
songs, MIDI settings, shortcuts, about) and an **Online guide** button for this page.

The small **(?)** icons next to the panels show a short popup about that panel, with **More in the Help window**
to open the full topic. The help is written as Markdown in [docs/help](docs/help) and built into the app.

![The help window](docs/screenshots/help.png)

### Updates

When the editor starts it asks GitHub, at most once a day and in the background, whether a newer version has been
released. If so, an orange chip appears in the status bar; click it to open the release page. **Check for updates**
in the About window (or **Check for Updates…** in the macOS app menu) asks right away and says whether you're up to
date.

The check is a plain request to GitHub's public "latest release" address
(`api.github.com/repos/wcmCloud/Roland-Aira-Compact-T8/releases/latest`). It sends no personal data and no
identifiers, only the editor's name and version as the User-Agent; pre-releases and drafts are ignored, and when
GitHub can't be reached the startup check stays silent. Turn it off with **Check for updates on startup** at the
bottom of the MIDI settings window.

### Patterns

![The pattern grid](docs/screenshots/patterns.png)

The T-8 has 4 banks of 16 patterns; each pattern has a rhythm part and a bass part. Click any cell to edit that
pattern. The current pattern is outlined in orange, empty patterns are dimmed, and the fill pattern (see
[Fills](#fills)) is outlined in blue.

### Playback

![The playback controls](docs/screenshots/playback.png)

- **Output:** Auto, T-8, or Offline. Auto plays on the computer when the T-8 isn't available. Offline always plays here, and shows the kit, the volume and **Sound settings**. See [Play on the computer](#play-on-the-computer).
- **BPM** knob: the tempo for Play. **Follow clock** makes Play wait for an external MIDI clock instead.
- **Play**, **Pause**, **Stop**: play the current pattern (Play lights green while playing). Pause keeps the place:
  Play (or Pause again) carries on from there, and in sync mode the T-8 gets MIDI Continue. Stop goes back to the start.
- **Fill**: play the fill pattern once after this loop, see [Fills](#fills).
- **Select on T-8**: switch the T-8 to the current pattern.
- **Audition**: play each step on the T-8 as you click it.
- **Show playing step**: highlight the step being played, and the bass note on the keyboard, in yellow.
- When you press Play on the T-8 itself, the Playback card shows **T-8 playing** and its tempo, and the playing step
  follows the T-8 (see *Follow the T-8* below).

### Knobs

Drag a knob up or down to turn it (hold Shift to turn it slowly), or use the scroll wheel or the arrow keys.
Double-click a knob to put it back to its default.

## Editing rhythms

![The rhythm grid and the step inspector](docs/screenshots/rhythm-editor.png)

Each row is one of the T-8's tracks, with a small icon by its name: Accent (lightning bolt), Bass drum, Snare, Tom,
Clap, Closed hat and Open hat. (The T-8's
pattern files also have a CY cymbal track, but the T-8 has no cymbal sound, so the editor hides it; anything
stored in it is kept when you save.) Each column is one of 32 steps; the brighter columns are the beats.

- Click a cell to turn it on or off. The cell you clicked is outlined in white and shown in the inspector on
  the right.
- **Inspector** (an orange panel, the same component as the blue multi-select one, in the same place): an **ON** chip, **Velocity** (v.0–v.10, the T-8 uses v.7 for new notes), **Probability** (how often the step
  plays, as on the T-8), **Sub step** (Half, Third or Quarter: 2, 3 or 4 hits in the step; Flam: a quiet hit just
  before) and the sub step's own probability.
- **Pattern** knobs: **Last step** (1–32, steps after it are dimmed), **Shuffle** (0–200, delays every second
  16th) and **Flam** (0–100, the spacing of a flam's two hits).
- **Rows:** click a row's name to select it (outlined orange). The icons at the end of each row **copy** the row,
  **paste** a copied row over it, and **clear** it. Copying takes every step (on/off, velocity, probability, sub
  step), and the copied row stays available when you switch pattern, so you can paste it into a row of another
  pattern. With a row selected, **Cmd/Ctrl+C** and **Cmd/Ctrl+V** copy and paste too.

### Editing several steps at once

**Ctrl-click** (Cmd-click on macOS) or **Shift-click** active steps to pick them; they get a blue outline, and
**Select all active steps** picks every active step. The panel on the right then sets **Velocity**,
**Probability**, **Sub step** and **Sub step probability** for all of them: press **Apply** to write the values
to every picked step and clear the selection, or **Clear selection** to leave them as they were. Inactive steps
can't be picked, and switching a picked step off drops it from the selection.

![Six closed hats picked, with the panel to set them together](docs/screenshots/rhythm-multiselect.png)

## Generating rhythms

![The rhythm generator](docs/screenshots/rhythm-generator.png)

The rhythm generator is folded under **Rhythm generator** at the bottom of the Rhythm tab. Open it to write a new drum pattern into the current pattern, up to its last step.

- **Style:** Techno, House, Electro, Breakbeat, Hip-hop / boom bap, Trap, Drum & bass, Minimal / acid or Random.
  Every style has hits that always play, like the four-on-the-floor kick and the off-beat open hats in techno,
  and hits that only play some of the time.
- **Instruments:** the BD, SD, TOM, CLAP, CH and OH chips (each with its drum icon) switch drums on and off for the
  generator; the ones in use are lit blue.
- **Lock:** the smaller orange chips under the instruments. A lit lock is kept by Vary. The kick starts locked.
  Generate ignores the locks and replaces the whole pattern. Snare, tom and clap hits stay either way; locking
  them also keeps their ghost notes and step probability.
- **Build-up at end:** adds snare and tom hits in the last four steps.

| Knob | What it does |
|---|---|
| Density | 50% follows the style; lower thins out the optional hits, higher adds more |
| Variation | Adds hits the style wouldn't play and drops some optional ones. Vary uses it for how far the hats move |
| Accents | Accents on the T-8's accent track, mostly on the beat |
| Ghost notes | Quiet extra snare and hat hits between the main ones. Vary rewrites these unless that drum is locked |
| Rolls | Hat rolls (sub steps) and snare flams |
| Live variation | Gives some optional hits a step probability of 50–80%, so the T-8 itself plays the pattern a little differently every loop. Vary rewrites that probability when this is above zero |

Generate, Vary, Fill bank, Randomize, Undo and Seed sit together in the **Actions** panel on the right of each generator.

- **Generate** replaces the whole pattern. The same settings and seed always give the same pattern, so you can
  change one knob and press Generate again for a new pattern with the same feel.
- **Vary** keeps what you lock and rewrites the movement around it: hats and ghost notes, and step probability
  when Live variation is up. Press it again for another take. The seed stays put, so Generate can still bring
  the original pattern back.
- **Fill bank** writes eight related patterns into the next empty slots, close to this one first and further
  away last, and copies the bass line into each so a song has somewhere to go. It skips slots that already
  have notes, and wraps into the next bank when this one runs out.
- **Randomize** picks a new seed and replaces the pattern: a different one in the same style.
- **Undo** (Cmd/Ctrl+Z, and the Undo button) walks back through every change to the open patterns: a cell, a
  cleared or pasted row, a pasted pattern, a transpose, and Generate, Vary, Randomize, Fill bank or Make fill.
  Shift+Cmd/Ctrl+Z redoes. It is greyed out when there is nothing to undo. Switching pattern does not drop the history.
- **Seed:** type a number to get a generated pattern back.

The generator never puts the closed and open hat on the same step, because the T-8's open hat cuts off the closed one.

## Fills

On the T-8 a fill is just another pattern: SHIFT + STEP 8 (FILL PTN) picks which pattern is the fill, and
SHIFT + STEP 7 (FILL TRG) plays it once before going back to the main pattern.

![A fill made from the techno pattern](docs/screenshots/fill-pattern.png)

- Set **Fill pattern** in the rhythm generator (pattern 16 of the current bank by default) and press **Make fill**.
  It writes a fill for the pattern you're editing into that slot: the same groove for the first half, then snare
  and tom hits that get denser, louder and rolled towards the end, landing on kick, open hat and accent. It uses
  the generator's instrument switches and seed; **Undo** takes it back.
- Press **Fill** in the Playback card while a pattern plays: the fill plays once, starting exactly at the end of the
  current loop, then the pattern carries on. The bass keeps playing under it.
> [!IMPORTANT]
> After **Write to T-8**, pick the fill on the T-8 itself with **SHIFT + STEP 8** (the T-8 has no MIDI messages for
> this), then trigger it with **SHIFT + STEP 7**.

## Editing bass lines

![The bass steps and keyboard](docs/screenshots/bass-editor.png)

Each column is one step: its note, its state, semitone up/down, and Accent and Slide.

- Click a step's note or its number to select it (outlined in white); its note lights up orange on the keyboard.
- The **Step editor** sets the pattern's **Key**, **Scale** and **Chords**. Opening a pattern sets the key
  and scale from the notes already in the line. **Colours** starts off, so the keyboard is plain. Turn it on
  and bright keys are in the scale, pink keys are the selected step's chord (root, third and fifth, named
  under **Tones**), and grey keys are outside the scale. A grey key still plays. Generate and Vary use this same key.
- Click a key on the **keyboard** to give the selected step that note. The step is turned on, you hear the note
  on the T-8, and the selection moves to the next step, so you can play a line in key by key. Turn off
  **Next step** (next step after a note, in the **Step editor** panel above the keyboard) to stay on the same step. The
  chevrons there move the selection. The pink keys move with the selection when a progression changes chord.
- The state button cycles **Off → Note → Tie**. A tie holds the previous note through the step.
- The **Pattern** panel above the steps holds **Last step** (1–32), **Triplet** (lit orange when on) and
  **Transpose** (−12, −1, +1, +12 semitones for the whole line).
- **Right-click a step** for every note in the T-8's range (C0–C7) by octave, plus Off/Note/Tie, Accent and Slide:

  ![The step menu](docs/screenshots/bass-step-menu.png)

## Generating bass lines

![The bass line generator](docs/screenshots/bass-generator.png)

The bass line generator is folded under **Bass generator** at the bottom of the Bass tab. Open it to write a new line into the current pattern, up to its last step. It follows the **Key**,
**Scale** and **Chords** on the step editor, the same ones the keyboard lights.

- **Key:** C to B.
- **Scale:** major, natural minor, harmonic minor, melodic minor, major and minor pentatonic, blues, Dorian,
  Phrygian, Lydian, Mixolydian, Locrian and Phrygian dominant.
- **Chords:** none (stays on the root), I – IV – V – I, I – V – vi – IV, i – VI – III – VII, i – VII – VI – VII,
  i – iv or ii – V – I, and how many steps each chord lasts (4, 8, 16 or 32). Chords are built from the scale, so
  in E harmonic minor the V chord is B major.
- **Lock roots:** on by default. Vary keeps the octave of a chord root that falls on the beat. The rhythm and
  the pitches always stay.

| Knob | What it does |
|---|---|
| From octave | Octave of the lowest note (1 is the classic bass range) |
| Octaves | How many octaves the line may span |
| Notes | How often a step plays a new note (beats get a bonus) |
| Chord tones | How often a note on the beat is the chord's root, third or fifth |
| Ties | How often a rest after a note holds the note instead |
| Slides | How often a note slides into the next |
| Accents | How often a note is accented |
| Octave jumps | How often a note jumps an octave up or down. Vary uses this for notes that aren't a locked root on the beat |

The line always starts on the root, each chord change starts on that chord's root, and it moves mostly in small
steps.

**Generate** replaces the whole line, and **Randomize** does the same with a new seed. **Vary** keeps the rhythm
and every pitch; other notes can jump an octave, and roots on the beat stay put while Lock roots is on. Press
Vary again for another take; the seed stays put. **Fill bank** writes eight related lines into the next empty
slots, close to this one first, and copies the drum pattern into each. **Undo** (Cmd/Ctrl+Z) and **Seed** work as for rhythms.

## Songs

![The Song tab](docs/screenshots/song-blues.png)

The **Song** tab chains patterns from the banks into a song.

1. With the Song tab open, **click a pattern in the pattern grid** at the top: it's added to the end of the song,
   named "Bank n - Pattern y". Click the next one, and so on. (**Add selected pattern** does the same for the
   pattern that's already open.) To get related patterns to chain, press **Fill bank** in the rhythm or bass
   generator: it writes eight variations of the open pattern into the next empty slots.
2. For each entry set the **bank** and **pattern**, how many times it **repeats**, a **name** and a **colour**
   (click the swatch to change it). **Steps** shows how long one pass of the pattern is (its last step).
3. Turn on **FILL** to play a fill pattern once after the repeats, as a bridge into the next entry, and pick the
   fill pattern (same bank; 16 by default, as made by [Make fill](#fills)).
4. Use the icon buttons at the end of a row: ▶ plays the song from there, the chevrons move it up or down, copy
   duplicates it and the bin removes it. **FILL** (lit blue when on) adds a fill into the next entry.

Press **PLAY SONG** to play it. The playing entry is outlined in green, the timeline fills up as the song plays,
and the bottom row shows what's playing now (with the repeat, e.g. 2/4), what comes next, the step and the time.
**PREVIOUS** and **NEXT** jump between entries. **Click a block on the timeline** to play that part next: it
starts as soon as the pattern playing now has finished (outlined in white until then), so you can perform the
song live; when the song is stopped, clicking a block plays the song from there. 

The **Loop** menu sets what happens at the end:

- **Play once:** the song stops after the last entry.
- **Loop whole song:** after the last entry (and its fill) it starts again from the first, and keeps going until
  you press Stop. This is saved with the song.
- **#n: an entry:** keep repeating just that entry while you work on it.

What PLAY SONG does follows **Output** and the Play mode in the MIDI settings:

- **On the computer** (Output Auto when the T-8 isn't available, or Offline): the song plays here with the kit and mix from the Playback card.
- **Through the T-8's sounds:** the editor plays the whole song as notes, straight from the patterns in the editor.
- **On the T-8's own sequencer:** the editor selects the first pattern, sends the clock, and as each pattern
  starts it tells the T-8 the next one, which the T-8 switches to when the current pattern ends. The T-8 needs
  the same patterns as the editor (**Write to T-8** first), `rXPc` on and `SYnC` set to AUTO or USB.

**Export song as MIDI…** writes one pass of the arrangement, including repeats and fills, the tempo and entry markers. The Loop menu does not repeat the file.

- **Notes** is the drum and bass arrangement, on the channels from the MIDI settings. Parts set to OFF are left out.
- **Programs** is pattern changes the T-8 can follow. Load the same patterns onto the T-8, turn `rXPc` on, set `SYnC` to USB or AUTO, and send the file plus MIDI clock to the T-8. Start from the beginning so the first pattern is selected while the T-8 is stopped.

**Follow DAW MIDI clock** runs the song from Start, Stop, Continue and clock on an input port. Press **Play song** to arm, then start the DAW. Use a dedicated input from the DAW (IAC on Mac, loopMIDI on Windows), not the T-8's own output. In notes mode the editor sends the arrangement to the selected output, including the computer when Output is Offline. In sequencer mode it forwards the clock to the T-8 and queues pattern changes. Leaving the Song tab disarms it.

### Copying a song into a bank

To put a song on the T-8 as patterns you can chain by hand, pick a bank under **Copy to bank** and press
**Copy**. The song's patterns are copied into that bank in song order: entry 1 becomes pattern 1, entry 2
pattern 2, and so on, followed by the fill patterns (each once), and the rest of the bank is left empty. A bank
holds 16 patterns, so a song can have at most 16 entries and fills together; repeats don't use extra slots.

The editor takes a copy of every pattern the song uses *before* it writes anything, so a song made from the
patterns of the very bank it replaces still copies correctly. Afterwards the song is set to play the copies, so it
sounds the same. You're asked to confirm first, because the whole bank is replaced; then **Save** and **Write to
T-8** as usual.

**Save song** / **Open song…** use `.t8song` files, a small JSON format described in
[docs/SONG-FORMAT.md](docs/SONG-FORMAT.md). A song refers to bank and pattern numbers, so it plays whatever patterns
are open; the tempo is saved with it. On macOS, Save song can open Documents, Downloads and the sidebar.

## Playing patterns

What **Play** does is set in the MIDI settings:

- **Play the edited pattern through the T-8's sounds:** the editor sends the pattern as notes and the T-8 plays
  them with its sounds. You hear your edits as you make them (the preview restarts after generating), and the Fill
  button works. Stop the T-8's own sequencer first so it doesn't play on top.
- **Run the T-8's own sequencer with the computer as clock master:** the editor switches the T-8 to the pattern
  and sends MIDI clock, so the T-8 plays its stored pattern at the editor's tempo. Set the T-8's `SYnC` to AUTO or
  USB and turn `rXPc` on.

### Play on the computer

You can hear a pattern or a song on the computer. On the Playback card, **Output** is **Auto**, **T-8**, or **Offline**.

![Playback with Output set to Offline: a drum kit, volume and Sound settings](docs/screenshots/offline-playback.png)

- **Auto** plays on the T-8 when one is connected, and on the computer when there is no MIDI output or the T-8 is in drive mode.
- **Offline** always plays on the computer, including while the T-8 is plugged in.
- **T-8** plays only on the instrument. If it isn't available, Play says so.

When playback is on the computer, pick a drum kit and a **Volume**. **Sound settings** opens the rest:

![Sound settings: audio output, bass voice and the instrument mix](docs/screenshots/offline-sound-settings.png)

- **Audio output:** the computer's playback device. Refresh lists them again.
- **Bass voice:** saw or square, with cutoff, resonance, decay and slide. The bass is a simple synth.
- **Instrument mix:** kick, snare, tom, clap, closed hat, open hat and bass. 0% mutes that part.

The kits are Classic Analog, Deep Electro, Tight Machine, Bright Acid, Warm Tape and Gritty Club. They are drum samples for writing and trying ideas, with a short bass sound. A drum keeps ringing past the end of the bar, and the next hit of that drum starts it again. **Save** and **Write to T-8** still send the pattern data, and the T-8 plays that pattern with its own sounds.

**Follow clock** makes Play wait for an external MIDI clock. Choose an input that carries the clock from a DAW
(IAC on Mac, loopMIDI on Windows), not the T-8's own output, then press Play and start that clock. The same
**Output** is used, so a pattern can follow that clock on the computer or on the T-8.

With **Show playing step** on, the playing step is outlined in yellow on both tabs, and the bass note being played
lights up yellow on the keyboard. Each part loops on its own length, as on the T-8.

## Loading patterns from the T-8

The T-8 doesn't send its patterns over MIDI. Instead it can show up on your computer as a USB drive with a
`BACKUP` folder holding all 64 patterns (4 banks × 16), one file per pattern for the rhythm and one for the bass.

### 1. Switch the T-8 into drive mode

1. Connect the T-8 to the computer with a USB cable (the same one used for MIDI).
2. Switch the T-8 **off**.
3. **Hold down the PLAY button and switch the T-8 on.** Keep holding PLAY until the step buttons start lighting up.
4. Wait about a minute: the step buttons light up one after another to show the progress. When the drive is
   ready, a drive named **T-8** appears on the computer (in Finder on macOS, in File Explorer on Windows, under
   `/media` on Linux).

> [!NOTE]
> While the T-8 is in drive mode it isn't a MIDI device, so Play, Test and Detect don't work until you switch
> it off and on again normally.

### 2. Load the patterns into the editor

Press **Load from T-8** in the top bar. The editor finds the T-8 drive and opens its `BACKUP` folder; the 64
patterns appear in the pattern grid.

**Load from T-8** and **Write to T-8** are only enabled while the T-8 drive is connected; the dot next to them
turns green when it is. The editor looks for the drive when it starts and whenever you come back to its window;
press **Check** to look again, and the **?** button explains how to put the T-8 in drive mode.

Then press **Save as…** and pick a folder on your computer, so you keep a copy after the T-8 is switched off.
That copy is a normal backup: you can open it again any time with **Open…**, without the T-8 connected.

> [!TIP]
> If **Load from T-8** stays greyed out, wait until the step buttons stop counting and press **Check**, or use **Open…**
> and choose the `BACKUP` folder on the T-8 drive yourself.

When you're done, eject the T-8 drive (drag it to the Trash on macOS, or right-click it and choose **Eject** on
Windows) and switch the T-8 off.

### Getting the factory (default) patterns

There are two ways to start from the patterns the T-8 came with:

- **Without touching the T-8:** this repository includes a backup of the T-8's factory patterns in the
  [`original presets`](<original presets>) folder. The editor loads that folder when it starts, and **Open…** starts there.
- **From the T-8 itself, with a factory reset.** This puts the factory patterns back on the T-8, then you load
  them as above.

  > [!CAUTION]
  > A factory reset **erases every pattern on the T-8**. Load and **Save as…** your own patterns first.

  1. Hold down the **SLIDE (WRITE)** button and switch the T-8 on. The display shows `FACt` and the ACCENT
     button blinks. (To cancel, just switch it off.)
  2. Press **ACCENT**. When the display shows `dOnE` and all the buttons blink, switch the T-8 off and on again.
  3. Follow [Switch the T-8 into drive mode](#1-switch-the-t-8-into-drive-mode) and
     [Load the patterns into the editor](#2-load-the-patterns-into-the-editor).

## Sending patterns back to the T-8

The T-8 loads patterns from a `RESTORE` folder on its drive when you press ACCENT. **Write to T-8** fills that
folder for you.

1. Edit your patterns in the editor and **Save** them (so you have a copy on the computer).
2. Put the T-8 in drive mode: switch it off, then **hold PLAY and switch it on**, and wait about a minute for the
   **T-8** drive to appear ([details](#1-switch-the-t-8-into-drive-mode)).
3. Press **Write to T-8** in the top bar and confirm. The editor writes all 64 patterns (bass and rhythm) into
   the drive's `RESTORE` folder.
4. **Eject** the T-8 drive on the computer and wait until it's gone.
5. **Press the ACCENT button on the T-8.** It loads the patterns from the `RESTORE` folder.
6. **Wait until the display shows `dOnE`**, then switch the T-8 off. Switch it on normally to play your patterns.

> [!WARNING]
> Writing replaces **all 64 patterns** on the T-8 with the ones in the editor, so load and save the T-8's
> current patterns first if you want to keep them. Don't switch the T-8 off before it shows `dOnE`.

> [!TIP]
> You can try a pattern before writing it: with the T-8 connected normally (not in drive mode), press **Play** to
> hear the pattern through the T-8's sounds straight from the editor.

The file format is described in [docs/PRM-FORMAT.md](docs/PRM-FORMAT.md) and the MIDI details in [docs/MIDI.md](docs/MIDI.md).

## Command line

The `t8` tool covers the MIDI side without the editor (add `--bass-ch off` or `--rhythm-ch off` to leave a part
silent):

```sh
dotnet run --project src/T8.Cli -- ports
dotnet run --project src/T8.Cli -- detect
dotnet run --project src/T8.Cli -- test --rhythm-ch 10 --bass-ch 2
dotnet run --project src/T8.Cli -- select 2 5
dotnet run --project src/T8.Cli -- preview BACKUP 1 1 --bpm 125
dotnet run --project src/T8.Cli -- clock --bpm 125
dotnet run --project src/T8.Cli -- export BACKUP 1 1 pattern.mid
```

## Build packages

```sh
scripts/publish.sh                 # all six packages into artifacts/
scripts/publish.sh osx-arm64       # just one: osx-arm64, osx-x64, win-arm64, win-x64, linux-arm64, linux-x64
VERSION=2.0.1 scripts/publish.sh   # another version (default: <Version> in src/T8.Editor/T8.Editor.csproj)
```

Packages are self-contained, so no .NET install is needed to run them. On macOS the app is signed ad hoc
(Apple Silicon only runs signed code) unless you set up Developer ID signing: copy
`scripts/signing.local.env.example` to `scripts/signing.local.env` (git-ignored) and fill in your certificate's name and
a `notarytool` keychain profile. The app is then signed with the hardened runtime (`scripts/Entitlements.plist`),
notarized by Apple, stapled and checked with `spctl`. `NOTARIZE=0` signs without notarizing. On Windows you can also run `scripts/publish.ps1`
for the two Windows packages. GitHub Actions (`.github/workflows/ci.yml`) runs the tests on all three OSes and
builds the packages on every push.

### Browser build

The editor also builds as a static web page (WebAssembly). It needs the `wasm-tools` workload:

```sh
dotnet workload install wasm-tools   # once
scripts/package-browser.sh           # artifacts/T8Editor-web.zip
```

Unzip it into a folder on any web server. To try it on your own computer, run `python3 -m http.server 8080` in that folder
and open `http://localhost:8080`; opening `index.html` as a file doesn't work.

It is the same editor, with these differences:

- **Patterns go in and out as a `.zip`** with the `BASS` and `RHYTHM` folders. Desktop Chrome and Edge can also open the
  T-8 drive itself: press **Check** and choose it.
- **It plays on the computer only.** Playing through the T-8, its sequencer and following a MIDI clock need the desktop app.
- **It starts with blank patterns.** The `original presets` aren't included.

> [!IMPORTANT]
> The page keeps patterns and songs in memory only. Export them before you close or reload it.

### App icon

The icon is an SVG, `assets/icon/app-icon.svg`. After changing it, run `scripts/render-icon.sh` and commit the
results: `app-icon.ico` (Windows, 16–256 px), `app-icon.icns` (macOS, 16–1024 px) and `png/app-icon-<size>.png`
(Linux and the window icon). The publish scripts put them into the exe, the .app bundle and the Linux package.

### Making a release

Set `<Version>` in `src/T8.Editor/T8.Editor.csproj` (and add `scripts/release-notes-<version>.md`) in a pull request.
Once CI is green and it's merged, update master and run:

```sh
git checkout master && git pull origin master
RELEASE_NOTES=scripts/release-notes-<version>.md scripts/release.sh
```

It checks that master matches GitHub's, builds the six packages (signed and notarized on macOS when set up), tags
`v<version>`, and creates the GitHub release with them, using the release notes as the description (needs the GitHub
CLI, `gh`, signed in). Release tags (`v*`) are protected: they can be created but not moved or deleted.

### Contributing

`master` is protected. Every change goes in through a pull request:

1. Work on a branch and open a pull request against `master`.
2. Wait for CI to pass on macOS, Windows and Ubuntu, with the branch up to date with `master`, and resolve any review
   comments.
3. The maintainer (@wcmCloud, who is asked to review every pull request through `.github/CODEOWNERS`) merges it.

Nobody pushes to `master` directly, and force pushes and deleting `master` are blocked.

## For developers

### Projects

| Project | What it does |
|---|---|
| `src/T8.Core` | Reads and writes the T-8's `.PRM` pattern files ([format](docs/PRM-FORMAT.md)) |
| `src/T8.Midi` | USB MIDI with [DryWetMIDI](https://github.com/melanchall/drywetmidi): pattern select, preview through the T-8's sounds, MIDI clock, `.mid` export ([notes](docs/MIDI.md)) |
| `src/T8.Audio` | Computer playback when Output is Offline: drum samples, a bass synth and a per-instrument mix |
| `src/T8.Editor` | The editor (Avalonia), as the desktop app and as the UI of the browser build: rhythm grid with a step inspector, bass lane, bank/pattern picker, copy/paste, preview and audition on the T-8 |
| `src/T8.Editor.Browser` | The browser build's host: Web Audio output, `.zip` import and export, the T-8 drive, settings in localStorage |
| `src/T8.Cli` | Command-line tool (`t8`) for the MIDI side |
| `tests/*.Tests` | One test project per project above (except `T8.Editor.Browser`), including headless UI tests of the editor |

### Plans

Next step: **Setlist T-8**, a VST3/AU plugin that plays the editor's songs in sync with a DAW (parked for now).
A Mac App Store version is written up in [docs/plans](docs/plans). Song MIDI export and following a DAW clock
are already in the editor.

### Tests and screenshots

```sh
dotnet test
```

The screenshots in this guide are rendered by the editor's UI tests at a MacBook Air 13" window size
(1470 points wide) at Retina 2×. To update them:

```sh
T8_DOCS_DIR=$PWD/docs/screenshots dotnet test tests/T8.Editor.Tests --filter DocsScreenshots
```

## License

Copyright © 2026 Christos Christodoulidis.

This project is **dual-licensed**: you may use, copy, modify and distribute it under the terms of **either**

- the [MIT License](LICENSE-MIT), or
- the [GNU General Public License v3.0](LICENSE-GPL-3.0) (GPL-3.0-only),

at your choice (SPDX: `MIT OR GPL-3.0-only`). Contributions are accepted under the same terms.

The editor uses [Avalonia](https://avaloniaui.net), [DryWetMIDI](https://github.com/melanchall/drywetmidi) and
[CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet), all MIT-licensed. Computer playback uses
Michael Fischer's TR-808 samples (CC0-1.0), from the [TidalCycles copy](https://github.com/tidalcycles/sounds-tr808-fischer).
The bass on the computer is synthesized in the app.

Roland, AIRA and T-8 are trademarks of Roland Corporation. This is an independent project, not made or endorsed by
Roland. The factory patterns in `original presets` and the owner's manual in `docs` are Roland's and are not covered by the
licenses above. Routing a song into a DAW is in [Using a song in a DAW](docs/help/song.md#use-a-song-in-a-daw).
