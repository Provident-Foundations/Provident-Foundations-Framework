using Provident.Foundations.VisualStudio.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Provident.Xaml.Verify.Controls.SolutionTreeViewData;

public sealed class TreePackageReference
{
    public string DisplayName { get; set; }
    public int DisplayIndex { get; } = 4;
    public PackageReferenceModel Object { get; set; }

    public static TreePackageReference GetTreeStructure(PackageReferenceModel model)
    {
        TreePackageReference reference = new TreePackageReference();
        reference.DisplayName = model.Include;
        reference.Object = model;
        return reference;
    }
}
