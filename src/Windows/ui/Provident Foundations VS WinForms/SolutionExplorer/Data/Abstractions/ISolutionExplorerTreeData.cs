using System.ComponentModel;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

/// <summary>
/// Provides the signature definition and marker interface for the items represented in
/// the Solution Explorer tree view.
/// </summary>
public interface ISolutionExplorerTreeData : INotifyPropertyChanged
{
    /// <summary>
    /// Gets or sets the text to be displayed in the tree view.
    /// </summary>
    /// <value>
    /// A string containing the text to be displayed.
    /// </value>
    string DisplayText { get; set; }

    /// <summary>
    /// Gets or sets the index of the icon to be displayed in the tree view.
    /// </summary>
    /// <value>
    /// An integer specifying the ordinal index of the image in the image list.
    /// </value>
    int ImageIndex { get; set; }

    /// <summary>
    /// Gets or sets the name of the item to be displayed.
    /// </summary>
    /// <value>
    /// A string containing the name / unqiue key value to use.
    /// </value>
    string Name { get; set; }
}
