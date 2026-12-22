using Provident.Foundations.IO;
using System.ComponentModel;
using System.Runtime.Versioning;

namespace Provident.Foundations.Demo.UI
{
    /// <summary>
    /// Provides a dialog for editing a text file.
    /// </summary>
    [SupportedOSPlatform("windows")]
    public partial class TextDocumentDialog : Form
    {
        #region Public Events
        /// <summary>
        /// Occurs when the window is maximized.
        /// </summary>
        public event EventHandler? WindowMaximized;

        /// <summary>
        /// Occurs when the window is minimized or set to normal state.
        /// </summary>
        public event EventHandler? WindowNotMaximized;

        #endregion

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
        /// The last value that was searched for and search options.
        /// </summary>
        private string? _lastSearch;
        private bool _lastSearchDown = true;
        private bool _lastMatchCase;
        private int _lastSearchIndex;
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
            Text = "[Untitled]";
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

        /// <summary>
        /// Raises the <see cref="Control.SizeChanged"/> event.
        /// </summary>
        /// <param name="e">
        /// An <see cref="EventArgs"/> event arguments instance containing the event data.
        /// </param>
        protected override void OnSizeChanged(EventArgs e)
        {
            SuspendLayout();
            MainText.TextChanged -= HandleGenericChangeEvent;
            base.OnSizeChanged(e);
            if (WindowState == FormWindowState.Maximized)
            {
                WindowMaximized?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                WindowNotMaximized?.Invoke(this, EventArgs.Empty);
            }
            MainText.TextChanged += HandleGenericChangeEvent;
            SetState();
            ResumeLayout();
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
            SetPreloadState();
            if (SafeIO.FileExists(fileName))
            {
                
                string data;
                try
                {
                    data = File.ReadAllText(fileName);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    MessageBox.Show(ex.Message, "Unable to Open File",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetPostloadState();
                    SetState();
                    return;
                }
                MainText.TextChanged -= HandleGenericChangeEvent;

                MainText.Text = data;
                _fileName = fileName;
                SetDialogText();
                MainText.TextChanged += HandleGenericChangeEvent;
                _saved = true;
            }
            SetPostloadState();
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
                else
                {
                    return SaveAs();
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
            string? fileName = CommonDialogProvider.ShowSaveTextFileAsDialog();
            if (fileName is not null)
            {
                _fileName = fileName;
                _saved = false;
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
            MainText.KeyPress += HandleGenericChangeEvent;
            MainText.TextChanged += HandleGenericChangeEvent;
            MainText.ChangeUICues += HandleGenericNoTextChangeEvent;
            MainText.Invalidated += HandleGenericNoTextChangeEvent;    

            // Font Selection.
            FontList.SelectedIndexChanged += HandleFontSpecChanged;
            FontSizeList.SelectedIndexChanged += HandleFontSpecChanged;

            // Find Text Menu Items / Buttons
            TextEditMenuFind.Click += HandleFindButtonClick;
            FindButton.Click += HandleFindButtonClick;
            UndoButton.Click += HandleUndoClick;
            CopyButton.Click += HandleCopyClick;
            CutButton.Click += HandleCutClick;
            PasteButton.Click += HandlePasteClick;

        }

        /// <summary>
        /// Removes the event handlers for the controls on the dialog.
        /// </summary>
        private void RemoveEventHandlers()
        {
            // The main text box.
            MainText.KeyPress -= HandleGenericChangeEvent;
            MainText.TextChanged -= HandleGenericChangeEvent;
            MainText.ChangeUICues -= HandleGenericNoTextChangeEvent;
            MainText.Invalidated -= HandleGenericNoTextChangeEvent;

            // Font Selection.
            FontList.SelectedIndexChanged -= HandleFontSpecChanged;
            FontSizeList.SelectedIndexChanged -= HandleFontSpecChanged;

            // Find Text Menu Items / Buttons
            TextEditMenuFind.Click -= HandleFindButtonClick;
            FindButton.Click -= HandleFindButtonClick;
            UndoButton.Click -= HandleUndoClick;
            CopyButton.Click -= HandleCopyClick;
            CutButton.Click -= HandleCutClick;
            PasteButton.Click -= HandlePasteClick;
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
            TextEditMenuDelete.Enabled = hasSelection;
            TextEditMenuFind.Enabled = canSearch;

            CutButton.Enabled = hasSelection;
            CopyButton.Enabled = hasSelection;
            PasteButton.Enabled = canPaste;
            DeleteButton.Enabled = hasSelection;
            FindButton.Enabled = canSearch;

            UpdateDocumentStatDisplay();

            bool showBars = WindowState != FormWindowState.Maximized;
            TextMainToolbar.Visible = showBars;
            TextMainMenu.Visible = showBars;
            TextStatus.Visible = showBars;
        }

        /// <summary>
        /// Sets the state of the dialog when busy.
        /// </summary>
        private void SetPreloadState()
        {
            Cursor = Cursors.WaitCursor;
            TextMainMenu.Enabled = false;
            TextMainToolbar.Enabled = false;
            MainText.Enabled = false;
            Application.DoEvents();
            SuspendLayout();
        }

        /// <summary>
        /// Sets the state of the dialog when idle.
        /// </summary>
        private void SetPostloadState()
        {
            Cursor = Cursors.Default;
            TextMainMenu.Enabled = true;
            TextMainToolbar.Enabled = true;
            MainText.Enabled = true;
            ResumeLayout();
        }
        #endregion

        #region Private Event Handlers
        /// <summary>
        /// Handles the event when one of several change events occur for the main text box.
        /// </summary>
        /// <param name="sender">
        /// The object raising the event.
        /// </param>
        /// <param name="e">
        /// An <see cref="EventArgs"/> event arguments instance containing the event data.
        /// </param>
        private void HandleGenericChangeEvent(object? sender, EventArgs e)
        {
            _saved = false;
            SetState();
        }

        /// <summary>
        /// Handles the event when one of several change events occur for the main text box without changing
        /// the "is saved" flag.
        /// </summary>
        /// <param name="sender">
        /// The object raising the event.
        /// </param>
        /// <param name="e">
        /// An <see cref="EventArgs"/> event arguments instance containing the event data.
        /// </param>
        private void HandleGenericNoTextChangeEvent(object? sender, EventArgs e)
        {
            SetState();
        }

        /// <summary>
        /// Handles the event when the user selects a new font or font size.
        /// </summary>
        /// <param name="sender">
        /// The object raising the event.
        /// </param>
        /// <param name="e">
        /// An <see cref="EventArgs"/> event arguments instance containing the event data.
        /// </param>
        private void HandleFontSpecChanged(object? sender, EventArgs e)
        {
            if (FontList.SelectedItem is not null && FontList.SelectedIndex > -1)
            {
                float fontSize = 12;
                string fontName = FontList.SelectedItem.ToString() ?? "Arial";
                if (FontSizeList.SelectedIndex > -1 && FontSizeList.SelectedItem is not null)
                {
                    fontSize = float.Parse(FontSizeList.SelectedItem.ToString() ?? "12");
                }

                // Create and assign the new font.
                MainText.Font = new Font(fontName, fontSize);
            }
        }

        /// <summary>
        /// Handles the event when the Find button or menu item is clicked.
        /// </summary>
        /// <param name="sender">
        /// The object raising the event.
        /// </param>
        /// <param name="e">
        /// An <see cref="EventArgs"/> event arguments instance containing the event data.
        /// </param>
        private void HandleFindButtonClick(object? sender, EventArgs e)
        {
            SetPreloadState();
            FindTextDialog dialog = new FindTextDialog();
            dialog.SearchValue = _lastSearch ?? string.Empty;
            dialog.SearchDown = _lastSearchDown;
            dialog.MatchCase = _lastMatchCase;
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                _lastSearch = dialog.SearchValue;
                _lastSearchDown = dialog.SearchDown;
                _lastMatchCase = dialog.MatchCase;

                FindText();
            }
            SetPostloadState();
            SetState();
        }

        /// <summary>
        /// Handles the event when the Undo button or menu item is clicked.
        /// </summary>
        /// <param name="sender">
        /// The object raising the event.
        /// </param>
        /// <param name="e">
        /// An <see cref="EventArgs"/> event arguments instance containing the event data.
        /// </param>
        private void HandleUndoClick(object? sender, EventArgs e)
        {
            if (MainText.CanUndo)
            {
                SetPreloadState();
                MainText.Undo();
                SetPostloadState();
            }
        }

        /// <summary>
        /// Handles the event when the Cut button or menu item is clicked.
        /// </summary>
        /// <param name="sender">
        /// The object raising the event.
        /// </param>
        /// <param name="e">
        /// An <see cref="EventArgs"/> event arguments instance containing the event data.
        /// </param>
        private void HandleCutClick(object? sender, EventArgs e)
        {
            if (MainText.SelectionLength > 0)
            {
                SetPreloadState();
                MainText.Cut();
                SetPostloadState();
            }
        }

        /// <summary>
        /// Handles the event when the Copy button or menu item is clicked.
        /// </summary>
        /// <param name="sender">
        /// The object raising the event.
        /// </param>
        /// <param name="e">
        /// An <see cref="EventArgs"/> event arguments instance containing the event data.
        /// </param>
        private void HandleCopyClick(object? sender, EventArgs e)
        {
            if (MainText.SelectionLength > 0)
            {
                SetPreloadState();
                MainText.Copy();
                SetPostloadState();
            }

        }

        /// <summary>
        /// Handles the event when the Paste button or menu item is clicked.
        /// </summary>
        /// <param name="sender">
        /// The object raising the event.
        /// </param>
        /// <param name="e">
        /// An <see cref="EventArgs"/> event arguments instance containing the event data.
        /// </param>
        private void HandlePasteClick(object? sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                SetPreloadState();
                MainText.Paste();
                SetPostloadState();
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
                float width = CalculateTitleSize();
                if (width <= Width - 40)
                {
                    // Display complete file name.
                    Text = _fileName;
                }
                else
                {
                    Text = GetTruncatedTitleText();
                }
            }
            Invalidate();
        }

        /// <summary>
        /// Loads the list of fonts to be displayed.
        /// </summary>
        private void LoadFontList()
        {
            FontList.Items.Clear();
            FontList.BeginUpdate();
            FontSizeList.BeginUpdate();
            foreach(var font in ApplicationFontCache.Fonts)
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
            FontList.EndUpdate();
            FontSizeList.EndUpdate();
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
                    canClose = _fileName is null ? SaveAs() : Save();
                }
                else if (result == DialogResult.Cancel)
                {
                    canClose = false;
                }
            }
            return canClose;
        }
        private void UpdateDocumentStatDisplay()
        {
            int cursorPos = MainText.SelectionStart;
            int lineNumber = MainText.GetLineFromCharIndex(cursorPos);
            int stIndex = MainText.GetFirstCharIndexFromLine(lineNumber);
            int xIndex = cursorPos - stIndex;

            StatusCoordinatesLabel.Text = xIndex + ", " + lineNumber;
            StatusLengthLabel.Text = $"{MainText.Text.Length} character(s)";
        }

