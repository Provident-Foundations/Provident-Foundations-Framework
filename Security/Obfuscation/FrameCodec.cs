using System.Buffers.Binary;
using System.Security.Cryptography;

namespace Provident.Foundations.Security.Obfuscation;

/// <summary>
/// Shuffles and tags (or verifies and restores) individual frames of one framed BitSplicer stream.
/// </summary>
/// <remarks>
/// Per chunk, encoding applies three bit permutations driven by an AES-CTR keystream unique to the
/// stream and chunk index: (1) the even/odd bit split, (2) a Fisher-Yates byte permutation, and
/// (3) a rotation of each byte by 0-7 bits. The HMAC-SHA256 tag (truncated to 16 bytes) covers the
/// header, chunk index, final-frame flag and shuffled bytes, and is checked before decoding.
/// </remarks>
internal sealed class FrameCodec : IDisposable
{
    private const int KEYSTREAM_BYTES_PER_DATA_BYTE = 5;
    private const int AES_BLOCK_SIZE = 16;
    private const int MAX_KEYSTREAM_SIZE =
        (FramedBitSplicer.CHUNK_SIZE * KEYSTREAM_BYTES_PER_DATA_BYTE + AES_BLOCK_SIZE - 1) / AES_BLOCK_SIZE * AES_BLOCK_SIZE;
    private const int SUBKEY_SIZE = 32;

    private static readonly byte[] ShuffleKeyInfo = "BitSplicer v2 shuffle"u8.ToArray();
    private static readonly byte[] TagKeyInfo = "BitSplicer v2 tag"u8.ToArray();

    private readonly Aes _keystreamCipher;
    private readonly IncrementalHash _tagHash;
    private readonly byte[] _header;
    private readonly byte[] _counterBlocks = new byte[MAX_KEYSTREAM_SIZE];
    private readonly byte[] _keystream = new byte[MAX_KEYSTREAM_SIZE];
    private readonly byte[] _work = new byte[FramedBitSplicer.CHUNK_SIZE];

    /// <summary>Derives this stream's subkeys from the key and the header's stream ID.</summary>
    /// <param name="key">The caller's key (may be empty for the public shuffle).</param>
    /// <param name="header">The stream header: <c>[version:1][streamId:16]</c>.</param>
    public FrameCodec(ReadOnlySpan<byte> key, ReadOnlySpan<byte> header)
    {
        _header = header.ToArray();
        var streamId = header[1..];

        Span<byte> shuffleKey = stackalloc byte[SUBKEY_SIZE];
        Span<byte> tagKey = stackalloc byte[SUBKEY_SIZE];
        try
        {
            HKDF.DeriveKey(HashAlgorithmName.SHA256, key, shuffleKey, streamId, ShuffleKeyInfo);
            HKDF.DeriveKey(HashAlgorithmName.SHA256, key, tagKey, streamId, TagKeyInfo);

            _keystreamCipher = Aes.Create();
            _keystreamCipher.SetKey(shuffleKey);
            _tagHash = IncrementalHash.CreateHMAC(HashAlgorithmName.SHA256, tagKey);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(shuffleKey);
            CryptographicOperations.ZeroMemory(tagKey);
        }
    }

    /// <summary>Shuffles <paramref name="chunk"/> and writes it, followed by its tag, to <paramref name="frame"/>.</summary>
    public void Encode(ReadOnlySpan<byte> chunk, Span<byte> frame, long index, bool isFinal)
    {
        var count = chunk.Length;
        var data = frame[..count];
        var keystream = GenerateKeystream(index, count);

        var evenCount = count & ~1;
        EvenOddBits.Split(chunk[..evenCount], data);
        if (evenCount != count)
        {
            data[evenCount] = chunk[evenCount];
        }

        for (var position = count - 1; position > 0; position--)
        {
            var other = SwapIndex(keystream, position);
            (data[position], data[other]) = (data[other], data[position]);
        }

        var rotations = keystream.Slice(4 * count, count);
        for (var position = 0; position < count; position++)
        {
            data[position] = RotateLeft(data[position], rotations[position] & 7);
        }

        ComputeTag(data, index, isFinal, frame.Slice(count, FramedBitSplicer.TAG_SIZE));
    }

