using System.Security.Cryptography;

namespace Provident.Foundations.Security.Ciphers;

/// <summary>
/// Authenticated encryption (AEAD). The cipher chooses its own nonces, so callers cannot reuse one.
/// </summary>
internal interface IAuthenticatedCipher
{
    /// <summary>The required key size, in bytes.</summary>
    int KeySize { get; }

    /// <summary>The bytes <see cref="Seal"/> adds to the plaintext (nonce and tag).</summary>
    int Overhead { get; }

    /// <summary>Encrypts and authenticates <paramref name="plaintext"/>.</summary>
    /// <param name="key">The key; <see cref="KeySize"/> bytes.</param>
    /// <param name="plaintext">The data to encrypt.</param>
    /// <param name="associatedData">Data to authenticate but not encrypt (for example a header).</param>
    /// <returns>The sealed data, <see cref="Overhead"/> bytes longer than the plaintext.</returns>
    byte[] Seal(ReadOnlySpan<byte> key, ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> associatedData);

    /// <summary>Verifies and decrypts data from <see cref="Seal"/>.</summary>
    /// <exception cref="AuthenticationTagMismatchException">The key is wrong or the data was altered.</exception>
    /// <exception cref="CryptographicException">The sealed data is too short.</exception>
    byte[] Open(ReadOnlySpan<byte> key, ReadOnlySpan<byte> sealedData, ReadOnlySpan<byte> associatedData);
}
