using Provident.Foundations.WinForms.Controls.Inheritable;
using System.ComponentModel;

namespace Provident.Foundations.VisualStudio.Win32.UI.ErrorList;

/// <summary>
/// Provides a control that looks like the Visual Studio Error List window.
/// </summary>
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public partial class VisualStudioErrorListControl : ProvidentControlBase
{
    #region Public Events
    /// <summary>
    /// Occurs when the user double-clicks a row to go to a specific file.
    /// </summary>
    public event EventHandler<string>? OpenFileRequest;
    #endregion

    #region Private Member Declarations

    /// <summary>
    /// The list of results to be displayed.
    /// </summary>
    private List<ErrorEntry>? _entries;

    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="VisualStudioErrorListControl"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public VisualStudioErrorListControl()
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
            _entries?.Clear();
        }

        _entries = null;
        components = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets the reference to the list of results to be displayed.
    /// </summary>
    [Browsable(false),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public List<ErrorEntry> Results
    {
        get => _entries ?? new List<ErrorEntry>();
        set
        {
            _entries = value;
            RefreshResults();
            Invalidate();
        }
    }
    #endregion

    #region Protected Method Overrides
    /// <summary>
    /// Creates and assigns event handlers for the child controls.
    /// </summary>
    protected override void AssignEventHandlers()
    {
        ResultsGrid.CellDoubleClick += HandleCellDoubleClick;
        SeverityFilter.SelectedIndexChanged += HandleFilterChanged;
    }

    /// <summary>
    /// Removes the event handlers for the child controls.
    /// </summary>
    protected override void RemoveEventHandlers()
    {
        ResultsGrid.CellDoubleClick -= HandleCellDoubleClick;
        SeverityFilter.SelectedIndexChanged -= HandleFilterChanged;
    }

    /// <summary>
    /// Sets the control to a pre-load state, such as disabling controls and changing the cursor.
    /// </summary>
    protected override void SetPreLoadState()
    {
        Cursor = Cursors.WaitCursor;
        ResultsGrid.Enabled = false;
        SeverityFilter.Enabled = false;
        Application.DoEvents();
        SuspendLayout();
    }

    /// <summary>
    /// Sets the control to a post-load state, such as enabling controls and changing the cursor.
    /// </summary>
    protected override void SetPostLoadState()
    {
        Cursor = Cursors.Default;
        ResultsGrid.Enabled = true;
        SeverityFilter.Enabled = true;
        ResumeLayout();
    }

    /// <summary>
    /// Sets the display state of the control, such as enabling or disabling controls based on the current state.
    /// </summary>
    protected override void SetDisplayState()
    {
        base.SetDisplayState();
    }
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Rebuilds the Error List rows from the current validation result.
    /// </summary>
    public void RefreshResults()
    {
        // Do nothing if the object has been disposed.
        if (IsDisposed) return;

        ContinueInMainThread(() =>
        {
            // Clear the grid, and show an empty summary if the entries list is empty.
            ResultsGrid.Rows.Clear();
            if (_entries is null)
            {
                UpdateSummary(0, 0);
            }
            else
            {
                List<string> fileList = new List<string>();
                int diagnosticCount = 0;
                foreach (var entry in _entries)
                {
                    // Show or hide the entry based on the current filter.
                    if (IsSeverityVisible(entry.Severity))
                    {
                        if (entry.FileName is not null && !fileList.Contains(entry.FileName))
                        {
                            fileList.Add(entry.FileName);
                        }
                        AddRow(entry);
                        diagnosticCount++;
                    }
                }
                UpdateSummary(diagnosticCount, fileList.Count);
                fileList.Clear();
            }
        });
    }
    #endregion

    #region Event Methods
    /// <summary>
    /// Raises the <see cref="OpenFileRequest"/> event.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the name of the file.
    /// </param>
    private void OnOpenFileRequest(string? fileName)
    {
        ContinueInMainThread(() =>
        {
            OpenFileRequest?.Invoke(this, fileName ?? string.Empty);
        });
    }
    #endregion

    #region Private Event Handlers
    /// <summary>
    /// Handles the event when the user double-clicks in a grid cell.
    /// </summary>
    private void HandleCellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        SetPreLoadState();

        if (e.RowIndex >= 0)
        {
            var row = ResultsGrid.Rows[e.RowIndex];
            ErrorEntry entry = row.Tag as ErrorEntry;
            if (entry != null)
            {
                OnOpenFileRequest(entry.FileName);
            }
        }
        SetPostLoadState();
        SetState();
    }

    /// <summary>
    /// Handles the event when the filter selection changes.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleFilterChanged(object? sender, EventArgs e)
    {
        SetPreLoadState();
        RefreshResults();
        Invalidate();
        SetPostLoadState();
    }
    #endregion

    #region Private Methods / Functions

    /// <summary>
    /// Adds a new data row to the grid.
    /// </summary>
    /// <param name="entry">
    /// The <see cref="ErrorEntry"/> instance to be displayed.
    /// </param>
    private void AddRow(ErrorEntry entry)
    {
        int rowIndex = ResultsGrid.Rows.Add(
            GetSeverityIcon(entry.Severity),
            GetSeverityText(entry.Severity),
            entry.Description ?? string.Empty,
            entry.FileName ?? string.Empty,
            entry.LineNumber ?? 0,
            entry.ProjectName ?? string.Empty,
            entry.Date);

        ResultsGrid.Rows[rowIndex].Tag = entry;
    }

    /// <summary>
    /// Gets the image to display.
    /// </summary>
    private Bitmap GetSeverityIcon(ErrorSeverity severity)
    {
        return (Bitmap)ErrorImages.Images[(int)severity];
    }

    /// <summary>
    /// Gets the text to display for the error level.
    /// </summary>
    private string GetSeverityText(ErrorSeverity severity)
    {
        string text = string.Empty;
        switch (severity)
        {
            case ErrorSeverity.None:
                text = string.Empty;
                break;

            case ErrorSeverity.Error:
                text = "Error";
                break;

            case ErrorSeverity.Warning:
                text = "Warning";
                break;

            case ErrorSeverity.Information:
                text = "Information";
                break;

            case ErrorSeverity.Log:
                text = "Log Entry";
                break;

            case ErrorSeverity.Other:
                text = "Other";
                break;

        }
        return text;
    }

    private bool IsSeverityVisible(ErrorSeverity severity)
    {
        return SeverityFilter.SelectedIndex switch
        {
            1 => severity == ErrorSeverity.Error,
            2 => severity == ErrorSeverity.Warning,
            3 => severity == ErrorSeverity.Information,
            _ => true,
        };
    }

    /// <summary>
    /// Updates the general summary label.
    /// </summary>
    /// <param name="diagnosticCount">
    /// The total number of entries.
    /// </param>
    /// <param name="fileCount">
    /// The total number of files.
    /// </param>
    private void UpdateSummary(int diagnosticCount, int fileCount)
    {
        SummaryLabel.Text = $"{diagnosticCount} diagnostic(s), {fileCount} XAML file(s)";
    }
    #endregion
}