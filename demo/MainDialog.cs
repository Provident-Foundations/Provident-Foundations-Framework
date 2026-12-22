using Provident.Foundations.IO.Mru;
using System.Runtime.Versioning;

namespace Provident.Foundations.Demo.UI;

/// <summary>
/// Provides the central dialog for the application.
/// </summary>
public partial class MainDialog : Form
{
    #region Private Member Declarations
    /// <summary>
    /// The most-recently-used file list provider.
    /// </summary>
    private MruFileProvider? _mruProvider;
    private ShowcaseDialog? _showcaseDialog;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="MainDialog"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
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
        OpenShowcase("Dashboard");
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

    /// <summary>
    /// Handles the event when an MDI child is activated.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMdiChildActivate(EventArgs e)
    {
        base.OnMdiChildActivate(e);
        var dialog = ActiveMdiChild as TextDocumentDialog;
        if (dialog is not null)
        {
            AddNewChildDialog(dialog);
        }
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

        // Tool bar
        CreateNewTextFileButton.Click += HandleCreateNewTextClicked;
        OpenTextFileButton.Click += HandleOpenTextClicked;
        SaveButton.Click += HandleSaveClicked;
        SaveAllButton.Click += HandleSaveAllClicked;

        var showcaseMenu = new ToolStripMenuItem("&Showcase");
        string[] showcasePages =
        [
            "Dashboard", "Components", "Theme Studio", "Forms & Validation", "Customers", "Work Orders",
            "Invoices", "Payments", "Reports", "Services", "Logging", "Diagnostics", "Data Explorer",
            "Architecture", "App Builder"
        ];
        foreach (string page in showcasePages)
        {
            var menuItem = new ToolStripMenuItem(page);
            menuItem.Click += (_, _) => OpenShowcase(page);
            showcaseMenu.DropDownItems.Add(menuItem);
        }
        MainMenu.Items.Add(showcaseMenu);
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

        // Tool bar
        CreateNewTextFileButton.Click -= HandleCreateNewTextClicked;
        OpenTextFileButton.Click -= HandleOpenTextClicked;
        SaveButton.Click -= HandleSaveClicked;
        SaveAllButton.Click -= HandleSaveAllClicked;
    }

    /// <summary>
    /// Sets the state of the controls based on the current conditions.
    /// </summary>
    private void SetDisplayState()
    {
        bool docsOpen = MdiChildren.OfType<TextDocumentDialog>().Any();

        FileMenuClosefile.Visible = docsOpen;
        FileMenuSave.Visible = docsOpen;
        FileMenuSaveAs.Visible = docsOpen;
        FileMenuDiv2.Visible = docsOpen;

        SaveButton.Enabled = docsOpen;
        SaveAllButton.Enabled = docsOpen;

    }

    /// <summary>
    /// Sets the current state of the dialog.
    /// </summary>
    private void SetState()
    {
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
    [SupportedOSPlatform("windows")]
    private void HandleCreateNewTextClicked(object? sender, EventArgs e)
    {
        SetPreloadState();
        TextDocumentDialog dialog = new TextDocumentDialog
        {
            MdiParent = this
        };
        dialog.Show();
        SetPostloadState();
        SetState();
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
        string? fileName = CommonDialogProvider.ShowOpenTextFileDialog();
        if (!string.IsNullOrEmpty(fileName))
        {
            TextDocumentDialog dialog = new TextDocumentDialog
            {
                MdiParent = this
            };
            dialog.Show();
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
        activeDialog?.Save();
        SetPostloadState();
        SetState();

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
        activeDialog?.SaveAs();
        SetPostloadState();
        SetState();
    }

    /// <summary>
    /// Handles the event when the File->Save All menu option is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleSaveAllClicked(object? sender, EventArgs e)
    {
        SetPreloadState();

        foreach(Form child in MdiChildren)
        {
            if (child is TextDocumentDialog dialog)
            {
                dialog.Save();
            }
        }
        SetPostloadState();
        SetState();
    }
    /// <summary>
    /// 
    /// Handles the event when the File->Exit menu option is clicked.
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
            SetState();
        }
        Close();
    }

    /// <summary>
    /// Handles the event when a child window is closed.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleMdiChildClosed(object? sender, EventArgs e)
    {
        SetPreloadState();

        var dialog = sender as TextDocumentDialog;
        if (dialog is not null)
        {
            ToolStripManager.RevertMerge(MainToolbar);
            dialog.FormClosed -= HandleMdiChildClosed;
            dialog.Dispose();
        }
        SetPostloadState();
        SetState();
    }

    /// <summary>
    /// Handles the event when a child window is maximized.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleMdiChildMaximized(object? sender, EventArgs e)
    {
        var dialog = sender as TextDocumentDialog;
        if (dialog is not null)
        {
            ToolStripManager.Merge(dialog.TextMainToolbar, this.MainToolbar);
        }
    }

    /// <summary>
    /// Handles the event when a child window is de-maximized.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleMdiChildNotMaximized(object? sender, EventArgs e)
    {
        var dialog = sender as TextDocumentDialog;
        if (dialog is not null)
        {
            ToolStripManager.RevertMerge(MainToolbar);
        }
    }
    #endregion

    #region Private Methods / Functions
    /// <summary>
    /// Determines if it is safe to close the main dialog.
    /// </summary>
    /// <returns></returns>
    private bool DetermineIfCanClose()
    {
        bool canClose = true;
        foreach (Form child in MdiChildren)
        {
            if (child is TextDocumentDialog dialog)
            {
                bool saved = dialog.Save();
                canClose = canClose && saved;
            }
        }
        return canClose;
    }
    private void TryCloseChildWindow(TextDocumentDialog dialog)
    {
        try
        {
            dialog.FormClosed -= HandleMdiChildClosed;
            dialog.WindowMaximized -= HandleMdiChildMaximized;
            dialog.WindowNotMaximized -= HandleMdiChildNotMaximized;
            dialog.Close();
        }
        catch
        {

        }
    }
    private void AddNewChildDialog(TextDocumentDialog dialog)
    {
        if (dialog is not null)
        {
            dialog.FormClosed -= HandleMdiChildClosed;
            dialog.WindowMaximized -= HandleMdiChildMaximized;
            dialog.WindowNotMaximized -= HandleMdiChildNotMaximized;
            dialog.FormClosed += HandleMdiChildClosed;
            dialog.WindowMaximized += HandleMdiChildMaximized;
            dialog.WindowNotMaximized += HandleMdiChildNotMaximized;
        }
    }

    private void OpenShowcase(string page)
    {
        if (_showcaseDialog is null || _showcaseDialog.IsDisposed)
        {
            _showcaseDialog = new ShowcaseDialog { MdiParent = this };
            _showcaseDialog.FormClosed += (_, _) => _showcaseDialog = null;
            _showcaseDialog.Show();
        }
        _showcaseDialog.NavigateTo(page);
        _showcaseDialog.Activate();
    }
    #endregion
}
