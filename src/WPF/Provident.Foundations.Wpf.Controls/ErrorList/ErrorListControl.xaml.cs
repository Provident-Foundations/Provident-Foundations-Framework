using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Provident.Foundations.Wpf.Controls.ErrorList;

/// <summary>
/// Provides a WPF equivalent of the Visual Studio Error List window.
/// </summary>
public partial class ErrorListControl : UserControl, INotifyPropertyChanged
{
    #region Public Events
    /// <summary>
    /// Occurs when a bindable control property changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Occurs when the user double-clicks an error row.
    /// </summary>
    public event ErrorEntryEventHandler? OpenFileRequest;
    #endregion

    #region Private Member Declarations
    /// <summary>
    /// The filter list.
    /// </summary>
    private static readonly string[] AvailableFilters = ["All", "Errors", "Warnings", "Information"];

    /// <summary>
    /// The list of results as a bindable collection.
    /// </summary>
    private readonly ObservableCollection<ErrorEntry> _filteredResults = [];

    /// <summary>
    /// The original list of results.
    /// </summary>
    private IEnumerable<ErrorEntry>? _results;

    /// <summary>
    /// The current filter selection.
    /// </summary>
    private string _selectedFilter = "All";
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="ErrorListControl"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public ErrorListControl()
    {
        InitializeComponent();
        RebuildResults();
    }
    #endregion

    #region Public Dependency Properties
    /// <summary>
    /// Identifies the <see cref="Results"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ResultsProperty = DependencyProperty.Register(
        nameof(Results),
        typeof(IEnumerable<ErrorEntry>),
        typeof(ErrorListControl),
        new PropertyMetadata(null, HandleResultsChanged));
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets the error entries displayed by the control.
    /// </summary>
    /// <value>
    /// The reference to the list of <see cref="ErrorEntry"/> instances, or <see langword="null"/>.
    /// </value>
    public IEnumerable<ErrorEntry>? Results
    {
        get => (IEnumerable<ErrorEntry>?)GetValue(ResultsProperty);
        set => SetValue(ResultsProperty, value);
    }

    /// <summary>
    /// Gets the entries remaining after applying the severity filter.
    /// </summary>
    /// <value>
    /// A reference to a <see cref="ReadOnlyObservableCollection{T}"/> containing the list of errors.
    /// </value>
    public ReadOnlyObservableCollection<ErrorEntry> FilteredResults =>
        new(_filteredResults);

    /// <summary>
    /// Gets the available severity filters.
    /// </summary>
    /// <value>The severity filter names.</value>
    public IReadOnlyList<string> FilterOptions => AvailableFilters;

    /// <summary>
    /// Gets or sets the selected severity filter.
    /// </summary>
    /// <value>The selected filter name.</value>
    public string SelectedFilter
    {
        get => _selectedFilter;
        set
        {
            if (string.Equals(_selectedFilter, value, StringComparison.Ordinal))
            {
                return;
            }

            _selectedFilter = value;
            RebuildResults();
        }
    }

    /// <summary>
    /// Gets a summary of the visible diagnostics and distinct files.
    /// </summary>
    /// <value>The current diagnostic summary.</value>
    public string Summary
    {
        get
        {
            int fileCount = _filteredResults
                .Select(entry => entry.FileName)
                .Where(fileName => !string.IsNullOrWhiteSpace(fileName))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();
            return $"{_filteredResults.Count} diagnostic(s), {fileCount} XAML file(s)";
        }
    }
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Rebuilds the visible error rows using the current results and filter.
    /// </summary>
    public void RefreshResults()
    {
        RebuildResults();
    }
    #endregion

    #region Event Methods
    /// <summary>
    /// Raises the <see cref="OpenFileRequest"/> event.
    /// </summary>
    /// <param name="e">
    /// An <see cref="ErrorEntryEventArgs"/> event arguments instance.
    /// </param>
    private void OnOpenFileRequest(ErrorEntryEventArgs e)
    {
        // Protect from the user/implementor doing something silly.
        try
        {
            OpenFileRequest?.Invoke(this, e);
        }
        catch
        {

        }
    }

    /// <summary>
    /// Raises the <see cref="PropertyChanged"/> event.
    /// </summary>
    /// <param name="propertyName">
    /// A string containing the name of the property whose value was modified.
    /// </param>
    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    #endregion

    #region Private Event Handlers
    /// <summary>
    /// Handles the event when the error list is modified.
    /// </summary>
    /// <param name="sender">
    /// The instance raising the event.
    /// </param>
    /// <param name="e">
    /// A <see cref="DependencyPropertyChangedEventArgs"/> event arguments instance.
    /// </param>
    private static void HandleResultsChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        ((ErrorListControl)sender).RebuildResults();
    }

    /// <summary>
    /// Handles the event when a row is double-clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void HandleResultsDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ResultsGrid.SelectedItem is ErrorEntry entry && !string.IsNullOrWhiteSpace(entry.FileName))
        {
            ErrorEntryEventArgs newArgs = new ErrorEntryEventArgs(entry);
            OnOpenFileRequest(newArgs);
        }
    }
    #endregion

    #region Private Methods / Functions
    /// <summary>
    /// Reconstructs the various lists of errors.
    /// </summary>
    private void RebuildResults()
    {
        _filteredResults.Clear();
        _results = Results;

        if (_results is not null)
        {
            foreach (ErrorEntry entry in _results)
            {
                if (IsSeverityVisible(entry.Severity))
                {
                    _filteredResults.Add(entry);
                }
            }
        }

        OnPropertyChanged(nameof(Summary));
    }
    private bool IsSeverityVisible(ErrorSeverity severity)
    {
        return SelectedFilter switch
        {
            "Errors" => severity == ErrorSeverity.Error,
            "Warnings" => severity == ErrorSeverity.Warning,
            "Information" => severity == ErrorSeverity.Information,
            _ => true,
        };
    }
    #endregion

}
