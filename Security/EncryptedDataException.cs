using System.Security.Cryptography;

namespace Provident.Foundations.Security;

/// <summary>Why encrypted data could not be decrypted.</summary>
public enum EncryptedDataError
{
    /// <summary>The data is too short or structurally invalid.</summary>
    Malformed,

    /// <summary>The data was written in a format version this code does not read.</summary>
    UnsupportedVersion,

    /// <summary>The data's key derivation cost is too weak or too expensive to accept.</summary>
    CostOutOfRange,

    /// <summary>The password is wrong, or the data has been altered or corrupted.</summary>
    AuthenticationFailed,
}

/// <summary>Thrown when encrypted data cannot be decrypted.</summary>
public sealed class EncryptedDataException : CryptographicException
{
    /// <summary>Creates the exception.</summary>
    public EncryptedDataException(EncryptedDataError error, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        Error = error;
    }

    /// <summary>Why decryption failed.</summary>
    public EncryptedDataError Error { get; }
}
