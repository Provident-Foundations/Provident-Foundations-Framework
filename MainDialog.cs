using Provident.Foundations.IO.Mru;

namespace Provident.Foundations.Demo.UI;

/// <summary>
/// Provides the central dialog for the application.
/// </summary>
public partial class MainDialog : Form
{
    /// <summary>
    /// The most-recently-used file list provider.
    /// </summary>
    private MruFileProvider? _mruProvider;

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="MainDialog"/> class.
    /// </summary>
    public MainDialog()
    {
        InitializeComponent();
        _mruProvider = new MruFileProvider();
    }

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (!IsDisposed && disposing)
        {
            _mruProvider?.Dispose();
            components?.Dispose();
        }

        _mruProvider = null;
        components = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Protected Method Overrides
    /// <summary>
    /// Raises the <see cref="Form.Load"/> event.
    /// </summary>
    /// <param name="e">
    /// An <see cref="EventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected override void OnLoad(EventArgs e)
    {
        AssignEventHandlers();
        SetState();
        base.OnLoad(e);
    }

    /// <summary>
    /// Raises the <see cref="Form.FormClosed"/> event.
    /// </summary>
    /// <param name="e">
    /// An <see cref="FormClosedEventArgs"/> event arguments instance containing the event data.
    /// </param>
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        RemoveEventHandlers();
        base.OnFormClosed(e);
    }
    #endregion

    #region Private Form State Methods / Functions
    /// <summary>
    /// Creates and assigns the event handlers for the controls on the dialog.
    /// </summary>
    private void AssignEventHandlers()
    {
        // File Menu
        FileMenuNewText.Click += HandleCreateNewTextClicked;
        FileMenuOpenText.Click += HandleOpenTextClicked;
        FileMenuClosefile.Click += HandleCloseFileClicked;
        FileMenuSave.Click += HandleSaveClicked;
        FileMenuSaveAs.Click += HandleSaveAsClicked;
        FileMenuExit.Click += HandleFileMenuExitClicked;

    }

    /// <summary>
    /// Removes the event handlers for the controls on the dialog.
    /// </summary>
    private void RemoveEventHandlers()
    {
        // File Menu
        FileMenuNewText.Click -= HandleCreateNewTextClicked;
        FileMenuOpenText.Click -= HandleOpenTextClicked;
        FileMenuClosefile.Click -= HandleCloseFileClicked;
        FileMenuSave.Click -= HandleSaveClicked;
        FileMenuSaveAs.Click -= HandleSaveAsClicked;
        FileMenuExit.Click -= HandleFileMenuExitClicked;
    }

    /// <summary>
    /// Sets the availability of the controls based on the user's security state.
    /// </summary>
    private void SetSecurityState()
    {

    }

    /// <summary>
    /// Sets the state of the controls based on the current conditions.
    /// </summary>
    private void SetDisplayState()
    {
        bool docsOpen = MdiChildren.Length > 0;

        FileMenuClosefile.Visible = docsOpen;
        FileMenuSave.Visible = docsOpen;
        FileMenuSaveAs.Visible = docsOpen;

    }

    /// <summary>
    /// Sets the current state of the dialog.
    /// </summary>
    private void SetState()
    {
        SetSecurityState();
        SetDisplayState();
    }

    /// <summary>
    /// Sets the state of the dialog when busy.
    /// </summary>
    private void SetPreloadState()
    {
        Cursor = Cursors.WaitCursor;
        MainMenu.Enabled = false;
        SuspendLayout();
        Application.DoEvents();
    }

    /// <summary>
    /// Sets the state of the dialog when idle.
    /// </summary>
    private void SetPostloadState()
    {
        Cursor = Cursors.Default;
        MainMenu.Enabled = true;
        ResumeLayout();
    }
    #endregion

    #region Private Event Handlers
    /// <summary>
    /// Handles the event when the File->New Text File menu option is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleCreateNewTextClicked(object? sender, EventArgs e)
    {
        SetPreloadState();
        TextDocumentDialog dialog = new TextDocumentDialog();
        dialog.MdiParent = this;
        dialog.Show();
        SetPostloadState();
    }
    /// <summary>
    /// Handles the event when the File->New Text File menu option is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleCloseFileClicked(object? sender, EventArgs e)
    {
        SetPreloadState();
        var activeWindow = ActiveMdiChild as TextDocumentDialog;
        if (activeWindow is not null)
        {
            TryCloseChildWindow(activeWindow);
        }
        SetPostloadState();
        SetState();
    }

    /// <summary>
    /// Handles the event when the File->New Text File menu option is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleOpenTextClicked(object? sender, EventArgs e)
    {
        SetPreloadState();
        string? fileName = SelectFileToOpen();
        if (!string.IsNullOrEmpty(fileName))
        {
            TextDocumentDialog dialog = new TextDocumentDialog();
            dialog.MdiParent = this;
            dialog.LoadFile(fileName);
            dialog.Show();
        }
        SetPostloadState();
        SetState();
    }
    /// <summary>
    /// Handles the event when the File->New Text File menu option is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleSaveClicked(object? sender, EventArgs e)
    {
        SetPreloadState();
        var activeDialog = ActiveMdiChild as TextDocumentDialog;
        if (activeDialog is not null)
        {
            activeDialog.Save();
        }
        SetPostloadState();

    }
    /// <summary>
    /// Handles the event when the File->New Text File menu option is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleSaveAsClicked(object? sender, EventArgs e)
    {
        SetPreloadState();
        var activeDialog = ActiveMdiChild as TextDocumentDialog;
        if (activeDialog is not null)
        {
            activeDialog.SaveAs();
        }
        SetPostloadState();
    }

    /// <summary>
    /// Handles the event when the File->New Text File menu option is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleFileMenuExitClicked(object? sender, EventArgs e)
    {
        SetPreloadState();
        bool canClose = DetermineIfCanClose();
        if (canClose)
        {
            SetPreloadState();
            Close();
        }
        else
        {
            SetPostloadState();
        }
    }
    #endregion

    #region Private Methods / Functions
    private string? SelectFileToOpen()
    {
        string? fileName = null;

        OpenFileDialog dialog = new OpenFileDialog
        {
            AddExtension = true,
            AddToRecent = true,
            CheckPathExists = true,
            AutoUpgradeEnabled = true,
            DefaultExt = "txt",
            Filter = "Text Files (*.txt)|*.txt|Markdown Files (*.md)|*.md|All Files (*.*)|*.*",
            Title = "Open Text File",
            SupportMultiDottedExtensions = true
        };

        DialogResult result = dialog.ShowDialog();
        if (result == DialogResult.OK)
        {
            fileName = dialog.FileName;
        }
        dialog.Dispose();
        return fileName;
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
    private bool DetermineIfCanClose()
    {
        bool canClose = true;
        foreach(TextDocumentDialog dialog in this.MdiChildren)
        {
            bool saved = dialog.Save();
            canClose = canClose && saved;
        }
        return canClose;
    }
    private void TryCloseChildWindow(TextDocumentDialog dialog)
    {
        dialog.Close();
    }
    #endregion
}
