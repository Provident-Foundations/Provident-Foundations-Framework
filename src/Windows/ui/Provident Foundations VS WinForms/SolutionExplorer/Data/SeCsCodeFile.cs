using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Represents a C# code file (for .cs files) in a Visual Studio solution.
/// </summary>
public sealed class SeCsCodeFile : SeCodeFileBase
{
    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="SeCsCodeFile"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public SeCsCodeFile() : base(NetLanguages.CSharp)
    {

    }
    #endregion
}
