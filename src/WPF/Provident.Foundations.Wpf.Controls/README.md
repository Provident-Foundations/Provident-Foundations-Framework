![Provident Foundations banner](../../Core/Provident%20Foundations%20Framework/Provident.Foundations/PFBanner.png)

# Provident Foundations WPF Controls

A small set of WPF controls and application helpers for Windows desktop applications, including Visual Studio-style solution and diagnostic views.

## What's included

- `SolutionExplorerControl` displays a Visual Studio solution model and raises events for node activation and solution closure.
- `ErrorListControl` displays diagnostics, filters by severity and raises a file-open request when a row is activated. Call `RefreshResults()` after modifying an existing results collection.
- `ProvidentWindowBase`, an open-solution dialog service, a view-model base, an asynchronous parameterized command and a double-click behavior.

## Requirements and use

The project targets **.NET 11 for Windows** (`net11.0-windows`), enables WPF, and currently specifies x64 as its platform target. Reference the project from a compatible WPF application and bind or supply the relevant solution models and diagnostic entries. The application handles file-opening requests; the controls do not open source files on their own. The project references the core and Visual Studio framework libraries.
