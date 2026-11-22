using Provident.Foundations.VisualStudio.Model;
using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data
{
    public sealed class SeFrameworksFolder : SolutionExplorerFolderBase
    {
        public SeFrameworksFolder(ProjectSdkModel sdk) : base("Frameworks",
            FolderType.DependencyFrameworksFolder)
        {
            var s = sdk.Name;
            var s1 = sdk.Version;
        }

    }
}
