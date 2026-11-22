using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;
using System.Security.Cryptography.X509Certificates;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Provides the base implmentation for code items - including files and/or folders.
/// </summary>
public abstract class SeCodeItem : SolutionExplorerTreeDataBase
{
    protected SeCodeItem(string name, string path, int imageIndex) : base(name, imageIndex)
    {
        Path = path;
    }

    public string? Path { get; set; }
}