    /// <summary>Verifies <paramref name="frame"/>'s tag, then restores its data into <paramref name="chunk"/>.</summary>
    /// <remarks>
    /// The frame's data is copied into a private buffer first, and both the check and the decoding use that
    /// copy, so a caller's buffer changed by another thread mid-call cannot pass the check with one content
    /// and be decoded with another.
    /// </remarks>
    /// <exception cref="InvalidDataException">The tag does not match.</exception>
    public void Decode(ReadOnlySpan<byte> frame, Span<byte> chunk, long index, bool isFinal)
    {
        var count = frame.Length - FramedBitSplicer.TAG_SIZE;
        var work = _work.AsSpan(0, count);
        frame[..count].CopyTo(work);

        Span<byte> expectedTag = stackalloc byte[FramedBitSplicer.TAG_SIZE];
        ComputeTag(work, index, isFinal, expectedTag);
        if (!CryptographicOperations.FixedTimeEquals(expectedTag, frame[count..]))
        {
            throw new InvalidDataException(
                "Spliced data is corrupted, truncated or altered, or the key is wrong.");
        }

        var keystream = GenerateKeystream(index, count);
        var rotations = keystream.Slice(4 * count, count);
        for (var position = 0; position < count; position++)
        {
            work[position] = RotateRight(work[position], rotations[position] & 7);
        }

        for (var position = 1; position < count; position++)
        {
            var other = SwapIndex(keystream, position);
            (work[position], work[other]) = (work[other], work[position]);
        }

        var evenCount = count & ~1;
        EvenOddBits.Merge(work[..evenCount], chunk);
        if (evenCount != count)
        {
            chunk[evenCount] = work[evenCount];
        }
    }

    public void Dispose()
    {
        CryptographicOperations.ZeroMemory(_counterBlocks);
        CryptographicOperations.ZeroMemory(_keystream);
        CryptographicOperations.ZeroMemory(_work);
        _keystreamCipher.Dispose();
        _tagHash.Dispose();
    }

    private ReadOnlySpan<byte> GenerateKeystream(long index, int count)
    {
        var length = (count * KEYSTREAM_BYTES_PER_DATA_BYTE + AES_BLOCK_SIZE - 1) / AES_BLOCK_SIZE * AES_BLOCK_SIZE;
        var counters = _counterBlocks.AsSpan(0, length);
        for (var block = 0; block < length / AES_BLOCK_SIZE; block++)
        {
            var counter = counters.Slice(block * AES_BLOCK_SIZE, AES_BLOCK_SIZE);
            BinaryPrimitives.WriteInt64LittleEndian(counter, index);
            BinaryPrimitives.WriteInt64LittleEndian(counter[8..], block);
        }

        var keystream = _keystream.AsSpan(0, length);
        _keystreamCipher.EncryptEcb(counters, keystream, PaddingMode.None);
        return keystream;
    }

    private static int SwapIndex(ReadOnlySpan<byte> keystream, int position)
    {
        var random = BinaryPrimitives.ReadUInt32LittleEndian(keystream.Slice(4 * position, 4));
        return (int)(((ulong)random * (uint)(position + 1)) >> 32);
    }

    private static byte RotateLeft(byte value, int amount) =>
        (byte)(((value << amount) | (value >> (8 - amount))) & 0xFF);

    private static byte RotateRight(byte value, int amount) =>
        (byte)(((value >> amount) | (value << (8 - amount))) & 0xFF);

    private void ComputeTag(ReadOnlySpan<byte> data, long index, bool isFinal, Span<byte> tag)
    {
        Span<byte> position = stackalloc byte[sizeof(long) + 1];
        BinaryPrimitives.WriteInt64LittleEndian(position, index);
        position[sizeof(long)] = isFinal ? (byte)1 : (byte)0;

        _tagHash.AppendData(_header);
        _tagHash.AppendData(position);
        _tagHash.AppendData(data);

        Span<byte> fullTag = stackalloc byte[SHA256.HashSizeInBytes];
        _tagHash.GetHashAndReset(fullTag);
        fullTag[..FramedBitSplicer.TAG_SIZE].CopyTo(tag);
    }
}
