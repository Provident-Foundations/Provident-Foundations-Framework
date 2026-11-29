using Provident.Foundations.IO;
using System.ComponentModel;
using System.Drawing.Text;

namespace Provident.Foundations.Demo.UI
{
    /// <summary>
    /// Provides a dialog for editing a text file.
    /// </summary>
    public partial class TextDocumentDialog : Form
    {
        #region Private Member Declarations
        /// <summary>
        /// The has been saved flag.
        /// </summary>
        private bool _saved;

        /// <summary>
        /// The path and name of the file.
        /// </summary>
        private string? _fileName;

        /// <summary>
        /// The list of fonts to select from.
        /// </summary>
        private InstalledFontCollection? _fontList;

        /// <summary>
        /// The last value that was searched for.
        /// </summary>
        private string? _lastSearch;
        #endregion

        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="TextDocumentDialog"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public TextDocumentDialog()
        {
            InitializeComponent();
            _fontList = new InstalledFontCollection();
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed && disposing)
            {
                _fontList?.Dispose();
                components?.Dispose();
            }

            _fontList = null;
            components = null;
            _fileName = null;
            _lastSearch = null;
            base.Dispose(disposing);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets the path and name of the text file.
        /// </summary>
        /// <value>
        /// A string containing the path and name of the text file, or <b>null</b> if not specified.
        /// </value>
        [Browsable(false),
            DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? FileName
        {
            get => _fileName;
            set
            {
                _fileName = value;
                SetDialogText();
            }
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Raises the <see cref="Form.Load"/> event.
        /// </summary>
        /// <param name="e">
        /// A <see cref="EventArgs"/> instance containing the event data.
        /// </param>
        protected override void OnLoad(EventArgs e)
        {
            AssignEventHandlers();
            LoadFontList();
            base.OnLoad(e);
            SetState();
        }
        /// <summary>
        /// Raises the <see cref="Form.OnFormClosing"/>
        /// </summary>
        /// <param name="e">
        /// A <see cref="FormClosingEventArgs"/> instance containing the event data.
        /// </param>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            bool canClose = DetermineIfCanClose();
            if(!canClose)
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        /// <summary>
        /// Raises the <see cref="Form.FormClosed"/> event.
        /// </summary>
        /// <param name="e">
        /// A <see cref="FormClosedEventArgs"/> instance containing the event data.
        /// </param>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            RemoveEventHandlers();
            base.OnFormClosed(e);
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Loads the specified file into the dialog.
        /// </summary>
        /// <param name="fileName">
        /// A string containing the fully-qulified path and name of the file to load.
        /// </param>
        public void LoadFile(string fileName)
        {
            if (SafeIO.FileExists(fileName))
            {
                string? data = SafeIO.ReadTextFromFile(fileName, true);
                MainText.Text = data;
                _fileName = fileName;
                SetDialogText();
                _saved = true;
            }
            SetState();
        }

        /// <summary>
        /// Writes the document text to its file using exclusive access.
        /// </summary>
        /// <returns>
        /// A value indicating whether the document was saved.
        /// </returns>
        public bool Save()
        {
            if (!_saved)
            {
                if (!string.IsNullOrEmpty(_fileName))
                {
                    FileStream? stream = SafeIO.OpenFileForExclusiveWrite(_fileName);
                    if (stream is not null)
                    {
                        StreamWriter writer = new StreamWriter(stream);
                        writer.Write(MainText.Text);
                        writer.Flush();
                        stream.Dispose();
                        _saved = true;
                    }
                }
            }
            return _saved;
        }

        /// <summary>
        /// Prompts the user to select a file name to save the document to, and then
        /// saves the file.
        /// </summary>
        /// <returns>
        /// A value indicating whether the document was saved.
        /// </returns>
        public bool SaveAs()
        {
            string? fileName = SelectFileToSave();
            if (fileName is not null)
            {
                _fileName = fileName;
                Save();
            }
            return _saved;
        }
        #endregion

        #region Private Form State Methods / Functions
        /// <summary>
        /// Creates and assigns the event handlers for the controls on the dialog.
        /// </summary>
        private void AssignEventHandlers()
        {
            // The main text box.
            MainText.KeyUp += HandleGenericChangeEvent;
            MainText.MouseUp += HandleGenericChangeEvent;
            MainText.TextChanged += HandleGenericChangeEvent;
            MainText.ChangeUICues += HandleGenericChangeEvent;
            MainText.Invalidated += HandleGenericChangeEvent;    

            // Font Selection.
            FontList.SelectedIndexChanged += HandleFontSpecChanged;
            FontSizeList.SelectedIndexChanged += HandleFontSpecChanged;
        }

        /// <summary>
        /// Removes the event handlers for the controls on the dialog.
        /// </summary>
        private void RemoveEventHandlers()
        {
            // The main text box.
            MainText.KeyUp -= HandleGenericChangeEvent;
            MainText.MouseUp -= HandleGenericChangeEvent;
            MainText.TextChanged -= HandleGenericChangeEvent;
            MainText.ChangeUICues -= HandleGenericChangeEvent;
            MainText.Invalidated -= HandleGenericChangeEvent;

            // Font Selection.
            FontList.SelectedIndexChanged -= HandleFontSpecChanged;
            FontSizeList.SelectedIndexChanged -= HandleFontSpecChanged;
        }

        /// <summary>
        /// Sets the display state of the dialog based on the current state.
        /// </summary>
        private void SetState()
        {
            bool canUndo = MainText.CanUndo;
            bool hasSelection = MainText.SelectionLength > 0;
            bool canPaste = Clipboard.ContainsText();
            bool canSearch = MainText.Text.Length > 0;

            UndoButton.Enabled = canUndo;
            TextEditMenuUndo.Enabled = canUndo;

            TextEditMenuCut.Enabled = hasSelection;
            TextEditMenuPaste.Enabled = canPaste;
            TextEditMenuCopy.Enabled = hasSelection;
            TextEditMenuDelete.Enabled =hasSelection;

            TextEditMenuFind.Enabled = canSearch;

            int cursorPos = MainText.SelectionStart;
            int lineNumber = MainText.GetLineFromCharIndex(cursorPos);
            int stIndex = MainText.GetFirstCharIndexFromLine(lineNumber);
            int xIndex = cursorPos - stIndex;

            this.StatusCoordinatesLabel.Text = xIndex + ", " + lineNumber;
            StatusLengthLabel.Text = $"{MainText.Text.Length} character(s)";
        }
        #endregion

        #region Private Event Handlers
        /// <summary>
        /// Handles the event when one of several change events occur for the main text box.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HandleGenericChangeEvent(object? sender, EventArgs e)
        {
            _saved = false;
            SetState();
        }

        /// <summary>
        /// Handles the event when the user selects a new font or font size.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HandleFontSpecChanged(object? sender, EventArgs e)
        {
            if (FontList.SelectedIndex > -1 && FontSizeList.SelectedIndex > -1)
            {
                string fontName = FontList.SelectedItem.ToString() ?? "Arial";
                float fontSize = float.Parse(FontSizeList.SelectedItem.ToString() ?? "12");
                MainText.Font = new Font(fontName, fontSize);
            }
        }
        #endregion

        #region Private Methods / Functions
        /// <summary>
        /// Sets the text on the dialog.
        /// </summary>
        private void SetDialogText()
        {
            if(string.IsNullOrEmpty(_fileName))
            {
                Text = "[Untitled]";
            }
            else
            {
                Graphics g = this.CreateGraphics();
                SizeF s = g.MeasureString(_fileName, Font);
                string path = Path.GetDirectoryName(_fileName);
                string file = Path.GetFileName(_fileName);
                if (s.Width > Width - 40)
                {
                    Text = path + "\\" + file;
                }
                else
                {
                    Text = path.Substring(0, 5)+ "..." + path.Substring(path.Length - 5) + "\\" + file;
                }
                g.Dispose();
            }
            Invalidate();
        }

        /// <summary>
        /// Loads the list of fonts to be displayed.
        /// </summary>
        private void LoadFontList()
        {
            FontList.Items.Clear();
            foreach(var font in _fontList.Families)
            {
                FontList.Items.Add(font.Name);
            }

            int index = FontList.Items.IndexOf(MainText.Font.FontFamily.Name);
            if (index > -1)
            {
                FontList.SelectedIndex = index;
            }
            FontSizeList.Items.Clear();
            for(int count = 6; count < 102; count++)
            {
                FontSizeList.Items.Add(count.ToString());
            }
            index = FontSizeList.Items.IndexOf(MainText.Font.Size.ToString());
            if (index > -1)
            {
                FontSizeList.SelectedIndex = index;
            }
        }

        private bool DetermineIfCanClose()
        {
            bool canClose = true;
            if (!_saved)
            {
                DialogResult result = 
                MessageBox.Show("There are changes that have not been saved.  Save these changes?",
                    "Unsaved Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (_fileName is null)
                    {
                        SaveAs();
                        canClose = _saved;
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    canClose = false;
                }
            }
            return canClose;
        }

        private string? SelectFileToSave()
        {
            string? fileName = null;

            SaveFileDialog dialog = new SaveFileDialog
            {
                AddExtension = true,
                AddToRecent = true,
                CheckPathExists = true,
                CheckWriteAccess = true,
                AutoUpgradeEnabled = true,
                DefaultExt = "txt",
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                Title = "Save Text File As",
                SupportMultiDottedExtensions = true,
                OverwritePrompt = true
            };

            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                fileName = dialog.FileName;
            }
            dialog.Dispose();
            return fileName;
        }
        #endregion
    }
}
