namespace Provident.Foundations.Demo.UI;

partial class MainDialog
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components;

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainDialog));
        MainMenu = new MenuStrip();
        FileMenu = new ToolStripMenuItem();
        FileMenuNewText = new ToolStripMenuItem();
        FileMenuOpenText = new ToolStripMenuItem();
        FileMenuClosefile = new ToolStripMenuItem();
        FileMenuDivA = new ToolStripSeparator();
        FileMenuSave = new ToolStripMenuItem();
        FileMenuSaveAs = new ToolStripMenuItem();
        FileMenuDiv2 = new ToolStripSeparator();
        FileMenuMru = new ToolStripMenuItem();
        FileMenuDiv3 = new ToolStripSeparator();
        FileMenuExit = new ToolStripMenuItem();
        MainToolbar = new ToolStrip();
        MainStatus = new StatusStrip();
        ttp = new ToolTip(components);
        CreateNewTextFileButton = new ToolStripButton();
        OpenTextFileButton = new ToolStripButton();
        toolStripSeparator1 = new ToolStripSeparator();
        SaveButton = new ToolStripButton();
        SaveAllButton = new ToolStripButton();
        MainMenu.SuspendLayout();
        MainToolbar.SuspendLayout();
        SuspendLayout();
        // 
        // MainMenu
        // 
        MainMenu.Items.AddRange(new ToolStripItem[] { FileMenu });
        MainMenu.Location = new Point(0, 0);
        MainMenu.Name = "MainMenu";
        MainMenu.RenderMode = ToolStripRenderMode.Professional;
        MainMenu.Size = new Size(1341, 24);
        MainMenu.TabIndex = 0;
        MainMenu.VisualStylesMode = VisualStylesMode.Latest;
        // 
        // FileMenu
        // 
        FileMenu.DropDownItems.AddRange(new ToolStripItem[] { FileMenuNewText, FileMenuOpenText, FileMenuClosefile, FileMenuDivA, FileMenuSave, FileMenuSaveAs, FileMenuDiv2, FileMenuMru, FileMenuDiv3, FileMenuExit });
        FileMenu.Name = "FileMenu";
        FileMenu.Size = new Size(37, 20);
        FileMenu.Text = "&File";
        // 
        // FileMenuNewText
        // 
        FileMenuNewText.Image = Properties.Resources.AddTextFile;
        FileMenuNewText.Name = "FileMenuNewText";
        FileMenuNewText.Size = new Size(189, 22);
        FileMenuNewText.Text = "Create &New Text File...";
        // 
        // FileMenuOpenText
        // 
        FileMenuOpenText.Image = Properties.Resources.OpenFile;
        FileMenuOpenText.Name = "FileMenuOpenText";
        FileMenuOpenText.Size = new Size(189, 22);
        FileMenuOpenText.Text = "&Open Text File...";
        // 
        // FileMenuClosefile
        // 
        FileMenuClosefile.Image = Properties.Resources.Close;
        FileMenuClosefile.Name = "FileMenuClosefile";
        FileMenuClosefile.Size = new Size(189, 22);
        FileMenuClosefile.Text = "C&lose File";
        FileMenuClosefile.Visible = false;
        // 
        // FileMenuDivA
        // 
        FileMenuDivA.Name = "FileMenuDivA";
        FileMenuDivA.Size = new Size(186, 6);
        // 
        // FileMenuSave
        // 
        FileMenuSave.Image = Properties.Resources.Save;
        FileMenuSave.Name = "FileMenuSave";
        FileMenuSave.Size = new Size(189, 22);
        FileMenuSave.Text = "&Save File";
        FileMenuSave.Visible = false;
        // 
        // FileMenuSaveAs
        // 
        FileMenuSaveAs.Image = Properties.Resources.SaveAll;
        FileMenuSaveAs.Name = "FileMenuSaveAs";
        FileMenuSaveAs.Size = new Size(189, 22);
        FileMenuSaveAs.Text = "Save File &As...";
        FileMenuSaveAs.Visible = false;
        // 
        // FileMenuDiv2
        // 
        FileMenuDiv2.Name = "FileMenuDiv2";
        FileMenuDiv2.Size = new Size(186, 6);
        FileMenuDiv2.Visible = false;
        // 
        // FileMenuMru
        // 
        FileMenuMru.Name = "FileMenuMru";
        FileMenuMru.Size = new Size(189, 22);
        FileMenuMru.Text = "(MRU)";
        FileMenuMru.Visible = false;
        // 
        // FileMenuDiv3
        // 
        FileMenuDiv3.Name = "FileMenuDiv3";
        FileMenuDiv3.Size = new Size(186, 6);
        FileMenuDiv3.Visible = false;
        // 
        // FileMenuExit
        // 
        FileMenuExit.Name = "FileMenuExit";
        FileMenuExit.ShortcutKeys = Keys.Alt | Keys.F4;
        FileMenuExit.Size = new Size(189, 22);
        FileMenuExit.Text = "E&xit";
        // 
        // MainToolbar
        // 
        MainToolbar.Items.AddRange(new ToolStripItem[] { CreateNewTextFileButton, OpenTextFileButton, toolStripSeparator1, SaveButton, SaveAllButton });
        MainToolbar.Location = new Point(0, 24);
        MainToolbar.Name = "MainToolbar";
        MainToolbar.RenderMode = ToolStripRenderMode.Professional;
        MainToolbar.Size = new Size(1341, 25);
        MainToolbar.TabIndex = 1;
        MainToolbar.VisualStylesMode = VisualStylesMode.Latest;
        // 
        // MainStatus
        // 
        MainStatus.Location = new Point(0, 899);
        MainStatus.Name = "MainStatus";
        MainStatus.Size = new Size(1341, 22);
        MainStatus.TabIndex = 2;
        MainStatus.Text = "statusStrip1";
        // 
        // CreateNewTextFileButton
        // 
        CreateNewTextFileButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
        CreateNewTextFileButton.Image = Properties.Resources.AddTextFile;
        CreateNewTextFileButton.ImageTransparentColor = Color.Magenta;
        CreateNewTextFileButton.Name = "CreateNewTextFileButton";
        CreateNewTextFileButton.Size = new Size(23, 22);
        CreateNewTextFileButton.ToolTipText = "Create a new text file.";
        // 
        // OpenTextFileButton
        // 
        OpenTextFileButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
        OpenTextFileButton.Image = Properties.Resources.OpenFile;
        OpenTextFileButton.ImageTransparentColor = Color.Magenta;
        OpenTextFileButton.Name = "OpenTextFileButton";
        OpenTextFileButton.Size = new Size(23, 22);
        OpenTextFileButton.ToolTipText = "Open Text File";
        // 
        // toolStripSeparator1
        // 
        toolStripSeparator1.Name = "toolStripSeparator1";
        toolStripSeparator1.Size = new Size(6, 25);
        // 
        // SaveButton
        // 
        SaveButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
        SaveButton.Image = Properties.Resources.Save;
        SaveButton.ImageTransparentColor = Color.Magenta;
        SaveButton.Name = "SaveButton";
        SaveButton.Size = new Size(23, 22);
        SaveButton.ToolTipText = "Save Current Document";
        // 
        // SaveAllButton
        // 
        SaveAllButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
        SaveAllButton.Image = Properties.Resources.SaveAll;
        SaveAllButton.ImageTransparentColor = Color.Magenta;
        SaveAllButton.Name = "SaveAllButton";
        SaveAllButton.Size = new Size(23, 22);
        SaveAllButton.ToolTipText = "Save All Open Documents";
        // 
        // MainDialog
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1341, 921);
        Controls.Add(MainStatus);
        Controls.Add(MainToolbar);
        Controls.Add(MainMenu);
        Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        Icon = (Icon)resources.GetObject("$this.Icon");
        IsMdiContainer = true;
        MainMenuStrip = MainMenu;
        Margin = new Padding(4);
        Name = "MainDialog";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Provident Foundations Framework Demo";
        VisualStylesMode = VisualStylesMode.Latest;
        MainMenu.ResumeLayout(false);
        MainMenu.PerformLayout();
        MainToolbar.ResumeLayout(false);
        MainToolbar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip MainMenu;
    private ToolStrip MainToolbar;
    private StatusStrip MainStatus;
    private ToolTip ttp;
    private ToolStripMenuItem FileMenu;
    private ToolStripMenuItem FileMenuNewText;
    private ToolStripMenuItem FileMenuOpenText;
    private ToolStripMenuItem FileMenuClosefile;
    private ToolStripSeparator FileMenuDivA;
    private ToolStripMenuItem FileMenuSave;
    private ToolStripMenuItem FileMenuSaveAs;
    private ToolStripSeparator FileMenuDiv2;
    private ToolStripMenuItem FileMenuExit;
    private ToolStripMenuItem FileMenuMru;
    private ToolStripSeparator FileMenuDiv3;
    private ToolStripButton CreateNewTextFileButton;
    private ToolStripButton OpenTextFileButton;
    private ToolStripSeparator toolStripSeparator1;
    private ToolStripButton SaveButton;
    private ToolStripButton SaveAllButton;
}
