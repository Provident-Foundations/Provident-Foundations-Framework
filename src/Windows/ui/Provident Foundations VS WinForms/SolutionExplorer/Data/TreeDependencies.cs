using Provident.Foundations.VisualStudio.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Provident.Xaml.Verify.Controls.SolutionTreeViewData
{
    public sealed class TreeDependencies
    {
        public string DisplayText { get; } = "Dependencies";

        public int ImageIndex { get; } = 2;

        public List<TreePackageReference> PackagReferences { get; } = [];
        public List<TreeProjectReference> ProjectReferences { get; } = new List<TreeProjectReference>();

        public void AddPackageReferences(List<PackageReferenceModel> modelList)
        {
            foreach(var reference in modelList)
            {
                PackagReferences.Add(TreePackageReference.GetTreeStructure(reference));
            }
        }
        public void AddProjectReferences(List<ProjectReferenceModel> modelList)
        {
            foreach (var reference in modelList)
            {
                ProjectReferences.Add(TreeProjectReference.GetTreeStructure(reference));
            }
        }

    }
}
