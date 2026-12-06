using Provident.Foundations.Security.KeyDerivation;

namespace Provident.Foundations.Security;

/// <summary>Settings for <see cref="PasswordEncryptor"/>.</summary>
public sealed record PasswordEncryptionOptions
{
    /// <summary>
    /// The Argon2id cost used when encrypting. Default: <see cref="Argon2idParameters.MaximumMemory"/>
    /// (2 GiB, 1 pass, 4 lanes).
    /// </summary>
    public Argon2idParameters Cost { get; init; } = Argon2idParameters.MaximumMemory;

    /// <summary>
    /// The Argon2id cost settings accepted when decrypting; <see cref="Cost"/> must be within them. When
    /// decrypting data from untrusted sources, keep the maximums low: every decryption attempt costs the
    /// memory and time the data's header asks for, before the password can be checked.
    /// </summary>
    public Argon2idLimits Limits { get; init; } = Argon2idLimits.Default;

    /// <summary>
    /// Whether to force a garbage collection after each large key derivation so its working memory is
    /// returned to the operating system immediately. The collection briefly pauses every thread in the
    /// process; consider disabling it in services that decrypt untrusted data. Default: <c>true</c>.
    /// </summary>
    public bool ReleaseMemoryAfterKeyDerivation { get; init; } = true;

    /// <summary>
    /// The minimum password length, in characters (Unicode code points), required to encrypt.
    /// Not enforced when decrypting, so existing data stays readable. Default: 12.
    /// </summary>
    public int MinPasswordLength { get; init; } = 12;

    /// <summary>
    /// How long a caller waits for another key derivation in this process to finish before failing with a
    /// <see cref="TimeoutException"/>. Default: 2 minutes.
    /// </summary>
    public TimeSpan KeyDerivationQueueTimeout { get; init; } = TimeSpan.FromMinutes(2);

    /// <summary>Checks that the settings are consistent.</summary>
    /// <exception cref="ArgumentException">A setting is invalid, or <see cref="Cost"/> is outside <see cref="Limits"/>.</exception>
    internal void Validate()
    {
        ArgumentNullException.ThrowIfNull(Limits);
        if (!Limits.Allows(Cost))
        {
            throw new ArgumentException($"The encryption cost ({Cost}) is outside the configured limits.");
        }
        if (MinPasswordLength < 1)
        {
            throw new ArgumentException("The minimum password length must be at least 1.");
        }
        if ((KeyDerivationQueueTimeout <= TimeSpan.Zero && KeyDerivationQueueTimeout != Timeout.InfiniteTimeSpan) ||
            KeyDerivationQueueTimeout > TimeSpan.FromMilliseconds(int.MaxValue))
        {
            throw new ArgumentException(
                "The key derivation queue timeout must be positive or infinite, and finite values cannot exceed Int32.MaxValue milliseconds.");
        }
    }
}
