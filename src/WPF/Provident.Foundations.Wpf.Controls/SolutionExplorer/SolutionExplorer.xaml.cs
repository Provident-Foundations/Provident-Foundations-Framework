using CommunityToolkit.Mvvm.Input;
using Provident.Foundations.VisualStudio.Model;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Provident.Foundations.Wpf.Controls;

/// <summary>
/// Provides a WPF equivalent of the Visual Studio solution explorer.
/// </summary>
public partial class SolutionExplorerControl : UserControl
{
    /// <summary>
    /// Identifies the <see cref="Solution"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SolutionProperty = DependencyProperty.Register(
        nameof(Solution),
        typeof(VsSolutionModel),
        typeof(SolutionExplorerControl),
        new PropertyMetadata(null, HandleSolutionChanged));

    /// <summary>
    /// Occurs when the displayed solution is closed.
    /// </summary>
    public event EventHandler? SolutionClosed;

    /// <summary>
    /// Initializes a new instance of the <see cref="SolutionExplorerControl"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public SolutionExplorerControl()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Gets or sets the solution displayed by the control.
    /// </summary>
    /// <value>The solution model, or <see langword="null"/>.</value>
    public VsSolutionModel? Solution
    {
        get => (VsSolutionModel?)GetValue(SolutionProperty);
        set => SetValue(SolutionProperty, value);
    }

    /// <summary>
    /// Selects and expands the first tree node representing the specified file.
    /// </summary>
    /// <param name="fileName">The file name or path to locate.</param>
    public void GotoFile(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        TreeViewItem? item = FindTreeItem(SolutionTree, fileName);
        if (item is null)
        {
            return;
        }

        item.IsSelected = true;
        item.BringIntoView();
        item.Focus();
    }

    /// <summary>
    /// Clears the displayed solution and raises <see cref="SolutionClosed"/>.
    /// </summary>
    public void CloseSolution()
    {
        Solution = null;
        SolutionClosed?.Invoke(this, EventArgs.Empty);
    }

    private static void HandleSolutionChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        ((SolutionExplorerControl)sender).RebuildTree();
    }

    private void RebuildTree()
    {
        ObservableCollection<SolutionExplorerNode> roots = [];
        if (Solution is not null)
        {
            SolutionExplorerNode root = new($"Solution: {Solution.Name ?? "No Solution"}", "S");
            foreach (SolutionFolderModel folder in Solution.Folders)
            {
                SolutionExplorerNode folderNode = new(folder.Name ?? "Folder", "F", folder.RelativePath);
                foreach (string child in folder.Children)
                {
                    folderNode.Children.Add(new SolutionExplorerNode(child, "I", child));
                }

                root.Children.Add(folderNode);
            }

            foreach (SolutionProjectModel project in Solution.Projects)
            {
                root.Children.Add(CreateProjectNode(project));
            }

            roots.Add(root);
        }

        SolutionTree.ItemsSource = roots;
        if (SolutionTree.ItemContainerGenerator.ContainerFromIndex(0) is TreeViewItem rootItem)
        {
            rootItem.IsExpanded = true;
        }
    }

    private static SolutionExplorerNode CreateProjectNode(SolutionProjectModel solutionProject)
    {
        ProjectModel? project = solutionProject.Project;
        SolutionExplorerNode projectNode = new(
            solutionProject.Name ?? project?.Name ?? "Project",
            "P",
            project?.FilePath ?? solutionProject.RelativePath);

        if (project is null)
        {
            return projectNode;
        }

        if (project.PackageReferences.Count > 0)
        {
            SolutionExplorerNode packages = new("Packages", "D");
            foreach (PackageReferenceModel reference in project.PackageReferences)
            {
                string name = reference.Version is null
                    ? reference.Include ?? "Package"
                    : $"{reference.Include} ({reference.Version})";
                packages.Children.Add(new SolutionExplorerNode(name, "N", reference.Include));
            }

            projectNode.Children.Add(packages);
        }

        if (project.ProjectReferences.Count > 0)
        {
            SolutionExplorerNode references = new("Project References", "D");
            foreach (ProjectReferenceModel reference in project.ProjectReferences)
            {
                references.Children.Add(
                    new SolutionExplorerNode(reference.Name ?? reference.Include ?? "Project", "R", reference.Include));
            }

            projectNode.Children.Add(references);
        }

        AddFiles(projectNode, project.CodeFiles.Cast<ProjectItemModel>().Concat(project.XamlFiles));
        return projectNode;
    }

    private static void AddFiles(SolutionExplorerNode projectNode, IEnumerable<ProjectItemModel> files)
    {
        Dictionary<string, SolutionExplorerNode> folders = new(StringComparer.OrdinalIgnoreCase);
        foreach (ProjectItemModel file in files)
        {
            if (string.IsNullOrWhiteSpace(file.Include))
            {
                continue;
            }

            string normalizedPath = file.Include.Replace('\\', '/');
            string[] parts = normalizedPath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            SolutionExplorerNode parent = projectNode;
            string currentPath = string.Empty;
            for (int index = 0; index < parts.Length - 1; index++)
            {
                currentPath = string.IsNullOrEmpty(currentPath)
                    ? parts[index]
                    : $"{currentPath}/{parts[index]}";
                if (!folders.TryGetValue(currentPath, out SolutionExplorerNode? folder))
                {
                    folder = new SolutionExplorerNode(parts[index], "F", currentPath);
                    folders[currentPath] = folder;
                    parent.Children.Add(folder);
                }

                parent = folder;
            }

            parent.Children.Add(new SolutionExplorerNode(parts[^1], GetFileKind(parts[^1]), file.Include));
        }
    }

    private static string GetFileKind(string fileName)
    {
        return Path.GetExtension(fileName).Equals(".xaml", StringComparison.OrdinalIgnoreCase)
            ? "X"
            : "C";
    }

    private static TreeViewItem? FindTreeItem(ItemsControl parent, string fileName)
    {
        for (int index = 0; index < parent.Items.Count; index++)
        {
            if (parent.ItemContainerGenerator.ContainerFromIndex(index) is not TreeViewItem item)
            {
                continue;
            }

            if (item.DataContext is SolutionExplorerNode node
                && (string.Equals(node.Path, fileName, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(node.Name, Path.GetFileName(fileName), StringComparison.OrdinalIgnoreCase)))
            {
                return item;
            }

            item.IsExpanded = true;
            item.UpdateLayout();
            TreeViewItem? child = FindTreeItem(item, fileName);
            if (child is not null)
            {
                return child;
            }
        }

        return null;
    }

    public void HandleSelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is SolutionExplorerNode node && node.Kind == "P")
        {
            SelectedProject = Solution?.Projects.FirstOrDefault(project =>
                string.Equals(project.Name, node.Name, StringComparison.OrdinalIgnoreCase));
        }
    }

    private static readonly DependencyProperty SelectedProjectProperty = DependencyProperty.Register(
        nameof(SelectedProject),
        typeof(SolutionProjectModel),
        typeof(SolutionExplorerControl),
        new PropertyMetadata(null));

    /// <summary>
    /// Gets the currently selected project, when a project node is selected.
    /// </summary>
    /// <value>The selected project, or <see langword="null"/>.</value>
    public SolutionProjectModel? SelectedProject
    {
        get => (SolutionProjectModel?)GetValue(SelectedProjectProperty);
        private set => SetValue(SelectedProjectProperty, value);
    }
}
