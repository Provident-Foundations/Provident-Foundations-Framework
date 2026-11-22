using Provident.Foundations.VisualStudio.Model;
using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;
using Provident.Xaml.Verify.Controls.SolutionTreeViewData;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Represents a Visual Studio solution and solution file in the Solution Explorer tree view.
/// </summary>
public sealed class SeSolution : SolutionExplorerTreeDataBase
{
    #region Public Events
    #endregion

    #region Private Member Declarations
    /// <summary>
    /// The reference to the solution model instance.
    /// </summary>
    private VsSolutionModel? _solution;

    /// <summary>
    /// The list of projects in the solution.
    /// </summary>
    private SeProjectCollection? _projects;

    /// <summary>
    /// The list of solution-level folders.
    /// </summary>
    private SeSolutionFolderCollection? _solutionFolders;
    #endregion

    #region Constructor /  Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="SeSolution"/> class.
    /// </summary>
    public SeSolution(VsSolutionModel solutionModel) : base(solutionModel.Name, SolutionImageConstants.ImageIndexSolution, solutionModel.Name)
    {
        _solution = solutionModel;
        CreateSolutionFolders();
        CreateProjects();
    }

    /// <summary>
    /// Releases the unmanaged resources used by the <see cref="SeSolution"/> and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing"></param>
    protected override void Dispose(bool disposing)
    {
        _solution = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets the reference to the list of projects in the solution.
    /// </summary>
    /// <value>
    /// A <see cref="SeProjectCollection"/> instance containing the list.
    /// </value>
    public SeProjectCollection Projects
    {
        get
        {
            ObjectDisposedException.ThrowIf(_projects is null, this);
            return _projects;
        }
    }

    /// <summary>
    /// Gets the reference to the solution being represented.
    /// </summary>
    /// <value>
    /// A <see cref="VsSolutionModel"/> instance.
    /// </value>
    public VsSolutionModel Solution
    {
        get
        {
            ObjectDisposedException.ThrowIf(_solution is null, this);
            return _solution;
        }
    }

    /// <summary>
    /// Gets the reference to the list of solution folders.
    /// </summary>
    /// <value>
    /// A <see cref="SeSolutionFolderCollection"/> instance containing the list.
    /// </value>
    public SeSolutionFolderCollection SolutionFolders
    {
        get
        {
            ObjectDisposedException.ThrowIf(_solutionFolders is null, this);
            return _solutionFolders;
        }
    }

    #endregion

    #region Private Methods / Functions
    /// <summary>
    /// Creates the project objects from the main solution model.
    /// </summary>
    private void CreateProjects()
    {
        ObjectDisposedException.ThrowIf(_solution is null, this);
        _projects = new SeProjectCollection();

        // Add the projects and populate the sub-objects.
        foreach (var projectModel in _solution.Projects)
        {
            SeProject project = new SeProject(projectModel);
            _projects.Add(project);
        }
    }
    private void CreateSolutionFolders()
    {
        ObjectDisposedException.ThrowIf(_solution is null, this);
        _solutionFolders = new SeSolutionFolderCollection();

        foreach(var folder in _solution.Folders)
        {
            SeSolutionFolder newFolder = new SeSolutionFolder(folder);
            _solutionFolders.Add(newFolder);
        }

    }
    #endregion
}
    
