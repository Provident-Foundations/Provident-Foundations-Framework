using Provident.Foundations.VisualStudio.Model;
using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data
{
    public sealed class SeProjectReferencesFolder : SolutionExplorerFolderBase
    {
        private List<ProjectReferenceModel> _model;

        private SeProjectReferenceCollection _references;

        public SeProjectReferencesFolder(List<ProjectReferenceModel> referenceList) : base("Project References", 
            FolderType.DependencyProjectsFolder)
        {
            _references = [];
            _model = referenceList;
            CreateProjectReferences();
        }

        public SeProjectReferenceCollection? References => _references;
        private void CreateProjectReferences()
        {
            ObjectDisposedException.ThrowIf(_model is null, this);
            foreach(ProjectReferenceModel model in _model)
            {
                SeProjectReference reference = new SeProjectReference(model);
                _references.Add(reference);
            }
        }
    }
}
