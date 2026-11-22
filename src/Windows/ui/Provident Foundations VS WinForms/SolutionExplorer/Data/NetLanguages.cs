namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data
{
    /// <summary>
    /// Lists the .NET languages that are currently supported.
    /// </summary>
    public enum NetLanguages
    {
        /// <summary>
        /// Indicates the language was not specified.
        /// </summary>
        NotSpecified = 0,
        /// <summary>
        /// Indicates the C# language.
        /// </summary>
        CSharp = 1,
        /// <summary>
        /// Indicates the Visual Basic language.
        /// </summary>
        VisualBasic = 2,
        /// <summary>
        /// Indicates the F# language.
        /// </summary>
        FSharp = 3,
        /// <summary>
        /// Indicates a different .NET language that is not currently supported by this application - possibly a custom domain language.
        /// </summary>
        Other = 4
    }
}
