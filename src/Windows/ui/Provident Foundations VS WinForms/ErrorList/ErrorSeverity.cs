namespace Provident.Foundations.VisualStudio.Win32.UI.ErrorList;

/// <summary>
/// Lists the types of entries that can be shown in the Error List control.  Also determines
/// the icon that is displayed.
/// </summary>
public enum ErrorSeverity
{
    /// <summary>
    /// Indicates no severity or classification was applied.
    /// </summary>
    None = 0,

    /// <summary>
    /// Indicates an error.
    /// </summary>
    Error = 1,

    /// <summary>
    /// Indicates a warning.
    /// </summary>
    Warning = 2,

    /// <summary>
    /// Indicates an informational entry.
    /// </summary>
    Information = 3,

    /// <summary>
    /// Indicates a non-error log entry.
    /// </summary>
    Log = 4,

    /// <summary>
    /// Indicates some other kind of entry.
    /// </summary>
    Other = 5
}