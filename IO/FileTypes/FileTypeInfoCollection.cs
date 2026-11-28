namespace Provident.Foundations.IO.FileTypes;

/// <summary>
/// Contains a list of the known file types on the operating system.
/// </summary>
public sealed class FileTypeInfoCollection : List<FileTypeInfo>, IDisposable
{
    #region Private Member Declarations
    /// <summary>
    /// The list of entries keyed by file extension.
    /// </summary>
    private Dictionary<string, FileTypeInfo>? _byExtension;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="FileTypeInfoCollection"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public FileTypeInfoCollection()
    {
        _byExtension = [with(StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FileTypeInfoCollection"/> class with the specified list of file type information.
    /// </summary>
    /// <param name="rawList">
    /// A <see cref="List{T}"/> of <see cref="FileTypeInfo"/> instances used to populate the collection.
    /// </param>
    public FileTypeInfoCollection(List<FileTypeInfo> rawList)
    {
        AddRange(rawList);
        _byExtension = [with(StringComparer.OrdinalIgnoreCase)];
        foreach (FileTypeInfo info in this)
        {
            _byExtension.TryAdd(info.Extension, info);
        }
    }

    /// <summary>
    /// Cleans up any resources being used.
    /// </summary>
    public void Dispose()
    {
        Clear();
        _byExtension?.Clear();

        _byExtension = null;
        GC.SuppressFinalize(this);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets the file type information for the specified extension.
    /// </summary>
    /// <param name="extension">
    /// A string containing the file extension to look up.
    /// </param>
    /// <returns>
    /// The matching <see cref="FileTypeInfo"/>, if present; otherwise, <b>null</b>.
    /// </returns>
    /// <exception cref="ObjectDisposedException"></exception>
    public FileTypeInfo? this[string extension]
    {
        get
        {
            ObjectDisposedException.ThrowIf(_byExtension is null, this);
            if (_byExtension.TryGetValue(extension, out FileTypeInfo? info))
                return info;

            // Items added after construction are not in the dictionary.
            return Find(f => string.Equals(f.Extension, extension, StringComparison.OrdinalIgnoreCase));
        }
    }
    #endregion

    #region Public Static Factory Methods / Functions
    /// <summary>
    /// Loads the list of known file types and returns the list.
    /// </summary>
    /// <returns>
    /// A <see cref="FileTypeInfoCollection"/> instance containing the list.
    /// </returns>
    public static FileTypeInfoCollection LoadFileTypes()
    {
        List<FileTypeInfo> fileTypeList;

        // Load the list based on the current OS.
        if (OperatingSystem.IsWindows())
        {
            // Windows
            fileTypeList = new WindowsFileTypeProvider().GetFileTypes();
        }
        else if (OperatingSystem.IsMacOS())
        {
            // Mac OS
            fileTypeList = new MacOSFileTypeProvider().GetFileTypes();
        }
        else if (OperatingSystem.IsLinux())
        {
            // Linux
            fileTypeList = new LinuxFileTypeProvider().GetFileTypes();
        }
        else
        {
            throw new PlatformNotSupportedException();
        }

        return [with(fileTypeList)];
    }
    #endregion
}

