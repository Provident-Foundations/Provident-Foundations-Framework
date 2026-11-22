using Provident.Foundations.VisualStudio.Model;
using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;
using System.Collections.Immutable;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Represents and manages a Visual Studio project in a solution.
/// </summary>
public sealed class SeProject : SolutionExplorerTreeDataBase
{
    #region Private Member Declarations
    private SeFrameworksFolder? _frameworksFolder;
    private SePackagesFolder? _packagesFolder;
    private SeProjectReferencesFolder? _projectRefFolder;

    private SeCodeItemCollection? _projectTopList;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="SeProject"/> class.
    /// </summary>
    /// <param name="project">
    /// The <see cref="SolutionProjectModel"/> instance representing the loaded project.
    /// </param>
    public SeProject(SolutionProjectModel project) : base(project.Name!,
        SolutionImageConstants.ImageIndexCsProject, project.Name!)
    {
        ProjectModel? model = project.Project;
        string? dirPath = Path.GetDirectoryName(model?.FilePath);

        if (model is not null && !string.IsNullOrWhiteSpace(dirPath))
        {
            CreateDependencyFolders(model.Sdk, model.PackageReferences, model.ProjectReferences);
            CreatePropertyFolders(model.PropertyGroups, model.Properties);
            AddCodeElements(dirPath, model.CodeFiles, model.XamlFiles);
        }
    }
    #endregion

    #region Public Properties
    public SeFrameworksFolder? FrameworksFolder => _frameworksFolder;
    public SePackagesFolder? PackagesFolder => _packagesFolder;
    public SeProjectReferencesFolder? ProjectRefFolder => _projectRefFolder;

    /// <summary>
    /// Gets the top-level code folders and files in the project.
    /// </summary>
    public SeCodeItemCollection? ProjectTopList => _projectTopList;

    #endregion

    #region Private Methods / Functions
    private void CreateDependencyFolders(ProjectSdkModel sdk, List<PackageReferenceModel> packages, List<ProjectReferenceModel> projectReferences)
    {
        _frameworksFolder = new SeFrameworksFolder(sdk);
        _packagesFolder = new SePackagesFolder(packages);
        _projectRefFolder = new SeProjectReferencesFolder(projectReferences);
    }

    private void CreatePropertyFolders(List<PropertyGroupModel> propGroupList, Dictionary<string, string> propertyList)
    {

    }

    private void AddCodeElements(string projectPath, List<CodeFileModel> codeFiles, List<XamlFileModel> xamlFiles)
    {
        Dictionary<string, ProjectItemModel> completeList = new Dictionary<string, ProjectItemModel>();
        foreach(CodeFileModel codeItem in codeFiles)
        {
            if (!string.IsNullOrWhiteSpace(codeItem.Include))
            {
                if (!completeList.ContainsKey(codeItem.Include))
                {
                    completeList.Add(codeItem.Include, codeItem);
                }
            }
        }
        foreach (XamlFileModel xamlItem in xamlFiles)
        {
            if (!string.IsNullOrWhiteSpace(xamlItem.Include))
            {
                completeList.Add(xamlItem.Include, xamlItem);
            }
        }
        var sortedList = completeList.ToImmutableSortedDictionary<string, ProjectItemModel>(StringComparer.OrdinalIgnoreCase);


        _projectTopList = new SeCodeItemCollection();
        Dictionary<string, SeCodeFolder> folders = new(StringComparer.OrdinalIgnoreCase);

        foreach (string key in sortedList.Keys)
        {
            ProjectItemModel ptr = sortedList[key];
            if (!string.IsNullOrWhiteSpace(ptr.Include))
            {
                string normalizedPath = ptr.Include.Replace('\\', '/').Trim('/');
                string[] pathParts = normalizedPath.Split(
                    '/',
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
                );
                if (pathParts.Length == 0)
                {
                    continue;
                }

                CodeFileModel? codeFilePtr = (ptr as CodeFileModel);
                XamlFileModel? xamlFileptr = (ptr as XamlFileModel);

                SeCodeItemCollection currentItems = _projectTopList;
                string currentPath = string.Empty;
                for (int index = 0; index < pathParts.Length - 1; index++)
                {
                    string folderName = pathParts[index];
                    currentPath = string.IsNullOrEmpty(currentPath)
                        ? folderName
                        : $"{currentPath}/{folderName}";

                    if (!folders.TryGetValue(currentPath, out SeCodeFolder? folder))
                    {
                        folder = new SeCodeFolder(
                            folderName,
                            projectPath + "\\" + ptr.Include,
                            SolutionImageConstants.ImageIndexProjectFolder
                        );
                        folders.Add(currentPath, folder);
                        currentItems.Add(folder);
                    }

                    currentItems = folder.Children;
                }


                string fileName = pathParts[^1];
                if (codeFilePtr is not null)
                {
                    currentItems.Add(new SeCodeFile(fileName, projectPath + "\\" + ptr.Include, GetImageForCodeFile(codeFilePtr.Language ?? string.Empty)));
                }
                else
                {
                    currentItems.Add(new SeCodeFile(fileName, projectPath + "\\" + ptr.Include, GetImageForCodeFile("XAML" ?? string.Empty)));
                }
            }
        }
    }

    private static int GetImageForCodeFile(string languageType)
    {
        int index = 23;

        switch (languageType.ToLower().Trim())
        {
            case "cs":
                index = 14;
                break;

            case "fs":
                index = 15;
                break;

            case "vb":
                index = 16;
                break;

            case "xaml":
                index = 19;
                break;

            default:
                break;
        }

        return index;
    }
    #endregion
}