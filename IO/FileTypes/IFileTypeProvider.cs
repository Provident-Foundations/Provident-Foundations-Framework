namespace Provident.Foundations.IO.FileTypes;

/// <summary>
/// Provides the signature definition for classes that provide the list of file type information based on the 
/// existing operating system.
/// </summary>
public interface IFileTypeProvider
{
    /// <summary>
    /// Gets the list of file types from the operating system.
    /// </summary>
    /// <returns>
    /// A <see cref="List{T}"/> of <see cref="FileTypeInfo"/> instance containing the list of known file types.
    /// </returns>
    List<FileTypeInfo> GetFileTypes();
}
