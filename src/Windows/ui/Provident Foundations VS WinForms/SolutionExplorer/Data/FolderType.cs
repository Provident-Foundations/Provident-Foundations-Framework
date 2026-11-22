namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Lists the types of folders that are supported in the Solution Explorer.
/// </summary>
public enum FolderType
{
    /// <summary>
    /// Indicates the folder type was not specified.
    /// </summary>
    NotSpecified = 0,

    /// <summary>
    /// Indicates a top-level (Solution) folder.
    /// </summary>
    SolutionFolder = 1,

    /// <summary>
    /// Indicates a folder within a project.
    /// </summary>
    ProjectFolder = 2,

    /// <summary>
    /// Indicates the dependencies list folder.
    /// </summary>
    DependenciesFolder = 3,

    /// <summary>
    /// Indicates the Frameworks folder in Dependencies.
    /// </summary>
    DependencyFrameworksFolder = 4,

    /// <summary>
    /// Indicates the Packages folder in Dependencies.
    /// </summary>
    DependencyPackagesFolder = 5,

    /// <summary>
    /// Indicates the Projects folder in Dependencies.
    /// </summary>
    DependencyProjectsFolder = 6,

    /// <summary>
    /// Indicates the project Properties folder.
    /// </summary>
    PropertiesFolder = 7,

    /// <summary>
    /// Indicates another folder type.
    /// </summary>
    Other = 100
}
