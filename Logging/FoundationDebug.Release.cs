namespace Provident.Foundations.Logging;

#if !DEBUG
/// <summary>
/// Provides a static shortcut class for printing debug and trace messages, with logging ability.  
/// </summary>
/// <remarks>
/// This class is compiled when in release mode, and does nothing.
/// </remarks>
public static class FoundationDebug
{
    #region Public Static Properties
    /// <summary>
    /// Gets or sets the date format for the output.
    /// </summary>
    /// <value>
    /// A string specifying the format for the date value in the output.
    /// </value>
    public static string DateFormat { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file name date format.
    /// </summary>
    /// <value>
    /// A string specifying the format for the date value in the file name.
    /// </value>
    public static string FileNameDateFormat { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file name prefix value.
    /// </summary>
    /// <value>
    /// A string containing the name prefix value.
    /// </value>
    public static string FileNamePrefix { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file name extension value.
    /// </summary>
    /// <value>
    /// A string containing the name extension value.
    /// </value>
    public static string FileNameExtension { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the mode text.
    /// </summary>
    /// <value>
    /// A string describing the operation mode for the debugger, or <see cref="string.Empty"/>.
    /// </value>
    public static string Mode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text to print before a thread ID value.
    /// </summary>
    /// <value>
    /// A string containing the prefix text.
    /// </value>
    public static string ThreadIdPrefix { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether to track and write the number of elapsed milliseconds
    /// between each call.
    /// </summary>
    /// <value>
    /// <b>true</b> to track the elapsed time; otherwise, <b>false</b>.
    /// </value>
    public static bool UseElapsedTime { get; set; }
    #endregion

    #region Public Static Methods / Functions
    /// <summary>
    /// Signals a break point to an attached debugger.
    /// </summary>
    public static void Break()
    {
        return;
    }

    /// <summary>
    /// Closes the text output file, if open.
    /// </summary>
    public static void CloseLogFile()
    {
        return;
    }

    /// <summary>
    /// Creates a logging output file name.
    /// </summary>
    /// <returns>
    /// A string containing the fully-qualified path and name of the file.
    /// </returns>
    public static string CreateOutputFileName()
    {
        return string.Empty;
    }

    /// <summary>
    /// Increases the current trace indention level by one.
    /// </summary>
    public static void Indent()
    {
        return;
    }

    /// <summary>
    /// Writes the current thread ID value to the trace and output window.
    /// </summary>
    public static void ShowThread()
    {
        return;
    }

    /// <summary>
    /// Decreases the current trace indention level by one.
    /// </summary>
    public static void Unindent()
    {
        return;
    }

    /// <summary>
    /// Initializes the use of an output file for writing the debug/trace content to
    /// a text file.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the fully-qualified path and name of the file.
    /// </param>
    public static void UseOutputFile(string fileName)
    {
        return;
    }

    /// <summary>
    /// Writes the specified content to the trace and output window as a
    /// single line.
    /// </summary>
    /// <param name="content">
    /// A string containing the content to be written.
    /// </param>
    public static void WriteLine(string content)
    {
        return;
    }
    #endregion
}
#endif
