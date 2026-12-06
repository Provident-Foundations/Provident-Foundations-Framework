namespace Provident.Foundations.Security.KeyDerivation;

/// <summary>
/// Turns a password into key material using a deliberately slow, memory-hard function.
/// </summary>
internal interface IPasswordKeyDerivation
{
    /// <summary>
    /// Derives <paramref name="output"/>.Length bytes of key material from <paramref name="password"/>.
    /// </summary>
    /// <param name="password">The password.</param>
    /// <param name="salt">A random, per-encryption salt.</param>
    /// <param name="cost">The cost settings.</param>
    /// <param name="output">Receives the key material.</param>
    /// <exception cref="InsufficientMemoryException">The system cannot provide the memory the cost requires.</exception>
    void DeriveKey(ReadOnlySpan<char> password, ReadOnlySpan<byte> salt, Argon2idParameters cost, Span<byte> output);
}
