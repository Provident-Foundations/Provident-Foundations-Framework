using System.Buffers.Binary;
using System.Collections;
using System.Security.Cryptography;
using Provident.Foundations.Security.Obfuscation;

namespace Provident.Foundations.Security;

/// <summary>
/// Provides reversible bit shuffling for byte arrays and streams. Bit shuffling is obfuscation, not encryption.
/// </summary>
/// <remarks>
/// Use the keyed framed overloads for integrity checking. The legacy simple format is retained for
/// compatibility and does not provide authentication or confidentiality.
/// </remarks>
public static class BitSplicer
{
    /// <summary>The version byte written at the start of the framed format.</summary>
    public const byte FORMAT_VERSION = FramedBitSplicer.FORMAT_VERSION;

    /// <summary>The minimum key length, in bytes, when a key is supplied.</summary>
    public const int MIN_KEY_SIZE = FramedBitSplicer.MIN_KEY_SIZE;

    /// <summary>The number of data bytes in each full frame.</summary>
    public const int CHUNK_SIZE = FramedBitSplicer.CHUNK_SIZE;

    #region Framed Format
    /// <summary>Shuffles <paramref name="data"/> into the framed format.</summary>
    /// <param name="data">The data to shuffle. May be empty.</param>
    /// <param name="key">Empty for a public shuffle, or at least <see cref="MIN_KEY_SIZE"/> bytes of secret key material.</param>
    /// <returns>The framed, shuffled data.</returns>
    public static byte[] Splice(ReadOnlySpan<byte> data, ReadOnlySpan<byte> key = default) =>
        FramedBitSplicer.Instance.Shuffle(data, key);

    /// <summary>Restores data produced by <see cref="Splice(ReadOnlySpan{byte}, ReadOnlySpan{byte})"/>.</summary>
    /// <param name="splicedData">The framed, shuffled data.</param>
    /// <param name="key">The key used to splice the data (empty if none was used).</param>
    /// <returns>The original data.</returns>
    public static byte[] UnSplice(ReadOnlySpan<byte> splicedData, ReadOnlySpan<byte> key = default) =>
        FramedBitSplicer.Instance.Unshuffle(splicedData, key);

    /// <summary>Shuffles everything remaining in <paramref name="input"/> into <paramref name="output"/>.</summary>
    /// <param name="input">The readable stream to shuffle.</param>
    /// <param name="output">The writable stream to receive the shuffled data.</param>
    /// <param name="key">Empty for a public shuffle, or at least <see cref="MIN_KEY_SIZE"/> bytes of secret key material.</param>
    public static void Splice(Stream input, Stream output, ReadOnlySpan<byte> key = default) =>
        FramedBitSplicer.Instance.Shuffle(input, output, key);

    /// <summary>Restores framed data from <paramref name="input"/> into <paramref name="output"/>.</summary>
    /// <param name="input">The readable stream containing framed data.</param>
    /// <param name="output">The writable stream to receive the restored data.</param>
    /// <param name="key">The key used to splice the data (empty if none was used).</param>
    public static void UnSplice(Stream input, Stream output, ReadOnlySpan<byte> key = default) =>
        FramedBitSplicer.Instance.Unshuffle(input, output, key);

    #endregion

    #region Public Static Methods / Functions
    /// <summary>Splices the bits using the simple, length-prefixed compatibility format.</summary>
    /// <param name="original">The data to obfuscate.</param>
    /// <returns>The spliced data, or <see langword="null"/> if <paramref name="original"/> is null.</returns>
    public static byte[]? SpliceBits(byte[]? original) => original is null ? null : SpliceBits(original.AsSpan());

    /// <summary>Splices the bits using the simple, length-prefixed compatibility format.</summary>
    /// <param name="original">The data to obfuscate. May be empty.</param>
    /// <returns>The spliced data.</returns>
    public static byte[] SpliceBits(ReadOnlySpan<byte> original)
    {
        var paddedLength = checked(sizeof(int) + original.Length + (original.Length & 1));
        var buffer = new byte[paddedLength];
        BinaryPrimitives.WriteInt32LittleEndian(buffer, original.Length);
        original.CopyTo(buffer.AsSpan(sizeof(int)));

        try
        {
            var result = new byte[paddedLength];
            EvenOddBits.Split(buffer, result);
            return result;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(buffer);
        }
    }
    /// <summary>Restores data produced by the simple-format splice.</summary>
    /// <param name="splicedData">The simple-format spliced data.</param>
    /// <returns>The original data, or <see langword="null"/> if <paramref name="splicedData"/> is null.</returns>
    /// <exception cref="InvalidDataException">The data is truncated or its embedded length is invalid.</exception>
    public static byte[]? UnSpliceBits(byte[]? splicedData) =>
        splicedData is null ? null : UnSpliceBits(splicedData.AsSpan());

    /// <summary>Restores data produced by the simple-format splice.</summary>
    /// <param name="splicedData">The simple-format spliced data.</param>
    /// <returns>The original data.</returns>
    /// <exception cref="InvalidDataException">The data is truncated or its embedded length is invalid.</exception>
    public static byte[] UnSpliceBits(ReadOnlySpan<byte> splicedData)
    {
        if (splicedData.Length < sizeof(int) || (splicedData.Length & 1) != 0)
        {
            throw new InvalidDataException("Spliced data has an invalid length.");
        }

        var buffer = new byte[splicedData.Length];
        try
        {
            EvenOddBits.Merge(splicedData, buffer);
            var length = BinaryPrimitives.ReadInt32LittleEndian(buffer);
            if (length < 0 || (long)sizeof(int) + length + (length & 1) != buffer.Length)
            {
                throw new InvalidDataException("Spliced data length does not match its size.");
            }
            return buffer.AsSpan(sizeof(int), length).ToArray();
        }
        finally
        {
            CryptographicOperations.ZeroMemory(buffer);
        }
    }
    #endregion

