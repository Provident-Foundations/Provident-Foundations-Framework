namespace Provident.Foundations.Security.Obfuscation;

/// <summary>
/// Splits a buffer's bits by position: even-position bits to the first half, odd-position bits to the
/// second half. Bit <c>i</c> of a buffer is bit <c>i % 8</c> of byte <c>i / 8</c>, least-significant first.
/// </summary>
internal static class EvenOddBits
{
    private static readonly byte[] Unzip = BuildUnzipTable();
    private static readonly byte[] Zip = BuildZipTable();

    /// <summary>
    /// Moves the even-position bits of <paramref name="source"/> into the first half of
    /// <paramref name="destination"/> and the odd-position bits into the second half.
    /// </summary>
    /// <param name="source">The input; its length must be even.</param>
    /// <param name="destination">The output; at least as long as <paramref name="source"/>.</param>
    public static void Split(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        var halfLength = source.Length / 2;
        for (var index = 0; index < halfLength; index++)
        {
            var low = Unzip[source[2 * index]];
            var high = Unzip[source[2 * index + 1]];

            destination[index] = (byte)((low & 0x0F) | ((high << 4) & 0xF0));
            destination[halfLength + index] = (byte)((low >> 4) | (high & 0xF0));
        }
    }

    /// <summary>The inverse of <see cref="Split"/>.</summary>
    /// <param name="source">The split input; its length must be even.</param>
    /// <param name="destination">The output; at least as long as <paramref name="source"/>.</param>
    public static void Merge(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        var halfLength = source.Length / 2;
        for (var index = 0; index < halfLength; index++)
        {
            var even = source[index];
            var odd = source[halfLength + index];

            destination[2 * index] = Zip[(even & 0x0F) | ((odd & 0x0F) << 4)];
            destination[2 * index + 1] = Zip[(even >> 4) | (odd & 0xF0)];
        }
    }

    private static byte[] BuildUnzipTable()
    {
        var table = new byte[256];
        for (var value = 0; value < 256; value++)
        {
            int even = 0, odd = 0;
            for (var bit = 0; bit < 4; bit++)
            {
                even |= ((value >> (2 * bit)) & 1) << bit;
                odd |= ((value >> (2 * bit + 1)) & 1) << bit;
            }
            table[value] = (byte)(even | (odd << 4));
        }
        return table;
    }

    private static byte[] BuildZipTable()
    {
        var table = new byte[256];
        for (var value = 0; value < 256; value++)
        {
            table[Unzip[value]] = (byte)value;
        }
        return table;
    }
}
