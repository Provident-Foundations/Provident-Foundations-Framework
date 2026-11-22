using Provident.Foundations.VisualStudio.Model;
using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data
{
    public sealed class SePackageReference : SolutionExplorerTreeDataBase
    {
        private PackageReferenceModel? _package;

        public SePackageReference(PackageReferenceModel package) : base(package.Include,
            SolutionImageConstants.ImageIndexDependencyPackages, package.Include)
        {
            _package = package;
        }
    }
}
