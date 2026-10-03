namespace Provident.Foundations.WinForms.Controls
{
    partial class CollapsiblePanel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CollapsiblePanel));
            CommandPanel = new Panel();
            CollapseExpandButton = new Button();
            ButtonImages = new ImageList(components);
            PanelTitle = new SectionTitleHeader();
            CommandPanel.SuspendLayout();
            SuspendLayout();
            // 
            // CommandPanel
            // 
            CommandPanel.Controls.Add(PanelTitle);
            CommandPanel.Controls.Add(CollapseExpandButton);
            CommandPanel.Dock = DockStyle.Top;
            CommandPanel.Location = new Point(0, 0);
            CommandPanel.MaximumSize = new Size(0, 20);
            CommandPanel.MinimumSize = new Size(0, 20);
            CommandPanel.Name = "CommandPanel";
            CommandPanel.Size = new Size(1182, 20);
            CommandPanel.TabIndex = 0;
            // 
            // CollapseExpandButton
            // 
            CollapseExpandButton.Dock = DockStyle.Right;
            CollapseExpandButton.FlatStyle = FlatStyle.Popup;
            CollapseExpandButton.ImageIndex = 0;
            CollapseExpandButton.ImageList = ButtonImages;
            CollapseExpandButton.Location = new Point(1162, 0);
            CollapseExpandButton.Name = "CollapseExpandButton";
            CollapseExpandButton.Size = new Size(20, 20);
            CollapseExpandButton.TabIndex = 0;
            CollapseExpandButton.UseVisualStyleBackColor = true;
            // 
            // ButtonImages
            // 
            ButtonImages.ColorDepth = ColorDepth.Depth32Bit;
            ButtonImages.ImageStream = (ImageListStreamer)resources.GetObject("ButtonImages.ImageStream");
            ButtonImages.TransparentColor = Color.Transparent;
            ButtonImages.Images.SetKeyName(0, "Collapse_16xLG.png");
            ButtonImages.Images.SetKeyName(1, "Expand_16xMD.png");
            // 
            // PanelTitle
            // 
            PanelTitle.Dock = DockStyle.Fill;
            PanelTitle.Location = new Point(0, 0);
            PanelTitle.Margin = new Padding(4);
            PanelTitle.Name = "PanelTitle";
            PanelTitle.Padding = new Padding(5, 0, 0, 0);
            PanelTitle.Size = new Size(1162, 20);
            PanelTitle.TabIndex = 2;
            PanelTitle.Text = "(ContentPanel)";
            PanelTitle.VisualStylesMode = VisualStylesMode.Latest;
            // 
            // CollapsiblePanel
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(CommandPanel);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3);
            Name = "CollapsiblePanel";
            Size = new Size(1182, 498);
            CommandPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel CommandPanel;
        private Button CollapseExpandButton;
        private ImageList ButtonImages;
        private SectionTitleHeader PanelTitle;
    }
}