    #region Private Static Methods / Functions

    /// <summary>
    /// Creates an even length byte array from the original array.
    /// </summary>
    /// <param name="original">
    /// The original byte array.
    /// </param>
    /// <returns>
    /// A byte array of event length prefixed with a 32-bit length indicator.
    /// </returns>
    private static byte[]? CreateEvenLengthByteArray(byte[]? original)
    {
        byte[]? returnValue = null;

        if (original != null)
        {
            var stream = new MemoryStream(original.Length + 4);
            var writer = new BinaryWriter(stream);

            // Write the length.
            writer.Write(original.Length);

            // Write the original array.
            writer.Write(original);

            // If the original array's length is an odd number, add an extra byte.
            if (original.Length % 2 != 0)
            {
                writer.Write((byte)0);
            }

            writer.Flush();

            // Get the array to return.
            returnValue = stream.ToArray();

            // Close and return.
            writer.Close();
            stream.Close();
        }
        return returnValue;
    }
    /// <summary>
    /// Reads the byte array and returns the original content.
    /// </summary>
    /// <param name="source">The byte array containing the source data.
    /// </param>
    /// <returns>
    /// A byte array containing the original data.
    /// </returns>
    private static byte[]? ReadOriginalArray(byte[]? source)
    {
        byte[]? returnArray = null;

        if (source != null)
        {
            using var stream = new MemoryStream(source);
            using var reader = new BinaryReader(stream);

            // Validate the embedded length against the actual size before allocating for it.
            var length = reader.ReadInt32();
            if (length < 0 || (long)sizeof(int) + length + (length & 1) != source.Length)
            {
                throw new InvalidDataException("Spliced data length does not match its size.");
            }

            returnArray = source.AsSpan(sizeof(int), length).ToArray();
        }
        return returnArray;
    }

    /// <summary>
    /// Splits the content of the original bit array into the two parts.
    /// </summary>
    /// <param name="originalBitList">The <see cref="BitArray" /> containing the bits for the original data.</param>
    /// <param name="leftBitList">The <see cref="BitArray" /> to contain the odd-number bits.</param>
    /// <param name="rightBitList">The <see cref="BitArray" /> to contain the even-number bits.</param>
    private static void SplitBits(BitArray? originalBitList, BitArray? leftBitList, BitArray? rightBitList)
    {
        if (originalBitList != null && leftBitList != null &&
            rightBitList != null)
        {
            var arrayIndex = 0;
            var length = originalBitList.Length;

            for (var count = 0; count < length; count += 2)
            {
                // Copy the bits (0, 2, 4, 6, etc.) to the left-side array.
                leftBitList[arrayIndex] = originalBitList[count];

                // Copy the bits (1, 3, 5, 7, etc.) to the right-side array.
                rightBitList[arrayIndex] = originalBitList[count + 1];
                arrayIndex++;
            }
        }
    }
    /// <summary>
    /// Merges the two bit arrays into a single array.
    /// </summary>
    /// <param name="leftBitList">The left bit list containing the odd-numbered bits of the data.</param>
    /// <param name="rightBitList">The right bit list containing the even-numbered bits of the data.</param>
    /// <returns>
    /// A <see cref="BitArray"/> instance containing the re-ordered bits.
    /// </returns>
    private static BitArray? MergeBits(BitArray? leftBitList, BitArray? rightBitList)
    {
        BitArray? returnArray = null;
        if (leftBitList != null && rightBitList != null)
        {
            var length = leftBitList.Length;
            returnArray = new BitArray(length * 2);

            var arrayIndex = 0;
            for (var count = 0; count < length; count++)
            {
                // Merge from the left side (0, 2, 4, 6, etc.) bits...
                returnArray[arrayIndex] = leftBitList[count];

                // Merge from the right side (1, 3, 5, 7, etc.) bits...
                returnArray[arrayIndex + 1] = rightBitList[count];
                arrayIndex += 2;
            }
        }
        return returnArray;
    }
    /// <summary>
    /// Recombines the provided <see cref="BitArray"/>s into a single byte array.
    /// </summary>
    /// <param name="leftBitList">
    /// The <see cref="BitArray"/> containing the bits for the first half of the byte array.
    /// </param>
    /// <param name="rightBitList">
    /// The <see cref="BitArray"/> containing the bits for the second half of the byte array.
    /// </param>
    /// <param name="size">The total size of the resulting array.
    /// </param>
    /// <returns>
    /// A byte array containing the bytes.
    /// </returns>
    private static byte[] RecombineBitArrays(BitArray? leftBitList, BitArray? rightBitList, int size)
    {
        // Copy the data out of the bit arrays into a byte array.
        var returnData = new byte[size];
        if (leftBitList != null && rightBitList != null)
        {
            leftBitList.CopyTo(returnData, 0);
            rightBitList.CopyTo(returnData, size / 2);
        }
        return returnData;
    }

    /// <summary>
    /// Gets a <see cref="BitArray"/> for the specified portion of the byte array.
    /// </summary>
    /// <param name="splicedData">
    /// The byte array containing the source information.
    /// </param>
    /// <param name="index">The index at which to start reading bytes.</param>
    /// <param name="length">The number of bytes to read and copy.</param>
    /// <returns>
    /// A <see cref="BitArray"/> instance containing the bits.
    /// </returns>
    private static BitArray GetBits(byte[]? splicedData, int index, int length)
    {
        var subBytes = new byte[length];
        if (splicedData != null)
        {
            Array.Copy(splicedData, index, subBytes, 0, length);
        }

        return new BitArray(subBytes);
    }
    #endregion
}