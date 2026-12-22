using System.Security.Cryptography;
using Provident.Foundations.Security.Ciphers;
using Provident.Foundations.Security.Format;
using Provident.Foundations.Security.KeyDerivation;
using Provident.Foundations.Security.Obfuscation;
using Provident.Foundations.Security.Passwords;

namespace Provident.Foundations.Security;

/// <summary>
/// Password-based encryption using Argon2id key derivation and AES-256-GCM authenticated encryption.
/// </summary>
/// <remarks>
/// The format includes a versioned cost-and-salt header followed by the authenticated, keyed framed
/// BitSplicer output. The header is authenticated as AES-GCM associated data. Key derivations are
/// serialized process-wide to bound peak memory use.
/// <para>
/// Password and key buffers are pinned and wiped after use. The caller remains responsible for wiping
/// plaintext buffers that it provides or receives. On macOS, the operating system's AES-GCM implementation
/// may keep an additional plaintext copy during decryption that this class cannot wipe.
/// </para>
/// </remarks>
public sealed class PasswordEncryptor : IPasswordEncryptor
{
    private readonly PasswordEncryptionOptions _options;
    private readonly IPasswordKeyDerivation _keyDerivation;
    private readonly IAuthenticatedCipher _cipher;
    private readonly IBitShuffler _shuffler;

    /// <summary>Creates an encryptor with the default options.</summary>
    public PasswordEncryptor()
        : this(new PasswordEncryptionOptions())
    {
    }

    /// <summary>Creates an encryptor with the specified options.</summary>
    /// <param name="options">The cost limits, password policy, and key-derivation queue settings to use.</param>
    /// <remarks>
    /// The options are validated before this instance is created. Decryption cost limits must permit the
    /// configured encryption cost.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The options are inconsistent.</exception>
    public PasswordEncryptor(PasswordEncryptionOptions options)
        : this(options,
            new Argon2idKeyDerivation(
                options?.ReleaseMemoryAfterKeyDerivation ?? true,
                options?.KeyDerivationQueueTimeout),
            AesGcmCipher.Instance,
            FramedBitSplicer.Instance)
    {
    }

    internal PasswordEncryptor(PasswordEncryptionOptions options, IPasswordKeyDerivation keyDerivation,
        IAuthenticatedCipher cipher, IBitShuffler shuffler)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(keyDerivation);
        ArgumentNullException.ThrowIfNull(cipher);
        ArgumentNullException.ThrowIfNull(shuffler);
        options.Validate();
        if (cipher.KeySize != KeySchedule.KEY_SIZE)
        {
            throw new ArgumentException("The cipher's key size does not match the key schedule.", nameof(cipher));
        }

        _options = options;
        _keyDerivation = keyDerivation;
        _cipher = cipher;
        _shuffler = shuffler;
    }

    /// <summary>Whether the platform supports the ciphers this class needs.</summary>
    public static bool IsSupported => AesGcmCipher.IsSupported;

    /// <summary>The settings in use.</summary>
    public PasswordEncryptionOptions Options => _options;

    /// <inheritdoc />
    /// <param name="plaintext">The data to encrypt. The caller remains responsible for wiping it after use.</param>
    /// <param name="password">The password used to derive the encryption key.</param>
    /// <exception cref="ArgumentException">
    /// The password is shorter than <see cref="PasswordEncryptionOptions.MinPasswordLength"/> or contains
    /// invalid characters.
    /// </exception>
    public byte[] Encrypt(ReadOnlySpan<byte> plaintext, ReadOnlySpan<char> password)
    {
        if (PasswordText.CountCharacters(password) < _options.MinPasswordLength)
        {
            throw new ArgumentException(
                $"The password must be at least {_options.MinPasswordLength} characters.", nameof(password));
        }

        var header = EncryptedBlobHeader.CreateNew(_options.Cost);
        Span<byte> headerBytes = stackalloc byte[EncryptedBlobHeader.SIZE];
        header.WriteTo(headerBytes);

        using var keys = KeySchedule.Derive(_keyDerivation, password, header.Salt, header.Cost);
        var sealedData = _cipher.Seal(keys.AesKey, plaintext, headerBytes);
        var shuffled = _shuffler.Shuffle(sealedData, keys.SpliceKey);

        var blob = new byte[EncryptedBlobHeader.SIZE + shuffled.Length];
        headerBytes.CopyTo(blob);
        shuffled.CopyTo(blob.AsSpan(EncryptedBlobHeader.SIZE));
        return blob;
    }

    /// <inheritdoc />
    /// <param name="encrypted">The encrypted blob to decrypt.</param>
    /// <param name="password">The password used to derive the decryption key.</param>
    /// <returns>The original plaintext. Wipe this buffer as soon as it is no longer needed.</returns>
    public byte[] Decrypt(ReadOnlySpan<byte> encrypted, ReadOnlySpan<char> password)
    {
        var header = EncryptedBlobHeader.Read(encrypted, _options.Limits);
        var headerBytes = encrypted[..EncryptedBlobHeader.SIZE];
        if (!_shuffler.TryGetUnshuffledLength(encrypted[EncryptedBlobHeader.SIZE..], out var sealedLength) ||
            sealedLength < _cipher.Overhead)
        {
            throw new EncryptedDataException(EncryptedDataError.Malformed, "Encrypted data is malformed or truncated.");
        }

        using var keys = KeySchedule.Derive(_keyDerivation, password, header.Salt, header.Cost);

        byte[] sealedData;
        try
        {
            sealedData = _shuffler.Unshuffle(encrypted[EncryptedBlobHeader.SIZE..], keys.SpliceKey);
        }
        catch (InvalidDataException ex)
        {
            throw AuthenticationFailed(ex);
        }

        try
        {
            return _cipher.Open(keys.AesKey, sealedData, headerBytes);
        }
        catch (AuthenticationTagMismatchException ex)
        {
            throw AuthenticationFailed(ex);
        }
        catch (CryptographicException ex)
        {
            throw new EncryptedDataException(EncryptedDataError.Malformed, ex.Message, ex);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(sealedData);
        }
    }

    private static EncryptedDataException AuthenticationFailed(Exception inner) =>
        new(EncryptedDataError.AuthenticationFailed, "Wrong password, or the data has been altered.", inner);
}
