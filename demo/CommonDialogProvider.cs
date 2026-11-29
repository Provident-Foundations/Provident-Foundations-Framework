namespace Provident.Foundations.Demo.UI;

/// <summary>
/// Provides the static methods and functions for displaying common dialogs.
/// </summary>
public static class CommonDialogProvider
{
    #region Private Constants
    /// <summary>
    /// The default extension for text files.
    /// </summary>
    private const string DefaultExtText = "txt";
    /// <summary>
    /// The file filter string for text files.
    /// </summary>
    private const string FilterTextFiles = "Text Files (*.txt)|*.txt|Markdown Files (*.md)|*.md|All Files (*.*)|*.*\"";
    /// <summary>
    /// The title for an open text file dialog.
    /// </summary>
    private const string TitleOpenTextFile = "Open Text File";
    /// <summary>
    /// The title for an save text file as dialog.
    /// </summary>
    private const string TitleSaveAsTextFile = "Save Text File As";
    #endregion

    #region Public Methods / Functions

    /// <summary>
    /// Displays a "Open File" dialog for text files.
    /// </summary>
    /// <returns>
    /// The selected file name, or null if the dialog was canceled.
    /// </returns>
    public static string? ShowOpenTextFileDialog()
    {
        string? fileName = null;

        OpenFileDialog dialog = new OpenFileDialog
        {
            AddExtension = true,
            CheckFileExists=true,
            AddToRecent = true,
            CheckPathExists = true,
            AutoUpgradeEnabled = true,
            DefaultExt = DefaultExtText,
            Filter = FilterTextFiles,
            FilterIndex = 0,
            Title = TitleOpenTextFile,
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

    /// <summary>
    /// Displays a "Save As" dialog for text files.
    /// </summary>
    /// <returns>
    /// The selected file name, or null if the dialog was canceled.
    /// </returns>
    public static string? ShowSaveTextFileAsDialog()
    {
        string? fileName = null;

        SaveFileDialog dialog = new()
        {
            AddExtension = true,
            ExpandedMode=true,
            AddToRecent = true,
            CheckPathExists = true,
            CheckWriteAccess = true,
            AutoUpgradeEnabled = true,
            DefaultExt = DefaultExtText,
            Filter = FilterTextFiles,
            FilterIndex = 0,
            Title = TitleSaveAsTextFile ,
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
