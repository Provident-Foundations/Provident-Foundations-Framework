using Provident.Foundations.VisualStudio.Model;
using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Represents and manages a top-level solution folder.
/// </summary>
public sealed class SeSolutionFolder : SolutionExplorerFolderBase
{
    #region Private Member Declarations
    /// <summary>
    /// The solution folder being represented.
    /// </summary>
    private SolutionFolderModel? _folder;

    /// <summary>
    /// The list of items contained in the folder.
    /// </summary>
    private List<string>? _childItems;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="SeSolutionFolder"/> class.
    /// </summary>
    /// <param name="folderModel">
    /// The <see cref="SolutionFolderModel"/> instance containing the definition of the solution folder.
    /// </param>
    public SeSolutionFolder(SolutionFolderModel folderModel) : base(folderModel.Name!, FolderType.SolutionFolder)
    {
        _folder = folderModel;
        AddChildren();
    }

    /// <summary>
    /// Releases the unmanaged resources used by the <see cref="SeSolutionFolder"/> and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing"></param>
    protected override void Dispose(bool disposing)
    {
        if (!IsDisposed && disposing)
        {
            _childItems?.Clear();
        }

        _childItems = null;
        _folder = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets the reference to the list of child contents to display.
    /// </summary>
    public List<string> Children => _childItems ?? [];
    #endregion

    #region Private Methods / Functions
    /// <summary>
    /// Copies the list of child items from the folder model.
    /// </summary>
    private void AddChildren()
    {
        _childItems = [];
        if (_folder is not null)
        {
            _childItems.AddRange(_folder.Children);
        }
    }
    #endregion
}
