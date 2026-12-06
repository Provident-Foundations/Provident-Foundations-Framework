namespace Provident.Foundations.Security.Obfuscation;

/// <summary>
/// A reversible, keyed bit shuffle with built-in integrity checking. Obfuscation only: not encryption.
/// </summary>
internal interface IBitShuffler
{
    /// <summary>Shuffles <paramref name="data"/> under <paramref name="key"/>.</summary>
    byte[] Shuffle(ReadOnlySpan<byte> data, ReadOnlySpan<byte> key);

    /// <summary>Restores data from <see cref="Shuffle(ReadOnlySpan{byte}, ReadOnlySpan{byte})"/>.</summary>
    /// <exception cref="InvalidDataException">The data is malformed, corrupted or altered, or the key is wrong.</exception>
    byte[] Unshuffle(ReadOnlySpan<byte> shuffled, ReadOnlySpan<byte> key);

    /// <summary>
    /// Checks the structure of shuffled data without a key (cheap; verifies nothing cryptographically).
    /// </summary>
    /// <param name="shuffled">The shuffled data.</param>
    /// <param name="dataLength">The length the data would have once unshuffled.</param>
    /// <returns><c>false</c> if the data cannot possibly be valid.</returns>
    bool TryGetUnshuffledLength(ReadOnlySpan<byte> shuffled, out long dataLength);

    /// <summary>Shuffles everything remaining in <paramref name="input"/> into <paramref name="output"/>.</summary>
    void Shuffle(Stream input, Stream output, ReadOnlySpan<byte> key);

    /// <summary>Restores shuffled data from <paramref name="input"/> into <paramref name="output"/>.</summary>
    /// <exception cref="InvalidDataException">The data is malformed, corrupted or altered, or the key is wrong.</exception>
    void Unshuffle(Stream input, Stream output, ReadOnlySpan<byte> key);
}
