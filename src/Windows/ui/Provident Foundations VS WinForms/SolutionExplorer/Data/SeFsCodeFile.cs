using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Represents an F# code file (for .fs files) in a Visual Studio solution.
/// </summary>
public sealed class SeFsCodeFile : SeCodeFileBase
{
    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="SeFsCodeFile"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public SeFsCodeFile() : base(NetLanguages.FSharp)
    {

    }
    #endregion
}