        /// <summary>
        /// Calculates the width of displaying the file name.
        /// </summary>
        /// <returns>
        /// The width of the rendered text, in pixels.
        /// </returns>
        private float CalculateTitleSize()
        {
            float width = 0;
            // Measure the size of the title text displaying the full file name.
            try
            {
                using Graphics g = this.CreateGraphics();
                SizeF textSize = g.MeasureString(_fileName, Font);
                width = textSize.Width;
            }
            catch
            {

            }
            return width;
        }

        /// <summary>
        /// Gets the truncated title text to be displayed.
        /// </summary>
        /// <returns>
        /// A string containing the text to display as the window title.
        /// </returns>
        private string GetTruncatedTitleText()
        {
            string windowText = _fileName ?? "[Untitled]";

            // Seperate the path and file values.
            string? path = Path.GetDirectoryName(_fileName);
            string? file = Path.GetFileName(_fileName);

            if (path is not null && file is not null)
            {
                int pathSub = 5;
                if (path.Length < 5)
                    pathSub = path.Length - 1;

                windowText = path.Substring(0, pathSub) + "..." + 
                             path.Substring(path.Length - pathSub) + "\\" + file;
            }

            return windowText;
        }

        /// <summary>
        /// Performs the search for the text.
        /// </summary>
        private void FindText()
        {
            int currentIndex = MainText.SelectionStart;
            if ((_lastSearchDown && currentIndex >= MainText.Text.Length) ||
                (!_lastSearchDown && currentIndex == 0))
            {
                MessageBox.Show("There are no more results past this point.", "Text Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (_lastSearchDown)
            {
                if (_lastMatchCase)
                {
                    _lastSearchIndex = MainText.Text.IndexOf(_lastSearch ?? string.Empty, currentIndex + 1);

                }
                else
                {
                    _lastSearchIndex = MainText.Text.IndexOf(_lastSearch ?? string.Empty, currentIndex + 1, StringComparison.OrdinalIgnoreCase);
                }
            }
            else
            {
                if (_lastMatchCase)
                {
                    _lastSearchIndex = MainText.Text.LastIndexOf(_lastSearch ?? string.Empty, currentIndex - 1);
                }
                else
                {
                    _lastSearchIndex = MainText.Text.LastIndexOf(_lastSearch ?? string.Empty, currentIndex - 1, StringComparison.OrdinalIgnoreCase);
                }
            }
            if (_lastSearchIndex == -1)
            {
                MessageBox.Show("There are no more results past this point.", "Text Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                int len = _lastSearch?.Length ?? 0;
                MainText.SelectionStart = _lastSearchIndex + len;
                MainText.ScrollToCaret();
                MainText.SelectionStart = _lastSearchIndex;
                MainText.SelectionLength = _lastSearch?.Length ?? 0;
                MainText.ScrollToCaret();
                Invalidate();
            }
        }
        #endregion
    }
}
