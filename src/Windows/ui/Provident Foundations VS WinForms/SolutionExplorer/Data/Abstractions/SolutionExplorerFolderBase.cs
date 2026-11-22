using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

/// <summary>
/// Provides the base implementation for items that represent folders in the Solution Explorer.
/// </summary>
public abstract class SolutionExplorerFolderBase : SolutionExplorerTreeDataBase
{
    #region Public Events
    #endregion

    #region Private Member Declarations
    /// <summary>
    /// The type of folder being represented.
    /// </summary>
    private FolderType _folderType = FolderType.NotSpecified;

    /// <summary>
    /// The path for the folder.
    /// </summary>
    private string? _path;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="SolutionExplorerFolderBase"/> class.
    /// </summary>
    /// <param name="displayName">
    /// A string containing the name to be displayed.
    /// </param>
    protected SolutionExplorerFolderBase(string displayName, FolderType folderType) : base(displayName, SolutionImageConstants.ImageIndexSolutionFolder, displayName)
    {
        _folderType = folderType;
        SetFolderImage();
    }

    /// <summary>
    /// Releases the unmanaged resources used by the <see cref="SolutionExplorerFolderBase"/> and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing"></param>
    protected override void Dispose(bool disposing)
    {
        _path = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets the type of folder being represented.
    /// </summary>
    /// <value>
    /// A <see cref="FolderType"/> enumerated value.
    /// </value>
    public virtual FolderType FolderType
    {
        get => _folderType;
        set
        {
            if (value != _folderType)
            {
                _folderType = value;
                OnPropertyChanged(nameof(FolderType));
            }
        }
    }

    /// <summary>
    /// Gets or sets the path / location in which the file is located.
    /// </summary>
    /// <value>
    /// A string containing the path name.
    /// </value>
    public virtual string? Path
    {
        get => _path;
        set
        {
            if (value != _path)
            {
                _path = value;
                OnPropertyChanged(nameof(Path));
            }
        }
    }
    #endregion

    #region Protected Methods
    #endregion

    #region Private Methods / Functions
    private void SetFolderImage()
    {
        switch (_folderType)
        {
            case FolderType.SolutionFolder:
                SetImageIndex(SolutionImageConstants.ImageIndexSolutionFolder);
                break;

            case FolderType.ProjectFolder:
                SetImageIndex(SolutionImageConstants.ImageIndexProjectFolder);
                break;

            case FolderType.DependenciesFolder:
                SetImageIndex(SolutionImageConstants.ImageIndexDependencies);
                break;

            case FolderType.DependencyFrameworksFolder:
                SetImageIndex(SolutionImageConstants.ImageIndexDependencyFrameworks);
                break;

            case FolderType.DependencyPackagesFolder:
                SetImageIndex(SolutionImageConstants.ImageIndexDependencyPackages);
                break;

            case FolderType.DependencyProjectsFolder:
                SetImageIndex(SolutionImageConstants.ImageIndexDependencyProjects);
                break;

            case FolderType.PropertiesFolder:
                SetImageIndex(SolutionImageConstants.ImageIndexProperties);
                break;

            default:
                SetImageIndex(SolutionImageConstants.ImageIndexSolutionFolder);
                break;
        }
    }
    #endregion
}