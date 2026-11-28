using Microsoft.Win32;
using System.Runtime.Versioning;

namespace Provident.Foundations.IO.FileTypes;

/// <summary>
/// Provides the list of known file types for a Windows operating system.
/// </summary>
public class WindowsFileTypeProvider : IFileTypeProvider
{
    #region Private Member Declarations
    /// <summary>
    /// The file extension character.
    /// </summary>
    private const char ExtensionDot = '.';
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Gets the list of known file types with associated information.
    /// </summary>
    /// <returns>
    /// A list of <see cref="FileTypeInfo"/> objects containing information about known file types.
    /// </returns>
    [SupportedOSPlatform("windows")]
    public List<FileTypeInfo> GetFileTypes()
    {
        List<FileTypeInfo> infoList = [];
        using RegistryKey root = Registry.ClassesRoot;

        foreach (string name in root.GetSubKeyNames())
        {
            if (name.Length >= 2 && name[0] == ExtensionDot)
            {
                using RegistryKey? extKey = TryOpenSubKey(root, name);
                if (extKey is not null)
                {
                    FileTypeInfo? newInfo = ReadFileTypeInformation(root, extKey, name);
                    if (newInfo is not null)
                    {
                        infoList.Add(newInfo);
                    }
                }
            }
        }

        return infoList;
    }
    #endregion

    #region Private Methods / Functions
    [SupportedOSPlatform("windows")]
    private static FileTypeInfo? ReadFileTypeInformation(RegistryKey? root, RegistryKey? extensionKey, string name)
    {
        FileTypeInfo? fileTypeInfo = null;

        if (root is not null && extensionKey is not null)
        {
            fileTypeInfo = new FileTypeInfo
            {
                Extension = name,
                ProgId = TryReadValue(extensionKey, string.Empty) as string,
                ContentType = TryReadValue(extensionKey, "Content Type") as string,
                PerceivedType = TryReadValue(extensionKey, "PerceivedType") as string,
            };

            try
            {
                // Sets the open with data from the prog ID values.
                SetOpenWithProgIds(fileTypeInfo, extensionKey);

                // Read the shell information fro the "ShellEx" sub-key.
                SetShellInfo(fileTypeInfo, extensionKey);

                // Fall back to the first OpenWith ProgID when there is no default one
                SetProgIdValues(fileTypeInfo, root);
            }
            catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
            {
                // Keep whatever was read before the failure.
            }
        }

        return fileTypeInfo;
    }

    /// <summary>
    /// Attempts to open the specified sub-key.
    /// </summary>
    /// <returns></returns>
    [SupportedOSPlatform("windows")]
    private static object? TryReadValue(RegistryKey? key, string valueName)
    {
        object? value = null;
        if (key is not null)
        {
            try
            {
                value = key.GetValue(valueName);
            }
            catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
            {
            }
        }
        return value;
    }

    /// <summary>
    /// Attempts to open the specified sub-key.
    /// </summary>
    /// <returns></returns>
    [SupportedOSPlatform("windows")]
    private static RegistryKey? TryOpenSubKey(RegistryKey? parentKey, string name)
    {
        RegistryKey? key = null;

        if (parentKey is not null)
        {
            try
            {
                key = parentKey.OpenSubKey(name);
            }
            catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
            {
            }
        }
        return key;
    }

    [SupportedOSPlatform("windows")]
    private static void SetProgIdValues(FileTypeInfo info, RegistryKey root)
    {
        // Fall back to the first OpenWith ProgID when there is no default one
        string? progId = info.ProgId is { Length: > 0 } ? info.ProgId : info.OpenWithProgIds.FirstOrDefault();
        if (progId is not null)
        {
            using RegistryKey? progKey = root.OpenSubKey(progId);
            if (progKey is not null)
            {
                info.Description = progKey.GetValue(string.Empty) as string;

                using RegistryKey? icon = progKey.OpenSubKey("DefaultIcon");
                info.DefaultIcon = icon?.GetValue(string.Empty) as string;

                using RegistryKey? cmd = progKey.OpenSubKey(@"shell\open\command");
                info.OpenCommand = cmd?.GetValue(string.Empty) as string;
            }
        }
    }

    [SupportedOSPlatform("windows")]
    private static void SetShellInfo(FileTypeInfo info, RegistryKey extKey)
    {
        using RegistryKey? shellEx = extKey.OpenSubKey("ShellEx");
        if (shellEx is not null)
        {
            foreach (string handler in shellEx.GetSubKeyNames())
            {
                using RegistryKey? h = shellEx.OpenSubKey(handler);
                if (h?.GetValue(string.Empty) is string clsid)
                    info.ShellHandlers[handler] = clsid;
            }
        }
    }

    [SupportedOSPlatform("windows")]
    private static void SetOpenWithProgIds(FileTypeInfo info, RegistryKey extKey)
    {
        using RegistryKey? owp = extKey.OpenSubKey("OpenWithProgids");
        if (owp is not null)
            info.OpenWithProgIds.AddRange(owp.GetValueNames().Where(n => n.Length > 0));
    }
    #endregion
}
