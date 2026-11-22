![Provident Foundations banner](../Provident.Foundations.WinForms.Controls/PFBanner.png)

# Provident Foundations Visual Studio Windows Forms Controls

Windows Forms controls for applications that display Visual Studio-style solution and diagnostic information. This library complements the general Provident Foundations Windows Forms controls and the Visual Studio framework; it does not host Visual Studio itself.

## What's included

- `SolutionExplorer` displays solution and project information from the Visual Studio framework's models and exposes solution and project-analysis events.
- `VisualStudioErrorListControl` displays diagnostic entries, supports severity filtering and raises an event when a user requests a file.
- Supporting solution-tree data and graphics helpers.

## Requirements and use

The project targets **.NET 11 for Windows** (`net11.0-windows`), enables Windows Forms, and currently specifies x64 as its platform target. Reference the project from a compatible Windows Forms application and supply the solution models or diagnostic entries to the controls. The application is responsible for handling requests such as opening a file. The project references the core framework, Visual Studio framework and Windows Forms controls library.
