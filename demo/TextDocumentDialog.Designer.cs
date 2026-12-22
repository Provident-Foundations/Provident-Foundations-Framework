namespace Provident.Foundations.Demo.UI
{
    partial class TextDocumentDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TextDocumentDialog));
            TextMainMenu = new MenuStrip();
            TextEditMenu = new ToolStripMenuItem();
            TextEditMenuUndo = new ToolStripMenuItem();
            TextEditMenuUndoDiv = new ToolStripSeparator();
            TextEditMenuCut = new ToolStripMenuItem();
            TextEditMenuCopy = new ToolStripMenuItem();
            TextEditMenuPaste = new ToolStripMenuItem();
            TextEditMenuDelete = new ToolStripMenuItem();
            TextEditMenuClipboardDiv = new ToolStripSeparator();
            TextEditMenuFind = new ToolStripMenuItem();
            TextEditMenuFindNext = new ToolStripMenuItem();
            TextEditMenuFindPrevious = new ToolStripMenuItem();
            TextEditMenuReplace = new ToolStripMenuItem();
            TextEditMenuSearchDiv = new ToolStripSeparator();
            TextEditMenuGoTo = new ToolStripMenuItem();
            TextEditMenuInsertDate = new ToolStripMenuItem();
            TextEditMenuFontDiv = new ToolStripSeparator();
            TextEditMenuFont = new ToolStripMenuItem();
            TextViewMenu = new ToolStripMenuItem();
            TextViewMenuZoom = new ToolStripMenuItem();
            TextViewMenuZoomIn = new ToolStripMenuItem();
            TextViewMenuZoomOut = new ToolStripMenuItem();
            TextViewMenuZoomRestore = new ToolStripMenuItem();
            TextViewMenuWordWrap = new ToolStripMenuItem();
            TextViewMenuShowStatus = new ToolStripMenuItem();
            TextMainToolbar = new ToolStrip();
            UndoButton = new ToolStripButton();
            UndoSeperator = new ToolStripSeparator();
            CutButton = new ToolStripButton();
            CopyButton = new ToolStripButton();
            PasteButton = new ToolStripButton();
            DeleteButton = new ToolStripButton();
            ClipboardSeperator = new ToolStripSeparator();
            FindButton = new ToolStripButton();
            InsertDateButton = new ToolStripButton();
            FontSeperator = new ToolStripSeparator();
            ToolbarFontLabel = new ToolStripLabel();
            FontList = new ToolStripComboBox();
            FontSizeList = new ToolStripComboBox();
            TextStatus = new StatusStrip();
            StatusCoordinatesLabel = new ToolStripStatusLabel();
            StatusLengthLabel = new ToolStripStatusLabel();
            StatusZoomLabel = new ToolStripStatusLabel();
            StatusEncodingLabel = new ToolStripStatusLabel();
            StatusZoomInLabel = new ToolStripSplitButton();
            StatusZoomOutLabel = new ToolStripSplitButton();
            MainText = new TextBox();
            TextMainMenu.SuspendLayout();
            TextMainToolbar.SuspendLayout();
            TextStatus.SuspendLayout();
            SuspendLayout();
            // 
            // TextMainMenu
            // 
            TextMainMenu.Items.AddRange(new ToolStripItem[] { TextEditMenu, TextViewMenu });
            TextMainMenu.Location = new Point(0, 0);
            TextMainMenu.Name = "TextMainMenu";
            TextMainMenu.RenderMode = ToolStripRenderMode.Professional;
            TextMainMenu.Size = new Size(1040, 24);
            TextMainMenu.TabIndex = 0;
            TextMainMenu.Visible = false;
            TextMainMenu.VisualStylesMode = VisualStylesMode.Latest;
            // 
            // TextEditMenu
            // 
            TextEditMenu.DropDownItems.AddRange(new ToolStripItem[] { TextEditMenuUndo, TextEditMenuUndoDiv, TextEditMenuCut, TextEditMenuCopy, TextEditMenuPaste, TextEditMenuDelete, TextEditMenuClipboardDiv, TextEditMenuFind, TextEditMenuFindNext, TextEditMenuFindPrevious, TextEditMenuReplace, TextEditMenuSearchDiv, TextEditMenuGoTo, TextEditMenuInsertDate, TextEditMenuFontDiv, TextEditMenuFont });
            TextEditMenu.Name = "TextEditMenu";
            TextEditMenu.Size = new Size(39, 20);
            TextEditMenu.Text = "&Edit";
            // 
            // TextEditMenuUndo
            // 
            TextEditMenuUndo.Image = Properties.Resources.Undo;
            TextEditMenuUndo.Name = "TextEditMenuUndo";
            TextEditMenuUndo.ShortcutKeys = Keys.Control | Keys.Z;
            TextEditMenuUndo.Size = new Size(196, 22);
            TextEditMenuUndo.Text = "&Undo";
            // 
            // TextEditMenuUndoDiv
            // 
            TextEditMenuUndoDiv.Name = "TextEditMenuUndoDiv";
            TextEditMenuUndoDiv.Size = new Size(193, 6);
            // 
            // TextEditMenuCut
            // 
            TextEditMenuCut.Enabled = false;
            TextEditMenuCut.Image = Properties.Resources.Cut;
            TextEditMenuCut.Name = "TextEditMenuCut";
            TextEditMenuCut.ShortcutKeys = Keys.Control | Keys.X;
            TextEditMenuCut.Size = new Size(196, 22);
            TextEditMenuCut.Text = "Cu&t";
            // 
            // TextEditMenuCopy
            // 
            TextEditMenuCopy.Enabled = false;
            TextEditMenuCopy.Image = Properties.Resources.Copy;
            TextEditMenuCopy.Name = "TextEditMenuCopy";
            TextEditMenuCopy.ShortcutKeys = Keys.Control | Keys.C;
            TextEditMenuCopy.Size = new Size(196, 22);
            TextEditMenuCopy.Text = "&Copy";
            // 
            // TextEditMenuPaste
            // 
            TextEditMenuPaste.Enabled = false;
            TextEditMenuPaste.Image = Properties.Resources.Paste;
            TextEditMenuPaste.Name = "TextEditMenuPaste";
            TextEditMenuPaste.ShortcutKeys = Keys.Control | Keys.V;
            TextEditMenuPaste.Size = new Size(196, 22);
            TextEditMenuPaste.Text = "&Paste";
            // 
            // TextEditMenuDelete
            // 
            TextEditMenuDelete.Enabled = false;
            TextEditMenuDelete.Image = Properties.Resources.DeleteDocument;
            TextEditMenuDelete.Name = "TextEditMenuDelete";
            TextEditMenuDelete.ShortcutKeys = Keys.Delete;
            TextEditMenuDelete.Size = new Size(196, 22);
            TextEditMenuDelete.Text = "De&lete";
            // 
            // TextEditMenuClipboardDiv
            // 
            TextEditMenuClipboardDiv.Name = "TextEditMenuClipboardDiv";
            TextEditMenuClipboardDiv.Size = new Size(193, 6);
            // 
            // TextEditMenuFind
            // 
            TextEditMenuFind.Enabled = false;
            TextEditMenuFind.Image = Properties.Resources.FindInFile;
            TextEditMenuFind.Name = "TextEditMenuFind";
            TextEditMenuFind.ShortcutKeys = Keys.Control | Keys.F;
            TextEditMenuFind.Size = new Size(196, 22);
            TextEditMenuFind.Text = "&Find";
            // 
            // TextEditMenuFindNext
            // 
            TextEditMenuFindNext.Enabled = false;
            TextEditMenuFindNext.Image = Properties.Resources.FindNext1;
            TextEditMenuFindNext.Name = "TextEditMenuFindNext";
            TextEditMenuFindNext.ShortcutKeys = Keys.F3;
            TextEditMenuFindNext.Size = new Size(196, 22);
            TextEditMenuFindNext.Text = "Find Next";
            // 
            // TextEditMenuFindPrevious
            // 
            TextEditMenuFindPrevious.Enabled = false;
            TextEditMenuFindPrevious.Image = Properties.Resources.FindPrevious;
            TextEditMenuFindPrevious.Name = "TextEditMenuFindPrevious";
            TextEditMenuFindPrevious.ShortcutKeys = Keys.Shift | Keys.F3;
            TextEditMenuFindPrevious.Size = new Size(196, 22);
            TextEditMenuFindPrevious.Text = "Find Previous";
            // 
            // TextEditMenuReplace
            // 
            TextEditMenuReplace.Enabled = false;
            TextEditMenuReplace.Image = Properties.Resources.ReplaceAll;
            TextEditMenuReplace.Name = "TextEditMenuReplace";
            TextEditMenuReplace.ShortcutKeys = Keys.Control | Keys.H;
            TextEditMenuReplace.Size = new Size(196, 22);
            TextEditMenuReplace.Text = "&Replace";
            // 
            // TextEditMenuSearchDiv
            // 
            TextEditMenuSearchDiv.Name = "TextEditMenuSearchDiv";
            TextEditMenuSearchDiv.Size = new Size(193, 6);
            // 
            // TextEditMenuGoTo
            // 
            TextEditMenuGoTo.Name = "TextEditMenuGoTo";
            TextEditMenuGoTo.ShortcutKeys = Keys.Control | Keys.G;
            TextEditMenuGoTo.Size = new Size(196, 22);
            TextEditMenuGoTo.Text = "&Go To";
            // 
            // TextEditMenuInsertDate
            // 
            TextEditMenuInsertDate.Image = Properties.Resources.DateTimePicker;
            TextEditMenuInsertDate.Name = "TextEditMenuInsertDate";
            TextEditMenuInsertDate.Size = new Size(196, 22);
            TextEditMenuInsertDate.Text = "Insert Date/Time";
            // 
            // TextEditMenuFontDiv
            // 
            TextEditMenuFontDiv.Name = "TextEditMenuFontDiv";
            TextEditMenuFontDiv.Size = new Size(193, 6);
            // 
            // TextEditMenuFont
            // 
            TextEditMenuFont.Image = Properties.Resources.Font;
            TextEditMenuFont.Name = "TextEditMenuFont";
            TextEditMenuFont.Size = new Size(196, 22);
            TextEditMenuFont.Text = "Font";
            // 
            // TextViewMenu
            // 
            TextViewMenu.DropDownItems.AddRange(new ToolStripItem[] { TextViewMenuZoom, TextViewMenuWordWrap, TextViewMenuShowStatus });
            TextViewMenu.Name = "TextViewMenu";
            TextViewMenu.Size = new Size(44, 20);
            TextViewMenu.Text = "&View";
            // 
            // TextViewMenuZoom
            // 
            TextViewMenuZoom.DropDownItems.AddRange(new ToolStripItem[] { TextViewMenuZoomIn, TextViewMenuZoomOut, TextViewMenuZoomRestore });
            TextViewMenuZoom.Image = Properties.Resources.ZoomToggle;
            TextViewMenuZoom.Name = "TextViewMenuZoom";
            TextViewMenuZoom.Size = new Size(158, 22);
            TextViewMenuZoom.Text = "&Zoom";
            // 
            // TextViewMenuZoomIn
            // 
            TextViewMenuZoomIn.Image = Properties.Resources.ZoomIn;
            TextViewMenuZoomIn.Name = "TextViewMenuZoomIn";
            TextViewMenuZoomIn.ShortcutKeys = Keys.Control | Keys.Oemplus;
            TextViewMenuZoomIn.Size = new Size(222, 22);
            TextViewMenuZoomIn.Text = "Zoom &In";
            // 
            // TextViewMenuZoomOut
            // 
            TextViewMenuZoomOut.Image = Properties.Resources.ZoomOut;
            TextViewMenuZoomOut.Name = "TextViewMenuZoomOut";
            TextViewMenuZoomOut.ShortcutKeys = Keys.Control | Keys.OemMinus;
            TextViewMenuZoomOut.Size = new Size(222, 22);
            TextViewMenuZoomOut.Text = "Zoom &Out";
            // 
            // TextViewMenuZoomRestore
            // 
            TextViewMenuZoomRestore.Name = "TextViewMenuZoomRestore";
            TextViewMenuZoomRestore.ShortcutKeys = Keys.Control | Keys.D0;
            TextViewMenuZoomRestore.Size = new Size(222, 22);
            TextViewMenuZoomRestore.Text = "&Restore Default";
            // 
            // TextViewMenuWordWrap
            // 
            TextViewMenuWordWrap.Name = "TextViewMenuWordWrap";
            TextViewMenuWordWrap.Size = new Size(158, 22);
            TextViewMenuWordWrap.Text = "&Word Wrap";
            // 
            // TextViewMenuShowStatus
            // 
            TextViewMenuShowStatus.Image = Properties.Resources.StatusBarDeploy8;
            TextViewMenuShowStatus.Name = "TextViewMenuShowStatus";
            TextViewMenuShowStatus.Size = new Size(158, 22);
            TextViewMenuShowStatus.Text = "Show Status Bar";
            // 
            // TextMainToolbar
            // 
            TextMainToolbar.Items.AddRange(new ToolStripItem[] { UndoButton, UndoSeperator, CutButton, CopyButton, PasteButton, DeleteButton, ClipboardSeperator, FindButton, InsertDateButton, FontSeperator, ToolbarFontLabel, FontList, FontSizeList });
            TextMainToolbar.Location = new Point(0, 0);
            TextMainToolbar.Name = "TextMainToolbar";
            TextMainToolbar.RenderMode = ToolStripRenderMode.Professional;
            TextMainToolbar.Size = new Size(1040, 25);
            TextMainToolbar.TabIndex = 1;
            TextMainToolbar.VisualStylesMode = VisualStylesMode.Latest;
            // 
            // UndoButton
            // 
            UndoButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            UndoButton.Image = Properties.Resources.Undo;
            UndoButton.ImageTransparentColor = Color.Magenta;
            UndoButton.Name = "UndoButton";
            UndoButton.Size = new Size(23, 22);
            UndoButton.ToolTipText = "Undo the last action.";
            // 
            // UndoSeperator
            // 
            UndoSeperator.Name = "UndoSeperator";
            UndoSeperator.Size = new Size(6, 25);
            // 
            // CutButton
            // 
            CutButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            CutButton.Image = Properties.Resources.Cut;
            CutButton.ImageTransparentColor = Color.Magenta;
            CutButton.Name = "CutButton";
            CutButton.Size = new Size(23, 22);
            CutButton.ToolTipText = "Cut";
            // 
            // CopyButton
            // 
            CopyButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            CopyButton.Image = Properties.Resources.Copy;
            CopyButton.ImageTransparentColor = Color.Magenta;
            CopyButton.Name = "CopyButton";
            CopyButton.Size = new Size(23, 22);
            CopyButton.TextImageRelation = TextImageRelation.TextBeforeImage;
            CopyButton.ToolTipText = "Copy";
            // 
            // PasteButton
            // 
            PasteButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            PasteButton.Image = Properties.Resources.Paste;
            PasteButton.ImageTransparentColor = Color.Magenta;
            PasteButton.Name = "PasteButton";
            PasteButton.Size = new Size(23, 22);
            PasteButton.ToolTipText = "Paste";
            // 
            // DeleteButton
            // 
            DeleteButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            DeleteButton.Image = Properties.Resources.DeleteDocument;
            DeleteButton.ImageTransparentColor = Color.Magenta;
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(23, 22);
            DeleteButton.ToolTipText = "Delete";
            // 
            // ClipboardSeperator
            // 
            ClipboardSeperator.Name = "ClipboardSeperator";
            ClipboardSeperator.Size = new Size(6, 25);
            // 
            // FindButton
            // 
            FindButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            FindButton.Image = Properties.Resources.FindInFile;
            FindButton.ImageTransparentColor = Color.Magenta;
            FindButton.Name = "FindButton";
            FindButton.Size = new Size(23, 22);
            FindButton.ToolTipText = "Find Text";
            // 
            // InsertDateButton
            // 
            InsertDateButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            InsertDateButton.Image = Properties.Resources.DateTimePicker;
            InsertDateButton.ImageTransparentColor = Color.Magenta;
            InsertDateButton.Name = "InsertDateButton";
            InsertDateButton.Size = new Size(23, 22);
            InsertDateButton.ToolTipText = "Insert Date";
            // 
            // FontSeperator
            // 
            FontSeperator.Name = "FontSeperator";
            FontSeperator.Size = new Size(6, 25);
            // 
            // ToolbarFontLabel
            // 
            ToolbarFontLabel.Image = Properties.Resources.Font;
            ToolbarFontLabel.Name = "ToolbarFontLabel";
            ToolbarFontLabel.Size = new Size(16, 22);
            // 
            // FontList
            // 
            FontList.AutoCompleteMode = AutoCompleteMode.Suggest;
            FontList.AutoSize = false;
            FontList.FlatStyle = FlatStyle.Standard;
            FontList.Name = "FontList";
            FontList.Size = new Size(160, 23);
            FontList.ToolTipText = "Select the font to use in the editor.";
            // 
            // FontSizeList
            // 
            FontSizeList.AutoSize = false;
            FontSizeList.FlatStyle = FlatStyle.Standard;
            FontSizeList.Margin = new Padding(5, 0, 1, 0);
            FontSizeList.Name = "FontSizeList";
            FontSizeList.Size = new Size(90, 23);
            FontSizeList.ToolTipText = "Select the size of the font.";
            // 
            // TextStatus
            // 
            TextStatus.AutoSize = false;
            TextStatus.Items.AddRange(new ToolStripItem[] { StatusCoordinatesLabel, StatusLengthLabel, StatusZoomLabel, StatusEncodingLabel, StatusZoomInLabel, StatusZoomOutLabel });
            TextStatus.Location = new Point(0, 716);
            TextStatus.Name = "TextStatus";
            TextStatus.Size = new Size(1040, 22);
            TextStatus.TabIndex = 2;
            TextStatus.Text = "statusStrip1";
            // 
            // StatusCoordinatesLabel
            // 
            StatusCoordinatesLabel.Name = "StatusCoordinatesLabel";
            StatusCoordinatesLabel.Size = new Size(22, 17);
            StatusCoordinatesLabel.Text = "1,1";
            StatusCoordinatesLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // StatusLengthLabel
            // 
            StatusLengthLabel.Margin = new Padding(5, 3, 0, 2);
            StatusLengthLabel.MergeAction = MergeAction.Insert;
            StatusLengthLabel.Name = "StatusLengthLabel";
            StatusLengthLabel.Padding = new Padding(5, 0, 0, 0);
            StatusLengthLabel.Size = new Size(731, 17);
            StatusLengthLabel.Spring = true;
            StatusLengthLabel.Text = "0 characters";
            StatusLengthLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // StatusZoomLabel
            // 
            StatusZoomLabel.AutoSize = false;
            StatusZoomLabel.Name = "StatusZoomLabel";
            StatusZoomLabel.Size = new Size(100, 17);
            StatusZoomLabel.Text = "100%";
            // 
            // StatusEncodingLabel
            // 
            StatusEncodingLabel.AutoSize = false;
            StatusEncodingLabel.Name = "StatusEncodingLabel";
            StatusEncodingLabel.Size = new Size(100, 17);
            StatusEncodingLabel.Text = "UTF-8";
            // 
            // StatusZoomInLabel
            // 
            StatusZoomInLabel.Alignment = ToolStripItemAlignment.Right;
            StatusZoomInLabel.DisplayStyle = ToolStripItemDisplayStyle.Image;
            StatusZoomInLabel.Image = (Image)resources.GetObject("StatusZoomInLabel.Image");
            StatusZoomInLabel.ImageTransparentColor = Color.Magenta;
            StatusZoomInLabel.Name = "StatusZoomInLabel";
            StatusZoomInLabel.Size = new Size(32, 20);
            StatusZoomInLabel.Text = "toolStripSplitButton1";
            // 
            // StatusZoomOutLabel
            // 
            StatusZoomOutLabel.Alignment = ToolStripItemAlignment.Right;
            StatusZoomOutLabel.DisplayStyle = ToolStripItemDisplayStyle.Image;
            StatusZoomOutLabel.Image = (Image)resources.GetObject("StatusZoomOutLabel.Image");
            StatusZoomOutLabel.ImageTransparentColor = Color.Magenta;
            StatusZoomOutLabel.Name = "StatusZoomOutLabel";
            StatusZoomOutLabel.Size = new Size(32, 20);
            StatusZoomOutLabel.Text = "toolStripSplitButton2";
            // 
            // MainText
            // 
            MainText.BorderStyle = BorderStyle.None;
            MainText.Dock = DockStyle.Fill;
            MainText.HideSelection = false;
            MainText.Location = new Point(0, 25);
            MainText.Multiline = true;
            MainText.Name = "MainText";
            MainText.Padding = new Padding(5, 5, 5, 0);
            MainText.ScrollBars = ScrollBars.Both;
            MainText.Size = new Size(1040, 691);
            MainText.TabIndex = 3;
            MainText.VisualStylesMode = VisualStylesMode.Latest;
            // 
            // TextDocumentDialog
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1040, 738);
            Controls.Add(MainText);
            Controls.Add(TextStatus);
            Controls.Add(TextMainToolbar);
            Controls.Add(TextMainMenu);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormRevealMode = FormRevealMode.Deferred;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = TextMainMenu;
            Name = "TextDocumentDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Text Document";
            VisualStylesMode = VisualStylesMode.Latest;
            TextMainMenu.ResumeLayout(false);
            TextMainMenu.PerformLayout();
            TextMainToolbar.ResumeLayout(false);
            TextMainToolbar.PerformLayout();
            TextStatus.ResumeLayout(false);
            TextStatus.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip TextMainMenu;
        /// <summary>Gets or sets the main toolbar for text-document commands.</summary>
        public ToolStrip TextMainToolbar;
        private StatusStrip TextStatus;
        private ToolStripMenuItem TextEditMenu;
        private ToolStripMenuItem TextEditMenuUndo;
        private ToolStripSeparator TextEditMenuUndoDiv;
        private ToolStripMenuItem TextEditMenuCut;
        private ToolStripMenuItem TextEditMenuCopy;
        private ToolStripMenuItem TextEditMenuPaste;
        private ToolStripMenuItem TextEditMenuDelete;
        private ToolStripSeparator TextEditMenuClipboardDiv;
        private ToolStripMenuItem TextEditMenuFind;
        private ToolStripMenuItem TextEditMenuFindNext;
        private ToolStripMenuItem TextEditMenuFindPrevious;
        private ToolStripMenuItem TextEditMenuReplace;
        private ToolStripSeparator TextEditMenuSearchDiv;
        private ToolStripMenuItem TextEditMenuGoTo;
        private ToolStripMenuItem TextEditMenuInsertDate;
        private ToolStripSeparator TextEditMenuFontDiv;
        private ToolStripMenuItem TextEditMenuFont;
        private ToolStripMenuItem TextViewMenu;
        private ToolStripMenuItem TextViewMenuZoom;
        private ToolStripMenuItem TextViewMenuWordWrap;
        private ToolStripMenuItem TextViewMenuShowStatus;
        private ToolStripMenuItem TextViewMenuZoomIn;
        private ToolStripMenuItem TextViewMenuZoomOut;
        private ToolStripMenuItem TextViewMenuZoomRestore;
        private ToolStripStatusLabel StatusCoordinatesLabel;
        private ToolStripStatusLabel StatusLengthLabel;
        private ToolStripStatusLabel StatusZoomLabel;
        private ToolStripStatusLabel StatusEncodingLabel;
        private ToolStripSplitButton StatusZoomInLabel;
        private ToolStripSplitButton StatusZoomOutLabel;
        private ToolStripButton UndoButton;
        private ToolStripSeparator UndoSeperator;
        private ToolStripButton CutButton;
        private ToolStripButton CopyButton;
        private ToolStripButton PasteButton;
        private ToolStripButton DeleteButton;
        private ToolStripSeparator ClipboardSeperator;
        private ToolStripButton FindButton;
        private ToolStripButton InsertDateButton;
        private TextBox MainText;
        private ToolStripComboBox FontList;
        private ToolStripComboBox FontSizeList;
        private ToolStripSeparator FontSeperator;
        private ToolStripLabel ToolbarFontLabel;
    }
}