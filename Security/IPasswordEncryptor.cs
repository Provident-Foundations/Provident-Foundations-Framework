namespace Provident.Foundations.Security;

/// <summary>Encrypts and decrypts data under a password.</summary>
public interface IPasswordEncryptor
{
    /// <summary>Encrypts <paramref name="plaintext"/> under <paramref name="password"/>.</summary>
    /// <param name="plaintext">The data to encrypt. The caller remains responsible for wiping it after use.</param>
    /// <param name="password">The password used to derive the encryption key.</param>
    /// <returns>A self-describing encrypted blob.</returns>
    /// <exception cref="ArgumentException">The password is too short or contains invalid characters.</exception>
    /// <exception cref="InsufficientMemoryException">Key derivation cannot get the memory it needs.</exception>
    /// <exception cref="TimeoutException">Another key derivation in this process did not finish in time.</exception>
    byte[] Encrypt(ReadOnlySpan<byte> plaintext, ReadOnlySpan<char> password);

    /// <summary>Decrypts a blob produced by <see cref="Encrypt"/>.</summary>
    /// <param name="encrypted">The encrypted blob to decrypt.</param>
    /// <param name="password">The password used to derive the decryption key.</param>
    /// <returns>The original plaintext, in a pinned array; wipe it when done.</returns>
    /// <exception cref="EncryptedDataException">
    /// The password is wrong, the data was altered, or the data is malformed or unsupported;
    /// <see cref="EncryptedDataException.Error"/> says which.
    /// </exception>
    /// <exception cref="ArgumentException">The password contains invalid characters.</exception>
    /// <exception cref="InsufficientMemoryException">Key derivation cannot get the memory it needs.</exception>
    /// <exception cref="TimeoutException">Another key derivation in this process did not finish in time.</exception>
    byte[] Decrypt(ReadOnlySpan<byte> encrypted, ReadOnlySpan<char> password);
}
