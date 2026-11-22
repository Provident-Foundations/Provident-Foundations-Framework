namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer
{
    partial class SolutionExplorer
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components;

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SolutionExplorer));
            VsTree = new TreeView();
            TreeImages = new ImageList(components);
            TreeTitle = new Panel();
            TitleLabel = new Provident.Foundations.WinForms.Controls.AdvancedLabel();
            CloseTreeButton = new Provident.Foundations.WinForms.Controls.Buttons.WebButton();
            ProjectMenu = new ContextMenuStrip(components);
            ProjectMenUValidateIds = new ToolStripMenuItem();
            TreeTitle.SuspendLayout();
            ProjectMenu.SuspendLayout();
            SuspendLayout();
            // 
            // VsTree
            // 
            VsTree.BackColor = Color.FromArgb(40, 40, 40);
            VsTree.Dock = DockStyle.Fill;
            VsTree.ImageIndex = 0;
            VsTree.ImageList = TreeImages;
            VsTree.Location = new Point(0, 20);
            VsTree.Margin = new Padding(41, 19, 41, 19);
            VsTree.Name = "VsTree";
            VsTree.SelectedImageIndex = 0;
            VsTree.Size = new Size(500, 380);
            VsTree.TabIndex = 2;
            // 
            // TreeImages
            // 
            TreeImages.ColorDepth = ColorDepth.Depth32Bit;
            TreeImages.ImageStream = (ImageListStreamer)resources.GetObject("TreeImages.ImageStream");
            TreeImages.TransparentColor = Color.Transparent;
            TreeImages.Images.SetKeyName(0, "SolutionExplorerViews.png");
            TreeImages.Images.SetKeyName(1, "FolderOpened.png");
            TreeImages.Images.SetKeyName(2, "CSProjectNode.png");
            TreeImages.Images.SetKeyName(3, "VBProjectNode.png");
            TreeImages.Images.SetKeyName(4, "FSProjectNode.png");
            TreeImages.Images.SetKeyName(5, "PropertiesFolderClosed.png");
            TreeImages.Images.SetKeyName(6, "ReferenceGroup.png");
            TreeImages.Images.SetKeyName(7, "Frameworks16.png");
            TreeImages.Images.SetKeyName(8, "Reference.png");
            TreeImages.Images.SetKeyName(9, "NuGet.png");
            TreeImages.Images.SetKeyName(10, "NuGetNoColor.png");
            TreeImages.Images.SetKeyName(11, "Projects16.png");
            TreeImages.Images.SetKeyName(12, "Projects16.png");
            TreeImages.Images.SetKeyName(13, "FolderClosed.png");
            TreeImages.Images.SetKeyName(14, "CSFileNode.png");
            TreeImages.Images.SetKeyName(15, "VBFileNode.png");
            TreeImages.Images.SetKeyName(16, "FSFileNode.png");
            TreeImages.Images.SetKeyName(17, "CSApplication.png");
            TreeImages.Images.SetKeyName(18, "Assembly.png");
            TreeImages.Images.SetKeyName(19, "XamlFile.png");
            TreeImages.Images.SetKeyName(20, "HTMLFile.png");
            TreeImages.Images.SetKeyName(21, "ASPRazorFile.png");
            TreeImages.Images.SetKeyName(22, "IconFile.png");
            TreeImages.Images.SetKeyName(23, "FileGroupDefault.png");
            TreeImages.Images.SetKeyName(24, "PropertiesFolderOpen.png");
            TreeImages.Images.SetKeyName(25, "WindowsForm.png");
            TreeImages.Images.SetKeyName(26, "WindowsFormLibrary.png");
            TreeImages.Images.SetKeyName(27, "WebURL.png");
            TreeImages.Images.SetKeyName(28, "WebWarning.png");
            TreeImages.Images.SetKeyName(29, "WindowsAzure.png");
            TreeImages.Images.SetKeyName(30, "WindowsService.png");
            TreeImages.Images.SetKeyName(31, "Wizard.png");
            TreeImages.Images.SetKeyName(32, "Word.png");
            TreeImages.Images.SetKeyName(33, "WPFApplication.png");
            TreeImages.Images.SetKeyName(34, "WPFLibrary.png");
            // 
            // TreeTitle
            // 
            TreeTitle.BackColor = Color.FromArgb(40, 40, 40);
            TreeTitle.Controls.Add(TitleLabel);
            TreeTitle.Controls.Add(CloseTreeButton);
            TreeTitle.Dock = DockStyle.Top;
            TreeTitle.ForeColor = Color.White;
            TreeTitle.ImeMode = ImeMode.NoControl;
            TreeTitle.Location = new Point(0, 0);
            TreeTitle.Name = "TreeTitle";
            TreeTitle.Padding = new Padding(10, 0, 0, 0);
            TreeTitle.Size = new Size(500, 20);
            TreeTitle.TabIndex = 3;
            // 
            // TitleLabel
            // 
            TitleLabel.Dock = DockStyle.Fill;
            TitleLabel.Font = new Font("Segoe UI", 9.25F);
            TitleLabel.Location = new Point(10, 0);
            TitleLabel.Margin = new Padding(41, 0, 41, 0);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(470, 20);
            TitleLabel.TabIndex = 1;
            TitleLabel.Text = "Solution Explorer";
            TitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // CloseTreeButton
            // 
            CloseTreeButton.BackColorHover = Color.Purple;
            CloseTreeButton.BackColorPressed = Color.FromArgb(64, 0, 64);
            CloseTreeButton.CornerRadius = 2;
            CloseTreeButton.Dock = DockStyle.Right;
            CloseTreeButton.FlatStyle = FlatStyle.Flat;
            CloseTreeButton.Font = new Font("Segoe MDL2 Assets", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CloseTreeButton.ForeColorHover = Color.White;
            CloseTreeButton.ForeColorPressed = Color.White;
            CloseTreeButton.Location = new Point(480, 0);
            CloseTreeButton.Name = "CloseTreeButton";
            CloseTreeButton.Size = new Size(20, 20);
            CloseTreeButton.TabIndex = 0;
            CloseTreeButton.Text = "";
            CloseTreeButton.UseVisualStyleBackColor = true;
            // 
            // ProjectMenu
            // 
            ProjectMenu.Items.AddRange(new ToolStripItem[] { ProjectMenUValidateIds });
            ProjectMenu.Name = "ProjectMenu";
            ProjectMenu.Size = new Size(230, 26);
            // 
            // ProjectMenUValidateIds
            // 
            ProjectMenUValidateIds.Name = "ProjectMenUValidateIds";
            ProjectMenUValidateIds.Size = new Size(229, 22);
            ProjectMenUValidateIds.Text = "&Validate XML Style ID Values...";
            // 
            // SolutionExplorer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 28, 28);
            Controls.Add(VsTree);
            Controls.Add(TreeTitle);
            Font = new Font("Segoe UI", 9.25F);
            ForeColor = Color.White;
            Margin = new Padding(3);
            Name = "SolutionExplorer";
            Size = new Size(500, 400);
            TreeTitle.ResumeLayout(false);
            ProjectMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TreeView VsTree;
        private ImageList TreeImages;
        private Panel TreeTitle;
        private WinForms.Controls.AdvancedLabel TitleLabel;
        private WinForms.Controls.Buttons.WebButton CloseTreeButton;
        private ContextMenuStrip ProjectMenu;
        private ToolStripMenuItem ProjectMenUValidateIds;
    }
}
