using System.Security.Cryptography;

namespace Provident.Foundations.Security.Ciphers;

/// <summary>
/// AES-256-GCM with a random 96-bit nonce and a full 128-bit tag.
/// Sealed layout: <c>[nonce:12][tag:16][ciphertext:n]</c>.
/// </summary>
internal sealed class AesGcmCipher : IAuthenticatedCipher
{
    private const int KEY_SIZE = 32;
    private const int NONCE_SIZE = 12;
    private const int TAG_SIZE = 16;

    /// <summary>The shared, stateless instance.</summary>
    public static AesGcmCipher Instance { get; } = new();

    private AesGcmCipher()
    {
    }

    /// <summary>Whether the platform supports AES-GCM.</summary>
    public static bool IsSupported => AesGcm.IsSupported;

    /// <inheritdoc />
    public int KeySize => KEY_SIZE;

    /// <inheritdoc />
    public int Overhead => NONCE_SIZE + TAG_SIZE;

    /// <inheritdoc />
    public byte[] Seal(ReadOnlySpan<byte> key, ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> associatedData)
    {
        var sealedData = new byte[Overhead + plaintext.Length];
        var nonce = sealedData.AsSpan(0, NONCE_SIZE);
        var tag = sealedData.AsSpan(NONCE_SIZE, TAG_SIZE);
        var ciphertext = sealedData.AsSpan(Overhead);
        RandomNumberGenerator.Fill(nonce);

        using var aes = new AesGcm(key, TAG_SIZE);
        aes.Encrypt(nonce, plaintext, ciphertext, tag, associatedData);
        return sealedData;
    }

    /// <inheritdoc />
    public byte[] Open(ReadOnlySpan<byte> key, ReadOnlySpan<byte> sealedData, ReadOnlySpan<byte> associatedData)
    {
        if (sealedData.Length < Overhead)
        {
            throw new CryptographicException("Encrypted data is too short.");
        }

        var nonce = sealedData[..NONCE_SIZE];
        var tag = sealedData.Slice(NONCE_SIZE, TAG_SIZE);
        var ciphertext = sealedData[Overhead..];
        var plaintext = GC.AllocateArray<byte>(ciphertext.Length, pinned: true);
        using var aes = new AesGcm(key, TAG_SIZE);
        aes.Decrypt(nonce, ciphertext, tag, plaintext, associatedData);
        return plaintext;
    }
}
