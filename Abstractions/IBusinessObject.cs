using System.ComponentModel;

namespace Provident.Foundations.Abstractions;

/// <summary>
/// Provides a basic signature definition for working with and identifying business objects.
/// </summary>
public interface IBusiness : INotifyPropertyChanged
{
    #region Properties
    /// <summary>
    /// Gets a value indicating whether the underlying instance has any unsaved changes.
    /// </summary>
    bool HasUnsavedChanges { get; }

    /// <summary>
    /// Gets a value indicating whether the underlying instance's property values are valid.
    /// </summary>
    bool IsValid { get; }
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Gets the list of validation messages when <see cref="IsValid"/> is false.
    /// </summary>
    /// <returns>
    /// A <see cref="List{T}"/> of strings containing the validation messages.
    /// </returns>
    List<string> GetValidationMessages();

    /// <summary>
    /// Loads the data entity into the current instance for the specified ID value.
    /// </summary>
    /// <param name="id">
    /// An integer specifying the ID of the record to be loaded.
    /// </param>
    /// <returns>
    /// <b>true</b> if the loading operation was successful; otherwise, <b>false</b>.
    /// </returns>
    Task<bool> LoadAsync(int id);

    /// <summary>
    /// Saves the data content to the data store.
    /// </summary>
    /// <value>
    /// <b>true</b> if the operation was successful; otherwise, <b>false</b>.
    /// </value>
    Task<bool> SaveAsync();

    /// <summary>
    /// Validates the content of the property values.
    /// </summary>
    /// <param name="messageList">
    /// The reference to a <see cref="List{T}"/> of strings to be populated.
    /// </param>
    /// <returns>
    /// <b>true</b> if the validation is successful; otherwise, returns <b>false</b>.
    /// </returns>
    bool Validate(List<string> messageList);
    #endregion
}
