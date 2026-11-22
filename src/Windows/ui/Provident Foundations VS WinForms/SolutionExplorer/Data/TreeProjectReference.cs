using Provident.Foundations.VisualStudio.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Provident.Xaml.Verify.Controls.SolutionTreeViewData;

public sealed class TreeProjectReference
{
    public string DisplayName { get; set; }
    public int DisplayIndex { get; } = 3;

    public ProjectReferenceModel Object { get; set; }

    public static TreeProjectReference GetTreeStructure(ProjectReferenceModel model)
    {
        TreeProjectReference reference = new TreeProjectReference();
        reference.DisplayName = model.Include;
        reference.Object = model;
        return reference;
    }

}
