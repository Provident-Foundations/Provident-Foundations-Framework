using Provident.Foundations.Abstractions;
using System.ComponentModel;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

/// <summary>
/// Provides a basic definition for all the data items that are represented by nodes in
/// the Solution Explorer tree view.
/// </summary>
public abstract class SolutionExplorerTreeDataBase : DisposableObjectBase, ISolutionExplorerTreeData
{
    #region Public Events
    /// <summary>
    /// Occurs when the deletion of the item is cancelled.
    /// </summary>
    public event EventHandler? DeleteCanceled;

    /// <summary>
    /// Occurs when the deletion of the item is complete.
    /// </summary>
    public event EventHandler? DeleteCompleted;

    /// <summary>
    /// Occurs when the deletion of the item is requested.
    /// </summary>
    public event CancelEventHandler? DeleteRequested;

    /// <summary>
    /// Occurs when the file is modified.
    /// </summary>
    public event EventHandler? FileModified;

    /// <summary>
    /// Occurs when the related tree item is left-clicked.
    /// </summary>
    public event EventHandler? LeftClicked;

    /// <summary>
    /// Occurs when the related tree item is right-clicked.
    /// </summary>
    public event EventHandler? RightClicked;

    /// <summary>
    /// Occurs when a property value is modified.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;
    #endregion

    #region Private Member Declarations
    /// <summary>
    /// The unique name value assigned to the instance.
    /// </summary>
    private string? _name = string.Empty;

    /// <summary>
    /// The text to be displayed in the Solution explorer.
    /// </summary>
    private string? _displayText = string.Empty;

    /// <summary>
    /// The ordinal index of the icon to display in the Solution Explorer tree view.
    /// </summary>
    private int _displayImageIndex = -1;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="SolutionExplorerTreeDataBase"/> class.
    /// </summary>
    /// <param name="name">
    /// A string containing the name for the item.
    /// </param>
    /// <param name="imageIndex">
    /// An integer specifying the ordinal index of the image in the image list.
    /// </param>
    protected SolutionExplorerTreeDataBase(string name, int imageIndex) : base()
    {
        _name = name;
        _displayImageIndex = imageIndex;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SolutionExplorerTreeDataBase"/> class.
    /// </summary>
    /// <param name="name">
    /// A string containing the name for the item.
    /// </param>
    /// <param name="imageIndex">
    /// An integer specifying the ordinal index of the image in the image list.
    /// </param>
    /// <param name="displayText">
    /// A string containing the text to be displayed for the item in the tree view.
    /// </param>
    protected SolutionExplorerTreeDataBase(string name, int imageIndex, string displayText) : this(name, imageIndex)
    {
        _displayText = displayText;
    }

    /// <summary>
    /// Releases the unmanaged resources used by the <see cref="SolutionExplorerTreeDataBase"/> and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing"></param>
    protected override void Dispose(bool disposing)
    {
        _name = null;
        _displayText = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets the text to be displayed in the tree view.
    /// </summary>
    /// <value>
    /// A string containing the text to be displayed.
    /// </value>
    public string DisplayText
    {
        get
        {
            _displayText ??= string.Empty;
            return _displayText;
        }
        set
        {
            if (value != _displayText && !string.IsNullOrEmpty(value))
            {
                _displayText = value;
                OnPropertyChanged(nameof(DisplayText));
            }
        }
    }

    /// <summary>
    /// Gets or sets the index of the icon to be displayed in the tree view.
    /// </summary>
    /// <value>
    /// An integer specifying the ordinal index of the image in the image list.
    /// </value>
    public int ImageIndex
    {
        get
        {
            return _displayImageIndex;
        }
        set
        {
            if (value != _displayImageIndex)
            {
                _displayImageIndex = value;
                OnPropertyChanged(nameof(ImageIndex));
            }
        }
    }

    /// <summary>
    /// Gets or sets the name of the item to be displayed.
    /// </summary>
    /// <value>
    /// A string containing the name / unqiue key value to use.
    /// </value>
    public string Name
    {
        get
        {
            _name ??= string.Empty;
            return _name;
        }
        set
        {
            if (value != _name && !string.IsNullOrEmpty(value))
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
    }
    #endregion

    #region Protected Methods
    /// <summary>
    /// Sets the image index value to use.
    /// </summary>
    /// <param name="index"></param>
    protected void SetImageIndex(int index)
    {
        _displayImageIndex = index;
    }
    #endregion

    #region Protected Event Methods
    /// <summary>
    /// Raises the <see cref="DeleteCanceled"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected virtual void OnDeleteCanceled(EventArgs e)
    {
        DeleteCanceled?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="DeleteCompleted"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected virtual void OnDeleteCompleted(EventArgs e)
    {
        DeleteCompleted?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="DeleteRequested"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="CancelEventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected virtual void OnDeleteRequested(CancelEventArgs e)
    {
        DeleteRequested?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="FileModified"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected virtual void OnFileModified(EventArgs e)
    {
        FileModified?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="LeftClicked"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected virtual void OnLeftClicked(EventArgs e)
    {
        LeftClicked?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="RightClicked"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected virtual void OnRightClicked(EventArgs e)
    {
        RightClicked?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="PropertyChanged"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="PropertyChangedEventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        PropertyChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="PropertyChanged"/> event.
    /// </summary>
    /// <param name="e">
    /// A string containing the name of the property that was modified.
    /// </param>
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    #endregion

    #region Public Methods / Functions
    #endregion

    #region Private Methods / Functions
    #endregion
}
