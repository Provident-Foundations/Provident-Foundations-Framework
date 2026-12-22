using Provident.Foundations.Abstractions;
using Provident.Foundations.Utility;
using Provident.Foundations.Security.Memory;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace Provident.Foundations.Security;

/// <summary>
/// Encrypts and decrypts data using a user-provided code phrase, password, and PIN.
/// </summary>
/// <remarks>
/// <para>
/// Encryption uses <see cref="PasswordEncryptor"/> (Argon2id key derivation and authenticated AES-256-GCM,
/// with the keyed framed BitSplicer). The code phrase, password, and PIN are combined unambiguously, using
/// length prefixes, into the single password given to the encryptor.
/// </para>
/// <para>
/// Decryption reads that format, and falls back to the legacy unauthenticated AES-CBC format that older
/// versions wrote, so existing data stays readable. Data in the legacy format should be re-encrypted by
/// decrypting it and calling <see cref="Encrypt(byte[])"/>.
/// </para>
/// </remarks>
/// <seealso cref="ExceptionTrackingBase" />
public sealed class SuperCrypt : ExceptionTrackingBase
{
    /// <summary>
    /// The code phrase value.
    /// </summary>
    private SecureString? _codePhrase;
    /// <summary>
    /// The password value.
    /// </summary>
    private SecureString? _password;
    /// <summary>
    /// The pin value.
    /// </summary>
    private int? _pin;
    /// <summary>
    /// The password-based encryptor used for the current format.
    /// </summary>
    private readonly PasswordEncryptor _encryptor;
    /// <summary>
    /// Initializes a new instance of the <see cref="SuperCrypt"/> class with the default options.
    /// </summary>
    /// <param name="codePhrase">
    /// A string containing the code phrase value.
    /// </param>
    /// <param name="password">
    /// A string containing the password value.
    /// </param>
    /// <param name="pin">
    /// An integer specifying the pin value.
    /// </param>
    /// <remarks>
    /// The combined secret is not subject to the encryptor's default minimum password length, because the
    /// three parts are validated by the caller. Use the overload that takes <see cref="PasswordEncryptionOptions"/>
    /// to enforce one.
    /// </remarks>
    public SuperCrypt(string codePhrase, string password, int pin)
        : this(codePhrase, password, pin, new PasswordEncryptionOptions { MinPasswordLength = 1 })
    {
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="SuperCrypt"/> class.
    /// </summary>
    /// <param name="codePhrase">
    /// A string containing the code phrase value.
    /// </param>
    /// <param name="password">
    /// A string containing the password value.
    /// </param>
    /// <param name="pin">
    /// An integer specifying the pin value.
    /// </param>
    /// <param name="options">
    /// The key derivation and password settings to use.
    /// </param>
    public SuperCrypt(string codePhrase, string password, int pin, PasswordEncryptionOptions options)
    {
        ArgumentNullException.ThrowIfNull(codePhrase);
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(options);

        _encryptor = new PasswordEncryptor(options);
        _codePhrase = new SecureString(codePhrase);
        _password = new SecureString(password);
        _pin = pin;
    }
    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
    /// <b>false</b> to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (!IsDisposed && disposing)
        {
            _codePhrase?.Dispose();
            _password?.Dispose();
            _pin = 0;
        }

        _codePhrase = null;
        _password = null;
        _pin = null;

        base.Dispose(disposing);
    }
    /// <summary>
    /// Decrypts the provided data.
    /// </summary>
    /// <param name="originalData">
    /// A byte array containing the encrypted data - must be a result of this class' <see cref="Encrypt(byte[])"/> method,
    /// or of the legacy format written by older versions.
    /// </param>
    /// <returns>
    /// A byte array containing the decrypted data value, or <b>null</b> if this instance has been disposed.
    /// </returns>
    /// <exception cref="EncryptedDataException">
    /// The data is in the current format and the secrets are wrong, or the data was altered or is malformed.
    /// </exception>
    public byte[]? Decrypt(byte[] originalData)
    {
        ArgumentNullException.ThrowIfNull(originalData);

        if (_codePhrase == null || _password == null || _pin == null)
        {
            return null;
        }

        var secret = BuildSecret();
        try
        {
            return _encryptor.Decrypt(originalData, secret);
        }
        catch (EncryptedDataException ex) when (ex.Error != EncryptedDataError.AuthenticationFailed)
        {
            // Not the current format. Legacy AES-CBC output is always a whole number of 16-byte blocks.
            if (originalData.Length == 0 || originalData.Length % 16 != 0)
            {
                throw;
            }

            try
            {
                return DecryptLegacy(originalData);
            }
            catch (Exception legacyException) when (legacyException is CryptographicException or InvalidDataException)
            {
                // Report why the current format failed; it is the more informative error.
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex).Throw();
                throw;
            }
        }
        finally
        {
            Wipe(secret);
        }
    }
    /// <summary>
    /// Decrypts data written in the legacy unauthenticated AES-CBC format. Kept only so existing data
    /// can be read; it is never used to write.
    /// </summary>
    /// <param name="originalData">A byte array containing legacy encrypted data.</param>
    /// <returns>A byte array containing the decrypted data value.</returns>
    private byte[]? DecryptLegacy(byte[] originalData)
    {
        byte[]? decryptedData = null;

        if (_codePhrase != null && _password != null && _pin != null)
        {
            // Create the key information from the provided data content.
            //
            // Use Rfc2898DeriveBytes to create a 48-byte set of key data (32 byte key, 16 byte IV).
            byte[] derivedDataA = PasswordKeyCreator.CreatePrimaryKeyData(
                _codePhrase.ToString()!,
                _password.ToString()!);

            // Splice the bits of the derived data to create an new key set (32 byte key, 16 byte IV).
            byte[]? splicedData = BitSplicer.SpliceBits(derivedDataA);
            if (splicedData != null)
            {
                byte[]? derivedDataB = PasswordKeyCreator.CreateKeyVariant(splicedData);

                // XOR the derived data with the PIN value - and create a new key variant.
                byte[] derivedDataC = PasswordKeyCreator.CreateKeyVariant(CryptoUtil.XorByteArray(derivedDataB, _pin.Value));

                // Create the AES provider instances with the key data.
                AesProvider providerA = new();
                providerA.SetKeyIV(derivedDataA[0..32], derivedDataA[32..48]);

                AesProvider providerB = new();
                providerB.SetKeyIV(derivedDataB[0..32], derivedDataB[32..48]);

                AesProvider providerC = new();
                providerC.SetKeyIV(derivedDataC[0..32], derivedDataC[32..48]);

                // Decrypt the second encryption layer of the data content in reverse order from Encrypt().
                //
                // Decrypt the data using each provider in sequence.
                byte[] stateA = providerA.Decrypt(originalData)!;
                byte[] stateB = providerB.Decrypt(stateA)!;
                byte[] stateC = providerC.Decrypt(stateB)!;

                // Un-splice the bits.
                byte[] stateD = BitSplicer.UnSpliceBits(stateC)!;

                // Decrypt the data content in reverse order from Encrypt().
                byte[] stateE = providerC.Decrypt(stateD)!;
                byte[] stateF = providerB.Decrypt(stateE)!;
                decryptedData = providerA.Decrypt(stateF)!;

                // Dispose of the providers and clear memory.
                providerC.Dispose();
                providerB.Dispose();
                providerA.Dispose();
                CryptoUtil.SecureClear(stateA);
                CryptoUtil.SecureClear(stateB);
                CryptoUtil.SecureClear(stateC);
                CryptoUtil.SecureClear(stateD);
                CryptoUtil.SecureClear(stateE);
                CryptoUtil.SecureClear(stateF);
                CryptoUtil.SecureClear(derivedDataA);
                CryptoUtil.SecureClear(derivedDataB);
                CryptoUtil.SecureClear(derivedDataC);
            }
        }

        return decryptedData;
    }
    /// <summary>
    /// Decrypts the provided data to a string value.
    /// </summary>
    /// <param name="originalData">
    /// A byte array containing the encrypted data - must be a result of this class' <see cref="Encrypt(byte[])"/> method.
    /// </param>
    /// <returns>
    /// A string containing the decrypted data value.
    /// </returns>
    public string? DecryptAsString(byte[] originalData)
    {
        string? decoded = null;

        byte[]? decrypted = Decrypt(originalData);
        if (decrypted != null)
        {
            decoded = Encoding.UTF8.GetString(decrypted);
            ByteArrayUtil.Clear(decrypted);
        }
        return decoded;
    }
    /// <summary>
    /// Encrypts the provided data.
    /// </summary>
    /// <param name="originalData">
    /// A byte array containing the original data.
    /// </param>
    /// <returns>
    /// A byte array containing the encrypted data value.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// The combined secret is shorter than the configured minimum length or contains invalid characters.
    /// </exception>
    public byte[]? Encrypt(byte[] originalData)
    {
        ArgumentNullException.ThrowIfNull(originalData);

        if (_codePhrase == null || _password == null || _pin == null)
        {
            return null;
        }

        var secret = BuildSecret();
        try
        {
            return _encryptor.Encrypt(originalData, secret);
        }
        finally
        {
            Wipe(secret);
        }
    }
    /// <summary>
    /// Combines the code phrase, password, and PIN into one password, in a pinned buffer the caller must wipe.
    /// </summary>
    /// <remarks>
    /// Each text part is length-prefixed so that different (code phrase, password) pairs never produce the
    /// same combined value.
    /// </remarks>
    private char[] BuildSecret()
    {
        var codePhrase = _codePhrase!.Value ?? string.Empty;
        var password = _password!.Value ?? string.Empty;
        var pin = _pin!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var prefixA = codePhrase.Length.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var prefixB = password.Length.ToString(System.Globalization.CultureInfo.InvariantCulture);

        var length = prefixA.Length + 1 + codePhrase.Length + 1 + prefixB.Length + 1 + password.Length + 1 + pin.Length;
        var secret = GC.AllocateArray<char>(length, pinned: true);
        var position = 0;
        Append(secret, ref position, prefixA);
        Append(secret, ref position, ":");
        Append(secret, ref position, codePhrase);
        Append(secret, ref position, "|");
        Append(secret, ref position, prefixB);
        Append(secret, ref position, ":");
        Append(secret, ref position, password);
        Append(secret, ref position, "|");
        Append(secret, ref position, pin);
        return secret;
    }
    private static void Append(char[] destination, ref int position, string value)
    {
        value.CopyTo(0, destination, position, value.Length);
        position += value.Length;
    }
    private static void Wipe(char[] secret)
    {
        CryptographicOperations.ZeroMemory(MemoryMarshal.AsBytes(secret.AsSpan()));
    }
    /// <summary>
    /// Encrypts the provided data.
    /// </summary>
    /// <param name="originalData">
    /// A string containing the original data.
    /// </param>
    /// <returns>
    /// A byte array containing the encrypted data value.
    /// </returns>
    public byte[]? Encrypt(string originalData)
    {
        ArgumentNullException.ThrowIfNull(originalData);
        var bytes = Encoding.UTF8.GetBytes(originalData);
        try
        {
            return Encrypt(bytes);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(bytes);
        }
    }
}