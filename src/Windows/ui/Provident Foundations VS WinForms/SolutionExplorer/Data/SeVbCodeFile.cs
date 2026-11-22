using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Represents a Visual Basic code file (for .bas or .vb files) in a Visual Studio solution.
/// </summary>
public sealed class SeVbCodeFile : SeCodeFileBase
{
    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="SeVbCodeFile"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public SeVbCodeFile() : base(NetLanguages.VisualBasic)
    {

    }
    #endregion
}
