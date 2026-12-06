using System.Security.Cryptography;
using Provident.Foundations.Security.Memory;

namespace Provident.Foundations.Security.KeyDerivation;

/// <summary>
/// Derives the independent keys an encryption needs from one password-derived master key.
/// </summary>
/// <remarks>
/// One slow password derivation produces a 32-byte master key; HKDF-Expand (SHA-256) splits it into the
/// AES-GCM key and the BitSplicer key. Because both come from the slow derivation, neither layer's
/// integrity check offers a shortcut for password guessing.
/// </remarks>
internal static class KeySchedule
{
    /// <summary>The size of every key, in bytes.</summary>
    public const int KEY_SIZE = 32;

    // These labels are serialized-format constants; changing them would make existing blobs unreadable.
    private static readonly byte[] AesKeyInfo = "XFileTest AES-256-GCM"u8.ToArray();
    private static readonly byte[] SpliceKeyInfo = "XFileTest BitSplicer"u8.ToArray();

    /// <summary>Derives the keys for <paramref name="password"/> and <paramref name="salt"/>.</summary>
    /// <returns>The keys; dispose to wipe them.</returns>
    public static DerivedKeys Derive(IPasswordKeyDerivation keyDerivation, ReadOnlySpan<char> password,
        ReadOnlySpan<byte> salt, Argon2idParameters cost)
    {
        using var masterKey = new SecretBuffer(KEY_SIZE);
        keyDerivation.DeriveKey(password, salt, cost, masterKey.Span);

        var keys = new DerivedKeys();
        try
        {
            HKDF.Expand(HashAlgorithmName.SHA256, masterKey.Span, keys.AesKeyBuffer.Span, AesKeyInfo);
            HKDF.Expand(HashAlgorithmName.SHA256, masterKey.Span, keys.SpliceKeyBuffer.Span, SpliceKeyInfo);
            return keys;
        }
        catch
        {
            keys.Dispose();
            throw;
        }
    }
}

/// <summary>The keys for one encryption, held in pinned memory and wiped on dispose.</summary>
internal sealed class DerivedKeys : IDisposable
{
    internal SecretBuffer AesKeyBuffer { get; } = new(KeySchedule.KEY_SIZE);
    internal SecretBuffer SpliceKeyBuffer { get; } = new(KeySchedule.KEY_SIZE);

    /// <summary>The AES-256-GCM key.</summary>
    public ReadOnlySpan<byte> AesKey => AesKeyBuffer.Span;

    /// <summary>The BitSplicer key.</summary>
    public ReadOnlySpan<byte> SpliceKey => SpliceKeyBuffer.Span;

    public void Dispose()
    {
        AesKeyBuffer.Dispose();
        SpliceKeyBuffer.Dispose();
    }
}
