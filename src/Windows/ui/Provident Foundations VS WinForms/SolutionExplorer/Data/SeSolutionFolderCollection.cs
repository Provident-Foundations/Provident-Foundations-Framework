using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;
using Provident.Xaml.Verify.Controls.SolutionTreeViewData;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data;

/// <summary>
/// Contains a list of project instances.
/// </summary>
public sealed class SeSolutionFolderCollection : SeCollectionBase<SeSolutionFolder>
{
    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="SeSolutionFolderCollection"/> class.
    /// </summary>
    public SeSolutionFolderCollection() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SeSolutionFolderCollection"/> class with the specified projects.
    /// </summary>
    /// <param name="sourceData">
    /// The sequence of <see cref="SeProject"/> items used to populate the collection.
    /// </param>
    public SeSolutionFolderCollection(IEnumerable<SeSolutionFolder> sourceData) : base(sourceData)
    {
    }
    #endregion

}
