using Provident.Foundations.VisualStudio.Model;
using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;
using System.IO.Packaging;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data
{
    public sealed class SePackagesFolder : SolutionExplorerFolderBase
    {
        private List<PackageReferenceModel>? _packages;
        private SePackageReferenceCollection? _referenceList;

        public SePackagesFolder(List<PackageReferenceModel> packages) : base("Packages",
            FolderType.DependencyPackagesFolder)
        {
            _packages = packages;
            CreatePackageReferences();
        }

        public SePackageReferenceCollection? References => _referenceList;

        private void CreatePackageReferences()
        {
            ObjectDisposedException.ThrowIf(_packages == null, this);
            _referenceList = new SePackageReferenceCollection();

            foreach (var package in _packages)
            {
                _referenceList.Add(new SePackageReference(package));
            }
        }
    }
}
