using System.ComponentModel;

namespace Provident.Foundations.Demo.UI;

/// <summary>
/// Provides the dialog for finding text in a document.
/// </summary>
public partial class FindTextDialog : Form
{
    #region
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="FindTextDialog"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public FindTextDialog()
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
        base.Dispose(disposing);
    }
    #endregion

    #region Protected Method Overrides
    /// <summary>
    /// Raises the <see cref="Form.Load"/> event.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        AssignEventHandlers();
    }

    /// <summary>
    /// Raises the <see cref="Form.FormClosed"/> event.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        RemoveEventHandlers();
        base.OnFormClosed(e);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets a value indicating whether the search is case sensitive.
    /// </summary>
    /// <value>
    /// <b>true</b> if the search is case sensitive; otherwise, <b>false</b>.
    /// </value>
    [Browsable(false),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool MatchCase
    {
        get => MatchCaseCheck.Checked;
        set
        {
            MatchCaseCheck.Checked = value; 
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the search is down / forward.
    /// </summary>
    /// <value>
    /// <b>true</b> if the search is down / forward; otherwise, <b>false</b>.
    /// </value>
    [Browsable(false),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool SearchDown 
    {
        get => DownOption.Checked;
        set
        {
            UpOption.Checked = !value;
            DownOption.Checked = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the search value specified by the user.
    /// </summary>
    /// <value>
    /// A string containing the search text.
    /// </value>
    [Browsable(false),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string SearchValue
    {
        get => FindText.Text;
        set
        {
            FindText.Text = value; Invalidate();
        }
    }
    #endregion

    #region Form State Methods
    /// <summary>
    /// Creates and assigns the event handlers for the controls on the dialog.
    /// </summary>
    private void AssignEventHandlers()
    {
        FindNextButton.Click += HandleFileNextClicked;
        CloseButton.Click += HandleCloseClicked;

        FindText.TextChanged += HandleContentChanged;
    }

    /// <summary>
    /// Removes the event handlers for the controls on the dialog.
    /// </summary>
    private void RemoveEventHandlers()
    {
        FindNextButton.Click -= HandleFileNextClicked;
        CloseButton.Click -= HandleCloseClicked;

        FindText.TextChanged -= HandleContentChanged;
    }

    /// <summary>
    /// Sets the state of the dialog based on current conditions.
    /// </summary>
    private void SetState()
    {
        bool hasText = FindText.Text.Length > 0;

        FindNextButton.Enabled = hasText;

    }
    #endregion

    #region Private Event Handlers
    /// <summary>
    /// Handles the event when the Close button is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleCloseClicked(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    /// <summary>
    /// Handles the event when the Find Next button is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleFileNextClicked(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    /// <summary>
    /// Provides the generic event handler for when the form's content changes.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleContentChanged(object? sender, EventArgs e)
    {
        SetState();
    }
    #endregion

    #region
    #endregion

    #region
    #endregion

}
