using Provident.Foundations.VisualStudio.Model;
using Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data
{
    public sealed class SeProjectReference : SolutionExplorerTreeDataBase
    {
        private ProjectReferenceModel? _model;

        public SeProjectReference(ProjectReferenceModel model) : base(
            Path.GetFileName(model.Include),
            SolutionImageConstants.ImageIndexDependencyProjectEntry, 
            Path.GetFileName(model.Include))
        {
            _model = model;
        }
    }
}
