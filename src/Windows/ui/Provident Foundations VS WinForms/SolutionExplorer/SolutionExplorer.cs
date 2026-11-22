using Provident.Foundations.VisualStudio.Model;
using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;
using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;
using Provident.Foundations.VisualStudio.Xaml.Validation;
using Provident.Foundations.WinForms.Controls.Inheritable;
using System.ComponentModel;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer
{
    /// <summary>
    /// Provides a control that is similar to the Visual Studio Solution Explorer.
    /// </summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    public partial class SolutionExplorer : ProvidentControlBase
    {
        #region Public Events
        /// <summary>
        /// Occurs when the solution is closed by the solution explorer.
        /// </summary>
        public event EventHandler? SolutionClosed;

        /// <summary>
        /// Occurs when a project analysis is completed.
        /// </summary>
        public event EventHandler<XamlProjectValidationResult>? ProjectAnalyzed;
        #endregion

        #region Private Member Declarations
        /// <summary>
        /// The reference to the loaded solution instance.
        /// </summary>
        private VsSolutionModel? _solution;

        /// <summary>
        /// The reference to the currently selected project.
        /// </summary>
        private SolutionProjectModel? _selectedProject;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="SolutionExplorer"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public SolutionExplorer()
        {
            InitializeComponent();
        }

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed && disposing)
            {
                components?.Dispose();
            }

            _selectedProject = null;
            _solution = null;
            components = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets the reference to the solution model displayed by the control.
        /// </summary>
        /// <value>
        /// The <see cref="VsSolutionModel"/> reference, or <b>null</b>.
        /// </value>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VsSolutionModel? Solution
        {
            get => _solution;
            set
            {
                _solution = value;
                UpdateTreeView();
                Invalidate();
            }
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Assigns event handlers to the child controls of the solution explorer.
        /// </summary>
        protected override void AssignChildEventHandlers()
        {
            CloseTreeButton.Click += HandleCloseClicked;
            ProjectMenUValidateIds.Click += HandleValidationClicked;
        }

        /// <summary>
        /// Removes event handlers from the child controls of the solution explorer.
        /// </summary>
        protected override void RemoveChildEventHandlers()
        {
            CloseTreeButton.Click -= HandleCloseClicked;
            ProjectMenUValidateIds.Click -= HandleValidationClicked;
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Gets a copy of an image from the solution explorer image list.
        /// </summary>
        /// <param name="imageIndex">The zero-based image-list index.</param>
        /// <returns>A copy of the requested image.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="imageIndex"/> is outside the image-list range.
        /// </exception>
        public Image GetTreeImage(int imageIndex)
        {
            if (imageIndex < 0 || imageIndex >= TreeImages.Images.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(imageIndex));
            }

            return (Image)TreeImages.Images[imageIndex].Clone();
        }

        public void GotoFile(string fileName)
        {
            SetPreLoadState();

            TreeNode root = VsTree.Nodes[0];
            TreeNode? node = FindFileNode(root, fileName);

            if (node is not null)
            {
                VsTree.HideSelection = false;
                VsTree.SelectedNode = node;
            }

            SetPostLoadState();
        }
        #endregion

        #region Private Event Methods
        private void OnProjectAnalyzed(XamlProjectValidationResult result)
        {
            ContinueInMainThread(() =>
            {
                ProjectAnalyzed?.Invoke(this, result);
            });
        }
        /// <summary>
        /// Raises the <see cref="SolutionClosed"/> event.
        /// </summary>
        /// <param name="e"></param>
        private void OnSolutionClosed(EventArgs e)
        {
            SolutionClosed?.Invoke(this, e);
        }
        #endregion

        #region Private Event Handlers

        private void HandleCloseClicked(object? sender, EventArgs e)
        {
            _solution = null;
            _selectedProject = null;
            this.VsTree.Nodes.Clear();
            OnSolutionClosed(e);
        }


        private void HandleValidationClicked(object? sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            this.Enabled = false;

            TreeNode? node = VsTree.SelectedNode;
            if (node?.Tag is SeProject selectedProject && _solution is not null)
            {
                _selectedProject = FindProjectModel(selectedProject.Name);
                if (_selectedProject is not null)
                {
                    RunValidationOnXmlItemsAsync();
                    return;
                }
            }

            Enabled = true;
            Cursor = Cursors.Default;
        }


        #endregion

        #region Private Methods / Functions
        /// <summary>
        /// Updates the tree view content.
        /// </summary>
        private void UpdateTreeView()
        {
            VsTree.Nodes.Clear();
            if (_solution is null)
            {
                return;
            }

            // Create the root solution node.
            var treeSolution = new SeSolution(_solution);
            TreeNode rootNode = CreateNode($"Solution: {treeSolution.DisplayText ?? "No Solution"}", treeSolution.ImageIndex);
            rootNode.Tag = treeSolution;
            VsTree.Nodes.Add(rootNode);

            // Add the solution folders.
            AddSolutionFolders(treeSolution, rootNode);

            // Add the projects.
            AddProjects(treeSolution, rootNode);

            rootNode.Expand();

        }

        /// <summary>
        /// Adds the solution folders to the tree viw.
        /// </summary>
        /// <param name="solution"></param>
        /// <param name="rootNode"></param>
        private void AddSolutionFolders(SeSolution solution, TreeNode rootNode)
        {
            // Add the solution folders.
            int length = solution.SolutionFolders.Count;
            for (int index = 0; index < length; index++)
            {
                // Create and add the solution folder tree node.
                SeSolutionFolder folder = solution.SolutionFolders[index];
                TreeNode folderNode = CreateNode(folder.DisplayText, folder.ImageIndex);
                folderNode.Tag = folder;

                foreach (var child in folder.Children)
                {
                    TreeNode childNode = CreateNode(child, SolutionImageConstants.ImageIndexImageFileOther);
                    childNode.Tag = child;
                    folderNode.Nodes.Add(childNode);
                }

                rootNode.Nodes.Add(folderNode);
            }
        }

        /// <summary>
        /// Adds the list of projects to the tree view.
        /// </summary>
        /// <param name="solution"></param>
        /// <param name="rootNode"></param>
        private void AddProjects(SeSolution solution, TreeNode rootNode)
        {
            foreach (var project in solution.Projects)
            {
                TreeNode projectNode = CreateNode(project.DisplayText, project.ImageIndex);
                projectNode.Tag = project;
                rootNode.Nodes.Add(projectNode);

                AddDependencyFolders(projectNode, project);
                AddFoldersAndFiles(projectNode, project);
            }
            rootNode.Expand();
        }

        /// <summary>
        /// Creates and adds the dependency folders to the tree view.
        /// </summary>
        /// <param name="projectNode"></param>
        /// <param name="project"></param>
        private void AddDependencyFolders(TreeNode projectNode, SeProject project)
        {
            if (project.FrameworksFolder is not null)
            {
                projectNode.Nodes.Add(CreateDataNode(project.FrameworksFolder));
            }

            if (project.PackagesFolder is not null)
            {
                TreeNode packagesNode = CreateDataNode(project.PackagesFolder);
                projectNode.Nodes.Add(packagesNode);

                if (project.PackagesFolder.References is not null)
                {
                    foreach (var item in project.PackagesFolder.References)
                    {
                        packagesNode.Nodes.Add(CreateDataNode(item));
                    }
                }
            }

            if (project.ProjectRefFolder is not null)
            {
                TreeNode projectsRefNode = CreateDataNode(project.ProjectRefFolder);
                projectNode.Nodes.Add(projectsRefNode);

                if (project.ProjectRefFolder.References is not null)
                {
                    foreach (var item in project.ProjectRefFolder.References)
                    {
                        projectsRefNode.Nodes.Add(CreateDataNode(item));
                    }
                }
            }
        }

        /// <summary>
        /// Adds the list of folders and code files to the tree view for the specified project.
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        private void AddFoldersAndFiles(TreeNode projectNode, SeProject project)
        {
            if (project.ProjectTopList is null)
            {
                return;
            }

            AddCodeItems(projectNode, project.ProjectTopList);
        }

        /// <summary>
        /// Adds code folders and files to a parent tree node.
        /// </summary>
        /// <param name="parentNode">The node to which the code items are added.</param>
        /// <param name="items">The code folders and files to add.</param>
        private static void AddCodeItems(TreeNode parentNode, SeCodeItemCollection items)
        {
            foreach (SeCodeItem item in items)
            {
                TreeNode itemNode = CreateDataNode(item);
                if (itemNode.Text == "")
                {
                    itemNode.Text = item.Name;
                }
                parentNode.Nodes.Add(itemNode);

                if (item is SeCodeFolder folder)
                {
                    AddCodeItems(itemNode, folder.Children);
                }
            }
        }

        /// <summary>
        /// Creates a tree node for a Solution Explorer data item.
        /// </summary>
        /// <param name="item">The data item represented by the node.</param>
        /// <returns>The created tree node.</returns>
        private static TreeNode CreateDataNode(ISolutionExplorerTreeData item)
        {
            if (string.IsNullOrEmpty(item.DisplayText))
            {
                item.Name = item.DisplayText;
            }
            TreeNode node = CreateNode(item.DisplayText, item.ImageIndex);
            node.Tag = item;
            return node;
        }

        /// <summary>
        /// Finds the solution project model represented by a tree project.
        /// </summary>
        /// <param name="projectName">The project name displayed in the tree.</param>
        /// <returns>The matching project model, or <b>null</b> when it cannot be found.</returns>
        private SolutionProjectModel? FindProjectModel(string projectName)
        {
            if (_solution is null)
            {
                return null;
            }

            foreach (SolutionProjectModel project in _solution.Projects)
            {
                if (string.Equals(project.Name, projectName, StringComparison.OrdinalIgnoreCase))
                {
                    return project;
                }
            }

            return null;
        }

        private async Task RunValidationOnXmlItemsAsync()
        {
            XamlStyleIdValidator validator = new XamlStyleIdValidator();
            XamlProjectValidationResult result =
            await validator.ValidateXamlProjectAsync(_selectedProject).ConfigureAwait(false);
            ContinueInMainThread(() =>
            {
                OnProjectAnalyzed(result);
                Enabled = true;
                Cursor = Cursors.Default;
            });
        }

        /// <summary>
        /// Creates a new tree node instance.
        /// </summary>
        /// <param name="text">
        /// The text to display on the node.
        /// </param>
        /// <param name="imageIndex">
        /// The ordinal index of the image to use.
        /// </param>
        /// <returns>
        /// The <see cref="TreeNode"/> instance to be added to the tree view.
        /// </returns>
        private static TreeNode CreateNode(string text, int imageIndex) =>
            new(text, imageIndex, imageIndex);

        private TreeNode? FindFileNode(TreeNode startNode, string fileName)
        {
            TreeNode? foundNode = null;

            if (startNode.Tag is SeCodeFile)
            {
                if (((SeCodeFile)startNode.Tag).Path == fileName)
                {
                    foundNode = startNode;
                }
            }
            else
            {
                int length = startNode.Nodes.Count;
                int index = 0;
                while (index < length && foundNode is null)
                {
                    foundNode = FindFileNode(startNode.Nodes[index], fileName);
                    index++;
                }
            }
            return foundNode;
        }
        #endregion
    }
}
