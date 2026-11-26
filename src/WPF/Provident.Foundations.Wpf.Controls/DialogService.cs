using Microsoft.Win32;
using Provident.Foundations.Abstractions;
using System.Windows;

namespace Provident.Foundations.Wpf.Controls;

/// <summary>
/// Provides a service for displaying common dialogs in the application.
/// </summary>
public sealed class DialogService : DisposableObjectBase
{
    #region Private Member Declarations
    /// <summary>
    /// The reference to the caller.
    /// </summary>
    private Window? _caller;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="DialogService"/> class.
    /// </summary>
    /// <param name="caller">
    /// The reference to the <see cref="Window"/> invoking the dialog services.
    /// </param>
    public DialogService(Window caller)
    {
        _caller = caller;
    }

    /// <summary>
    /// Cleans up any resources being used.
    /// </summary>
    /// <param name="disposing"></param>
    protected override void Dispose(bool disposing)
    {
        _caller = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Methods / Functions

    /// <summary>
    /// Displays a dialog to allow the user to select a Visual Studio project to be opened.
    /// </summary>
    /// <returns>
    /// A stirng containing the fully-qualified path and name of the file, or <b>null</b> if the user cancels the dialog.
    /// </returns>
    public string? ShowOpenProjectDialog()
    {
        string? fileName = null;

        OpenFileDialog dialog = new OpenFileDialog
        {
            AddExtension = true,
            AddToRecent = true,
            CheckFileExists = true,
            CheckPathExists = true,
            DefaultExt = "sln",
            Filter = "Project Files (*.csproj, *.vbproj)|*.csproj;*.vbproj|All Files (*.*)|*.*",
            Multiselect = false,
            Title = "Open A Visual Studio Project"
        };

        bool? result = dialog.ShowDialog(_caller);
        if (result == true)
        {
            fileName = dialog.FileName;
        }

        return fileName;

    }

    /// <summary>
    /// Displays a dialog to allow the user to select a solution to be opened.
    /// </summary>
    /// <returns>
    /// A stirng containing the fully-qualified path and name of the file, or <b>null</b> if the user cancels the dialog.
    /// </returns>
    public string? ShowOpenSolutionDialog()
    {
        string? fileName = null;

        OpenFileDialog dialog = new OpenFileDialog
        {
            AddExtension = true,
            AddToRecent = true,
            CheckFileExists = true,
            CheckPathExists = true,
            DefaultExt = "sln",
            Filter = "Solution Files (*.sln, *.slnx)|*.sln;*.slnx|All Files (*.*)|*.*",
            Multiselect = false,
            Title = "Open A Visual Studio Solution"
        };

        bool? result = dialog.ShowDialog(_caller);
        if (result == true)
        {
            fileName = dialog.FileName;
        }

        return fileName;

    }
    #endregion
}