using System.Runtime.Versioning;

namespace Provident.Foundations.IO.FileTypes;

/// <summary>
/// Provides the list of known file types for a linux operating system.
/// </summary>
public class LinuxFileTypeProvider : IFileTypeProvider
{
    #region Private Member Declarations
    private const string DirectoryMime = "mime";
    private const string DirectoryDefaultShare = "/usr/local/share:/usr/share";
    private const string EnvironmentVarXdg = "XDG_DATA_DIRS";
    private const char Delimiter = ':';
    private const char FileDelimiter = '#';
    private const string Globs = "globs2";
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Gets the list of file types from the operating system.
    /// </summary>
    /// <returns>
    /// A <see cref="List{T}"/> of <see cref="FileTypeInfo"/> instance containing the list of known file types.
    /// </returns>
    [SupportedOSPlatform("linux")]
    public List<FileTypeInfo> GetFileTypes()
    {
        var dirs = GetMimeDirectories();
        var lines = new List<string>();

        // Directories are in precedence order; ParseGlobs keeps the first entry on equal weights.
        foreach (string dir in dirs)
        {
            string globs = Path.Combine(dir, Globs);
            if (File.Exists(globs))
            {
                lines.AddRange(File.ReadLines(globs));
            }
        }

        return ParseGlobs(lines);
    }

    /// <summary>
    /// Parses lines in the shared MIME "globs2" format (weight:mime:glob[:flags]).
    /// </summary>
    /// <param name="lines">The lines, in precedence order.</param>
    /// <returns>The file types found for simple "*.ext" globs; the highest weight wins, ties go to the earliest line.</returns>
    internal static List<FileTypeInfo> ParseGlobs(IEnumerable<string> lines)
    {
        var list = new Dictionary<string, FileTypeInfo>(StringComparer.OrdinalIgnoreCase);
        var weights = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (string raw in lines)
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith(FileDelimiter))
                continue;

            string[] p = line.Split(Delimiter);   // weight:mime:glob[:flags]
            if (p.Length < 3 || !p[2].StartsWith("*.") || p[2].Length < 3
                || p[2].IndexOfAny(['*', '?', '[', ']'], 1) >= 0)
                continue;

            _ = int.TryParse(p[0], out int weight);
            string ext = p[2][1..];         // "*.pdf" -> ".pdf"

            if (!list.ContainsKey(ext) || weight > weights[ext])
            {
                list[ext] = new FileTypeInfo { Extension = ext, ContentType = p[1] };
                weights[ext] = weight;
            }
        }

        return [.. list.Values];
    }
    #endregion

    #region Private Methods / Functions
    [SupportedOSPlatform("linux")]
    private static List<string> GetMimeDirectories()
    {
        List<string> directoryList = [];

        // Add the "mime" path.
        directoryList.Add(
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                DirectoryMime));

        // Look up the data directories / user data directories.
        string dataDirectoryPaths = Environment.GetEnvironmentVariable(EnvironmentVarXdg) ?? DirectoryDefaultShare;

        // Parse the result into a list of paths.
        string[] directories = dataDirectoryPaths.Split(Delimiter, StringSplitOptions.RemoveEmptyEntries);

        directoryList.AddRange(directories.Select(d => Path.Combine(d, DirectoryMime)));

        return directoryList;
    }
    #endregion
}
