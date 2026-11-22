namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Represents a code-level file in the project.
/// </summary>
public sealed class SeCodeFile : SeCodeItem
{
    public SeCodeFile(string name, string path, int imageIndex) : base(name, path, imageIndex)
    {
    }
}
