namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Represents a code-level folder in the project.
/// </summary>
public sealed class SeCodeFolder : SeCodeItem
{
    /// <summary>
    /// Gets the code files and folders contained by this folder.
    /// </summary>
    public SeCodeItemCollection Children { get; } = [];

    public SeCodeFolder(string name, string path, int imageIndex) : base(name, path, imageIndex)
    {
    }
}
