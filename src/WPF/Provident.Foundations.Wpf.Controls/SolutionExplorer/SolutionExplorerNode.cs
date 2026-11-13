using Provident.Foundations.Abstractions;
using Provident.Foundations.VisualStudio.Model;
using System.Collections.ObjectModel;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Provident.Foundations.Wpf.Controls;

/// <summary>
/// Represents one node displayed by the WPF solution explorer.
/// </summary>
public sealed class SolutionExplorerNode : DisposableObjectBase
{
    #region Private Member Declaratons

    #region Images
    private static readonly ImageSource SolutionIcon = CreateImageSource("Solution16.png");
    private static readonly ImageSource FolderIcon = CreateImageSource("Folder16.png");
    private static readonly ImageSource ProjectIcon = CreateImageSource("CSharp/CSProjectNode.png");
    private static readonly ImageSource DependencyIcon = CreateImageSource("Dependencies16.png");
    private static readonly ImageSource PackageIcon = CreateImageSource("NuGet.png");
    private static readonly ImageSource ReferenceIcon = CreateImageSource("Reference.png");
    private static readonly ImageSource FileIcon = CreateImageSource("CSFile16.png");
    private static readonly ImageSource XamlIcon = CreateImageSource("XamlFile16.png");
    #endregion
    private ProjectItemModel? _projectFile;

    #endregion

    /// <summary>
    /// Initializes a new instance of the <see cref="SolutionExplorerNode"/> class.
    /// </summary>
    /// <param name="name">The text displayed for the node.</param>
    /// <param name="kind">The semantic kind of the node.</param>
    /// <param name="path">The optional source path represented by the node.</param>
    public SolutionExplorerNode(string name, string kind, string? path = null)
    {
        Name = name;
        Kind = kind;
        Path = path;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="SolutionExplorerNode"/> class.
    /// </summary>
    /// <param name="name">The text displayed for the node.</param>
    /// <param name="kind">The semantic kind of the node.</param>
    /// <param name="file">
    /// The reference to the <see cref="ProjectItemModel"/> being represented.
    /// </param>
    public SolutionExplorerNode(string name, string kind, ProjectItemModel file)
    {
        Name = name;
        Kind = kind;
        Path = file.Include;
        _projectFile = file;
    }

    protected override void Dispose(bool disposing)
    {
        _projectFile = null;
        base.Dispose(disposing);
    }
    /// <summary>
    /// Gets or sets the reference to the related project item file.
    /// </summary>
    public ProjectItemModel? File
    {
        get => _projectFile;
        set
        {
            if (value is null)
            {
                System.Diagnostics.Debug.WriteLine("X");
            }
            _projectFile = value;
        }

    }
    /// <summary>Gets or sets the project that owns this node.</summary>
    public SolutionProjectModel? Project { get; set; }

    /// <summary>
    /// Gets the text displayed for the node.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the icon displayed for the node.
    /// </summary>
    public ImageSource Icon
    {
        get
        {
            return GetIcon(Kind);
        }
    }
    /// <summary>
    /// Gets the semantic kind of the node.
    /// </summary>
    public string Kind { get; }

    /// <summary>
    /// Gets the source path represented by the node, when available.
    /// </summary>
    public string? Path { get; }

    /// <summary>
    /// Gets the child nodes.
    /// </summary>
    public ObservableCollection<SolutionExplorerNode> Children { get; } = [];

    private static ImageSource GetIcon(string kind)
    {
        return kind.ToUpperInvariant() switch
        {
            "S" => SolutionIcon,
            "F" => FolderIcon,
            "P" => ProjectIcon,
            "D" => DependencyIcon,
            "N" => PackageIcon,
            "R" => ReferenceIcon,
            "C" => FileIcon,
            "X" => XamlIcon,
            "I" => FileIcon,
            _ => FileIcon,
        };
    }
    
    private static ImageSource CreateImageSource(string resourceName)
    {
        string assemblyName = typeof(SolutionExplorerNode).Assembly.GetName().Name
            ?? throw new InvalidOperationException("The controls assembly name is unavailable.");
        Uri resourceUri = new(
            $"pack://application:,,,/{assemblyName};component/Resources/{resourceName}",
            UriKind.Absolute);

        BitmapImage bitmap = new();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.UriSource = resourceUri;
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }
}
