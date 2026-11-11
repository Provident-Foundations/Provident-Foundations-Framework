using Provident.Foundations.VisualStudio.Model;
using Provident.Foundations.Wpf.Controls.SolutionExplorer;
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
    #region Public Events
    /// <summary>
    /// Occurs when an item in the tree is double-clicked.
    /// </summary>
    public event SolutionExplorerNodeEventHandler? NodeDoubleClicked;

    /// <summary>
    /// Occurs when the displayed solution is closed.
    /// </summary>
    public event EventHandler? SolutionClosed;
    #endregion

    #region Private Member Declarations
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="SolutionExplorerControl"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public SolutionExplorerControl()
    {
        InitializeComponent();

        SolutionTree.MouseDoubleClick += HandleItemDoubleClicked;
    }
    #endregion

    #region Public Dependency Properties
    /// <summary>
    /// Identifies the <see cref="SelectedProject"/> dependency property.
    /// </summary>
    private static readonly DependencyProperty SelectedProjectProperty = DependencyProperty.Register(
        nameof(SelectedProject),
        typeof(SolutionProjectModel),
        typeof(SolutionExplorerControl),
        new PropertyMetadata(null));

    /// <summary>
    /// Identifies the <see cref="Solution"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SolutionProperty = DependencyProperty.Register(
        nameof(Solution),
        typeof(VsSolutionModel),
        typeof(SolutionExplorerControl),
        new PropertyMetadata(null, HandleSolutionChanged));
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets the reference to the currently selected project, when a project node is selected.
    /// </summary>
    /// <value>
    /// The selected <see cref="SolutionProjectModel"/> instance, or <see langword="null"/>.
    /// </value>
    public SolutionProjectModel? SelectedProject
    {
        get => (SolutionProjectModel?)GetValue(SelectedProjectProperty);
        private set => SetValue(SelectedProjectProperty, value);
    }

    /// <summary>
    /// Gets or sets the reference to the solution displayed by the control.
    /// </summary>
    /// <value>
    /// The <see cref="VsSolutionModel"/> solution model instance, or <see langword="null"/>.
    /// </value>
    public VsSolutionModel? Solution
    {
        get => (VsSolutionModel?)GetValue(SolutionProperty);
        set => SetValue(SolutionProperty, value);
    }
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Releases the reference to the solution instance and raises the <see cref="SolutionClosed"/> event.
    /// </summary>
    public void CloseSolution()
    {
        Solution = null;
        OnSolutionClosed(EventArgs.Empty);
    }

    /// <summary>
    /// Selects and expands the first tree node representing the specified file.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the path and name of the file.
    /// </param>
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
    #endregion

    #region Private Event Methods
    /// <summary>
    /// Raises the <see cref="NodeDoubleClicked"/> event.
    /// </summary>
    /// <param name="e">
    /// A <see cref="SolutionExplorerNodeEventArgs"/> instance containing the event data.
    /// </param>
    private void OnNodeDoubleClicked(SolutionExplorerNodeEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            NodeDoubleClicked?.Invoke(this, e);
        });
    }

    /// <summary>
    /// Raises the <see cref="SolutionClosed"/> event.
    /// </summary>
    /// <param name="e"></param>
    private void OnSolutionClosed(EventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            SolutionClosed?.Invoke(this, e);
        });
    }
    #endregion

    #region Private Event Handlers
    /// <summary>
    /// Handles the event when the Solution object is changed.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private static void HandleSolutionChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        ((SolutionExplorerControl)sender).RebuildTree();
    }

    /// <summary>
    /// Handles the event when an item in the tree is double-clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleItemDoubleClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is not null)
        {
            SolutionExplorerNode? selectedNode = (SolutionExplorerNode)((TreeView)sender).SelectedItem;
            
            if (selectedNode is not null && selectedNode.File is not null)
            {
                OnNodeDoubleClicked(new SolutionExplorerNodeEventArgs(selectedNode));
            }
        }
    }

    /// <summary>
    /// Handles the event when the selected item in the tree changes.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleSelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is SolutionExplorerNode node && node.Kind == "P")
        {
            SelectedProject = Solution?.Projects.FirstOrDefault(project =>
                string.Equals(project.Name, node.Name, StringComparison.OrdinalIgnoreCase));
        }
    }
    #endregion

    #region Private Methods / Functions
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
        // List of folders.
        Dictionary<string, SolutionExplorerNode> folders = new(StringComparer.OrdinalIgnoreCase);

        foreach (ProjectItemModel file in files)
        {
            if (string.IsNullOrWhiteSpace(file.Include))
            {
                continue;
            }
            string normalizedPath = file.Include.Replace('\\', '/');
            string[] parts = normalizedPath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            string currentPath = string.Empty;

            SolutionExplorerNode parent = projectNode;
            for (int index = 0; index < parts.Length - 1; index++)
            {
                currentPath = string.IsNullOrEmpty(currentPath)
                    ? parts[index]
                    : $"{currentPath}/{parts[index]}";

                if (!folders.TryGetValue(currentPath, out SolutionExplorerNode? folder))
                {
                    folder = new SolutionExplorerNode(parts[index], "F", currentPath);
                    folders[currentPath] = folder;
                    folder.File = file;
                    System.Diagnostics.Debug.WriteLine(file.Include);
                    parent.Children.Add(folder);
                }
                parent = folder;
                parent.Children.Add(new SolutionExplorerNode(
                    parts[^1], 
                    GetFileKind(parts[^1]), 
                    file));
            }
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
    #endregion
}
