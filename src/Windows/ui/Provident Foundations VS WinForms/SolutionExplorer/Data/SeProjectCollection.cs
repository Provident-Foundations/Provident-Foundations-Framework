using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Contains a list of project instances.
/// </summary>
public sealed class SeProjectCollection : SeCollectionBase<SeProject>
{
    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="SeProjectCollection"/> class.
    /// </summary>
    public SeProjectCollection() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SeProjectCollection"/> class with the specified projects.
    /// </summary>
    /// <param name="sourceData">
    /// The sequence of <see cref="SeProject"/> items used to populate the collection.
    /// </param>
    public SeProjectCollection(IEnumerable<SeProject> sourceData) : base(sourceData)
    {
    }
    #endregion

}
