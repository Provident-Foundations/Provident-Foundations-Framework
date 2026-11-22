using Provident.Foundations.Abstractions;

namespace Provident.Foundations.VisualStudio.Win32.UI.ErrorList;

/// <summary>
/// Represents and contains the information for an entry in the error list.
/// </summary>
public sealed class ErrorEntry : DisposableObjectBase
{
    #region Private Member Declarations
    /// <summary>
    /// The severity / type of the error / entry.
    /// </summary>
    private ErrorSeverity _severity = ErrorSeverity.Information;
    private string? _description;
    private string? _fileName;
    private int? _lineNumber;
    private string? _projectName;
    private DateTime _date;

    private object? _tag;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="ErrorEntry"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public ErrorEntry()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ErrorEntry"/> class with the specified parameters.
    /// </summary>
    /// <param name="severity">
    /// A <see cref="ErrorSeverity"/> enumerated value.
    /// </param>
    /// <param name="description">
    /// The text description of the error, issue, or entry.
    /// </param>
    /// <param name="file">
    /// A string containing the name of the related file.
    /// </param>
    /// <param name="lineNumber">
    /// An integer specifying the line number in the file where the error or issue was found.
    /// </param>
    /// <param name="projectName">
    /// A string containing the name of the related project.
    /// </param>
    /// <param name="date">
    /// A <see cref="DateTime"/> value specifying the date and time when the error or issue was found.
    /// </param>
    public ErrorEntry(ErrorSeverity severity, string description, string file, int? lineNumber,
        string projectName, DateTime date)
    {
        _severity = severity;
        _description = description;
        _fileName = file;
        _lineNumber = lineNumber ?? 0;
        _projectName = projectName;
        _date = date;
    }

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        _tag = null;
        _description = null;
        _fileName = null;
        _projectName = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets the severity / type of the error / entry.
    /// </summary>
    /// <value>
    /// An <see cref="ErrorSeverity"/> enumerated value.
    /// </value>
    public ErrorSeverity Severity
    {
        get => _severity;
        set => _severity = value;
    }

    /// <summary>
    /// Gets or sets the text description of the error, issue, or entry. 
    /// </summary>
    /// <value>
    /// A string containing the text.
    /// </value>
    public string? Description
    {
        get => _description;
        set => _description = value;
    }

    /// <summary>
    /// Gets or sets the name of the related file.
    /// </summary>
    /// <value>
    /// A string containing the name of the file related to the error or issue.
    /// </value>
    public string? FileName
    {
        get => _fileName;
        set => _fileName = value;
    }

    /// <summary>
    /// Gets or sets the line number in the file where the error or issue was found.
    /// </summary>
    /// <value>
    /// An integer specifying the line number.
    /// </value>
    public int? LineNumber
    {
        get => _lineNumber;
        set => _lineNumber = value;
    }

    /// <summary>
    /// Gets or sets the name of the related / containing project.
    /// </summary>
    /// <value>
    /// A string containing the name of the related / containing project.
    /// </value>
    public string? ProjectName
    {
        get => _projectName;
        set => _projectName = value;
    }

    /// <summary>
    /// Gets or sets the date and time when the error or issue was found.
    /// </summary>
    /// <value>
    /// A <see cref="DateTime"> structure.
    /// </value>
    public DateTime Date
    {
        get => _date;
        set => _date = value;
    }

    /// <summary>
    /// Gets or sets a reference to a related object instance.
    /// </summary>
    /// <value>
    /// An object instance or <b>null</b>.
    /// </value>
    public object? Tag
    {
        get => _tag;
        set => _tag = value;
    }
    #endregion
}