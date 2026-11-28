namespace Provident.Foundations.IO.FileTypes;

/// <summary>
/// Contains the information for a known file type.
/// </summary>
public sealed class FileTypeInfo
{
    /// <summary>
    /// Gets or sets the text describing the default icon to use.
    /// </summary>
    public string? DefaultIcon { get; set; }

    /// <summary>
    /// Gets or sets the text description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the content type.
    /// </summary>
    public string? ContentType { get; set; }

    /// <summary>
    /// Gets or sets the file extension for the file type.
    /// </summary>
    public string Extension { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the command used to open the related app for the file type.
    /// </summary>
    public string? OpenCommand { get; set; }

    /// <summary>
    /// Gets or sets the list of text items indicating the program ID values.
    /// </summary>
    public List<string> OpenWithProgIds { get; set; } = [];

    /// <summary>
    /// Gets or sets the text specifying the related program ID.
    /// </summary>
    public string? ProgId { get; set; }

    /// <summary>
    /// Gets or sets the perceived type.
    /// </summary>
    public string? PerceivedType { get; set; }

    /// <summary>
    /// Gets or sets the list specifying the shell handlers for the file type.
    /// </summary>
    public Dictionary<string, string> ShellHandlers { get; set; } = [];

}
