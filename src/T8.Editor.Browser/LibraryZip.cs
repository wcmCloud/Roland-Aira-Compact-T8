using System.IO.Compression;
using System.Text.RegularExpressions;
using T8.Core.Patterns;

namespace T8.Editor.Browser;

/// <summary>Reads and writes T-8 backup .zip files: the BASS and RHYTHM folders, as the T-8 expects them.</summary>
public static partial class LibraryZip
{
    [GeneratedRegex(@"^T8_(BASS|RHYTHM)_PTN(\d\d)_(\d\d)\.PRM$", RegexOptions.IgnoreCase)]
    private static partial Regex PatternFileName();

    [GeneratedRegex(@"^PTN_BANK(\d\d)$", RegexOptions.IgnoreCase)]
    private static partial Regex BankFolderName();

    private const long MaxEntryBytes = 1 << 20;

    /// <summary>One pattern file found in a zip: its folder prefix and where it belongs.</summary>
    private sealed record Found(string Prefix, string Part, int Bank, int Pattern, ZipArchiveEntry Entry);

    /// <summary>
    /// Extracts the 128 pattern files of a backup zip into <paramref name="destination"/> (which then holds BASS and
    /// RHYTHM) and returns true. BASS and RHYTHM may be at the top of the zip or inside any one folder (BACKUP,
    /// RESTORE, the zip's own name...). Names are matched without regard to case. When the zip holds several such folders,
    /// the top level wins, then BACKUP, then RESTORE, then the first by name.
    /// </summary>
    public static bool TryImport(byte[] zip, string destination, out string error)
    {
        error = "";
        ZipArchive archive;
        try
        {
            archive = new ZipArchive(new MemoryStream(zip), ZipArchiveMode.Read);
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException)
        {
            error = "That file isn't a readable .zip.";
            return false;
        }

        using (archive)
        {
            var found = new List<Found>();
            foreach (var entry in archive.Entries)
            {
                var parts = entry.FullName.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 3 || parts.Any(p => p.Equals("__MACOSX", StringComparison.OrdinalIgnoreCase)))
                    continue;
                // ".../BASS/PTN_BANK01/T8_BASS_PTN01_01.PRM": the folder prefix is empty or one folder.
                var at = parts.Length - 3;
                if (at > 1) continue;
                var part = parts[at].ToUpperInvariant();
                var bank = BankFolderName().Match(parts[at + 1]);
                var file = PatternFileName().Match(parts[at + 2]);
                if (part is not ("BASS" or "RHYTHM") || !bank.Success || !file.Success) continue;
                if (!file.Groups[1].Value.Equals(part, StringComparison.OrdinalIgnoreCase)) continue;
                var b = int.Parse(bank.Groups[1].Value);
                var bankInFile = int.Parse(file.Groups[2].Value);
                var p = int.Parse(file.Groups[3].Value);
                if (b != bankInFile || b is < 1 or > PatternLibrary.BankCount || p is < 1 or > PatternLibrary.PatternsPerBank) continue;
                if (entry.Length is <= 0 or > MaxEntryBytes) continue;
                found.Add(new Found(at == 0 ? "" : parts[0], part, b, p, entry));
            }

            var best = found.GroupBy(f => f.Prefix)
                .Select(g => (Prefix: g.Key, Files: g.GroupBy(f => (f.Part, f.Bank, f.Pattern)).Select(x => x.First()).ToList()))
                .OrderByDescending(g => g.Files.Count == 2 * PatternLibrary.BankCount * PatternLibrary.PatternsPerBank)
                .ThenBy(g => g.Prefix.Length == 0 ? 0 : g.Prefix.Equals("BACKUP", StringComparison.OrdinalIgnoreCase) ? 1
                    : g.Prefix.Equals("RESTORE", StringComparison.OrdinalIgnoreCase) ? 2 : 3)
                .ThenBy(g => g.Prefix, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();
            if (best.Files is null)
            {
                error = "No BASS and RHYTHM folders with T-8 pattern files (PTN_BANK01…) were found in that .zip.";
                return false;
            }
            var expected = 2 * PatternLibrary.BankCount * PatternLibrary.PatternsPerBank;
            if (best.Files.Count != expected)
            {
                var have = best.Files.Select(f => (f.Part, f.Bank, f.Pattern)).ToHashSet();
                var missing = new List<string>();
                for (var b = 1; b <= PatternLibrary.BankCount; b++)
                    for (var p = 1; p <= PatternLibrary.PatternsPerBank; p++)
                    {
                        if (!have.Contains(("BASS", b, p))) missing.Add($"BASS bank {b} pattern {p}");
                        if (!have.Contains(("RHYTHM", b, p))) missing.Add($"RHYTHM bank {b} pattern {p}");
                    }
                error = $"The .zip has {best.Files.Count} of the {expected} pattern files (missing {missing.Count}, e.g. {string.Join(", ", missing.Take(3))}).";
                return false;
            }

            if (Directory.Exists(destination)) Directory.Delete(destination, recursive: true);
            foreach (var f in best.Files)
            {
                var target = f.Part == "BASS" ? PatternLibrary.BassPath(destination, f.Bank, f.Pattern) : PatternLibrary.RhythmPath(destination, f.Bank, f.Pattern);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                using var input = f.Entry.Open();
                using var output = File.Create(target);
                input.CopyTo(output);
            }
            return true;
        }
    }

    /// <summary>
    /// Zips the BASS and RHYTHM folders of <paramref name="folder"/> with those two folders at the top of the zip,
    /// the layout of the T-8's RESTORE folder. Files are stored exactly as written by <see cref="PatternLibrary.Save"/>.
    /// </summary>
    public static byte[] Export(string folder)
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, bytes) in PatternFiles(folder))
            {
                var entry = archive.CreateEntry(name, CompressionLevel.Optimal);
                using var output = entry.Open();
                output.Write(bytes);
            }
        }
        return stream.ToArray();
    }

    /// <summary>The pattern files of a library folder as ("BASS/PTN_BANK01/T8_BASS_PTN01_01.PRM", bytes), in a fixed order.</summary>
    public static IEnumerable<(string Name, byte[] Bytes)> PatternFiles(string folder)
    {
        for (var b = 1; b <= PatternLibrary.BankCount; b++)
        {
            for (var p = 1; p <= PatternLibrary.PatternsPerBank; p++)
            {
                yield return ($"BASS/PTN_BANK{b:00}/T8_BASS_PTN{b:00}_{p:00}.PRM", File.ReadAllBytes(PatternLibrary.BassPath(folder, b, p)));
                yield return ($"RHYTHM/PTN_BANK{b:00}/T8_RHYTHM_PTN{b:00}_{p:00}.PRM", File.ReadAllBytes(PatternLibrary.RhythmPath(folder, b, p)));
            }
        }
    }
}
