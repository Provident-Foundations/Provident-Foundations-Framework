using System.Diagnostics;
using System.Runtime.Versioning;

namespace Provident.Foundations.IO.FileTypes;

/// <summary>
/// Provides the list of known file types for a Mac OS operating system.
/// </summary>
public class MacOSFileTypeProvider : IFileTypeProvider
{
    #region Private Member Declarations
    private const string DelimiterUti = "uti:";
    private const string DelimiterTags = "tags:";
    private const string RecordSeparator = "----";
    private const string FlagDump = "-dump";
    private const char ExtensionDot = '.';
    private const string RegistrationPath = "/System/Library/Frameworks/CoreServices.framework/Frameworks/LaunchServices.framework/Support/lsregister";
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Gets the list of file types from the operating system.
    /// </summary>
    /// <returns>
    /// A <see cref="List{T}"/> of <see cref="FileTypeInfo"/> instance containing the list of known file types.
    /// </returns>
    [SupportedOSPlatform("macos")]
    public List<FileTypeInfo> GetFileTypes()
    {
        string? shellText = RunLSRegisterDump();
        return shellText is null ? [] : ParseDump(shellText);
    }

    /// <summary>
    /// Parses the text output of "lsregister -dump".
    /// </summary>
    /// <param name="dumpText">The dump text.</param>
    /// <returns>The file types found; the first UTI declaring an extension wins.</returns>
    internal static List<FileTypeInfo> ParseDump(string dumpText)
    {
        var list = new Dictionary<string, FileTypeInfo>(StringComparer.OrdinalIgnoreCase);
        string? uti = null;

        foreach (string raw in dumpText.Split('\n'))
        {
            string line = raw.Trim();
            if (line.StartsWith(RecordSeparator))
            {
                // New record: tags must not be credited to the previous UTI.
                uti = null;
            }
            else if (line.StartsWith(DelimiterUti))
            {
                uti = line[DelimiterUti.Length..].Trim();
            }
            else if (uti is not null && line.StartsWith(DelimiterTags))
            {
                // e.g. "tags:  .pdf, public.mime-type:application/pdf"
                foreach (string tag in line[DelimiterTags.Length..].Split(',', StringSplitOptions.TrimEntries))
                {
                    if (tag.Length > 1 && tag.StartsWith(ExtensionDot) && !list.ContainsKey(tag))
                    {
                        list[tag] = new FileTypeInfo { Extension = tag, ProgId = uti };
                    }
                }
            }
        }
        return [.. list.Values];
    }
    #endregion

    #region Private Methods / Functions
    /// <summary>
    /// Runs "lsregister -dump" and captures its output.
    /// </summary>
    /// <returns>
    /// The dump text, or null if the tool could not be run.
    /// </returns>
    [SupportedOSPlatform("macos")]
    private static string? RunLSRegisterDump()
    {
        try
        {
            var processStartInfo = new ProcessStartInfo(RegistrationPath, FlagDump)
            {
                RedirectStandardOutput = true,
                UseShellExecute = false
            };
            using Process? lsProcess = Process.Start(processStartInfo);
            if (lsProcess is null)
                return null;

            string outputText = lsProcess.StandardOutput.ReadToEnd();
            lsProcess.WaitForExit();
            return outputText;
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            Debug.WriteLine($"lsregister failed: {ex.Message}");
            return null;
        }
    }
    #endregion
}
