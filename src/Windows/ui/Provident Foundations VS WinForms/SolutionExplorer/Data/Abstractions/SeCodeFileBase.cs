using System.Windows.Forms.Design;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

/// <summary>
/// Provides the base signature for an item representing a code file in the Solution Explorer.
/// </summary>
public abstract class SeCodeFileBase : SolutionExplorerTreeDataBase
{
    #region Public Events
    #endregion

    #region Private Member Declarations
    /// <summary>
    /// The language for the file.
    /// </summary>
    private NetLanguages _language = NetLanguages.NotSpecified;

    private string? _pathLocation;
    private string? _fileName;
    private string? _displayName;
    private int _imageIndex;
    #endregion

    #region Constructor / Dispose Methods
    protected SeCodeFileBase() : base("", 0)
    {

    }
    protected SeCodeFileBase(NetLanguages language) : base("", 0)
    {
        _language = language;
    }
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties

    /// <summary>
    /// Gets or sets the display name / display text for the item.
    /// </summary>
    /// <value>
    /// A string containing the text to be displayed.
    /// </value>
    public virtual string? DisplayName 
    { 
        get => _displayName; 
        set
        {
            if (value != _displayName)
            {
                _displayName = value;
                OnPropertyChanged(nameof(DisplayName));
            }
        }
    }

    /// <summary>
    /// Gets or sets the .NET language for the file.
    /// </summary>
    /// <value>
    /// A <see cref="NetLanguages"/> enumerated value.
    /// </value>
    public virtual NetLanguages Language 
    { 
        get => _language;
    }

    /// <summary>
    /// Gets or sets the name of the file.
    /// </summary>
    /// <value>
    /// A string containing the file name.
    /// </value>
    public virtual string? FileName
    {
        get => _fileName;
        set
        {
            if (value != _fileName)
            {
                _fileName = value;
                OnPropertyChanged(nameof(FileName));
            }
        }
    }

    /// <summary>
    /// Gets or sets the ordinal index of the icon to be displayed in the tree view.
    /// </summary>
    /// <value>
    /// An integer indicating the ordinal index value.
    /// </value>
    public new virtual int ImageIndex
    {
        get => _imageIndex;
        set
        {
            if (value != _imageIndex)
            {
                _imageIndex = value;
                OnPropertyChanged(nameof(ImageIndex));
            }
        }
    }

    /// <summary>
    /// Gets or sets the path / location in which the file is located.
    /// </summary>
    /// <value>
    /// A string containing the path name.
    /// </value>
    public virtual string? PathLocation
    {
        get => _pathLocation;
        set
        {
            if (value != _pathLocation)
            {
                _pathLocation = value;
                OnPropertyChanged(nameof(PathLocation));
            }
        }
    }

    #endregion

    #region Protected Methods

    #endregion

    #region
    #endregion

}
