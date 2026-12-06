using System.Security.Cryptography;

namespace Provident.Foundations.Security.Obfuscation;

/// <summary>
/// The framed BitSplicer format: keyed shuffle of 64 KiB chunks, each followed by an integrity tag.
/// </summary>
/// <remarks>
/// Layout: <c>[version:1][streamId:16]</c> followed by one or more frames of
/// <c>[shuffledChunk:n][tag:16]</c>. Every frame except the last holds exactly <see cref="CHUNK_SIZE"/>
/// bytes of data; the last holds 0 to <see cref="CHUNK_SIZE"/> - 1 bytes, so a stream cut at a frame
/// boundary is detected. The random stream ID makes each output different, even for identical input
/// and key. See <see cref="FrameCodec"/> for the per-chunk transform.
/// </remarks>
internal sealed class FramedBitSplicer : IBitShuffler
{
    public const byte FORMAT_VERSION = 2;
    public const int MIN_KEY_SIZE = 16;
    public const int CHUNK_SIZE = 64 * 1024;
    public const int TAG_SIZE = 16;

    private const int STREAM_ID_SIZE = 16;
    private const int HEADER_SIZE = 1 + STREAM_ID_SIZE;
    private const int FRAME_SIZE = CHUNK_SIZE + TAG_SIZE;

    /// <summary>The shared, stateless instance.</summary>
    public static FramedBitSplicer Instance { get; } = new();

    private FramedBitSplicer()
    {
    }

    /// <inheritdoc />
    public byte[] Shuffle(ReadOnlySpan<byte> data, ReadOnlySpan<byte> key)
    {
        ValidateKey(key);
        var frameCount = (long)data.Length / CHUNK_SIZE + 1;
        var outputLength = HEADER_SIZE + data.Length + frameCount * TAG_SIZE;
        if (outputLength > Array.MaxLength)
        {
            throw new ArgumentException("Data is too large for an array; use the Stream overload.", nameof(data));
        }

        var output = new byte[outputLength];
        WriteHeader(output.AsSpan(0, HEADER_SIZE));
        using var codec = new FrameCodec(key, output.AsSpan(0, HEADER_SIZE));
        int inputOffset = 0, outputOffset = HEADER_SIZE;
        for (long index = 0; ; index++)
        {
            var count = System.Math.Min(CHUNK_SIZE, data.Length - inputOffset);
            var isFinal = count < CHUNK_SIZE;
            codec.Encode(data.Slice(inputOffset, count), output.AsSpan(outputOffset, count + TAG_SIZE), index, isFinal);
            inputOffset += count;
            outputOffset += count + TAG_SIZE;
            if (isFinal)
            {
                return output;
            }
        }
    }

    /// <inheritdoc />
    public bool TryGetUnshuffledLength(ReadOnlySpan<byte> shuffled, out long dataLength)
    {
        dataLength = 0;
        if (shuffled.Length < HEADER_SIZE + TAG_SIZE || shuffled[0] != FORMAT_VERSION)
        {
            return false;
        }

        var bodyLength = shuffled.Length - HEADER_SIZE;
        var finalFrameLength = bodyLength % FRAME_SIZE;
        if (finalFrameLength < TAG_SIZE)
        {
            return false;
        }

        dataLength = (long)(bodyLength / FRAME_SIZE) * CHUNK_SIZE + finalFrameLength - TAG_SIZE;
        return true;
    }

    /// <inheritdoc />
    public byte[] Unshuffle(ReadOnlySpan<byte> shuffled, ReadOnlySpan<byte> key)
    {
        ValidateKey(key);
        if (shuffled.Length < HEADER_SIZE + TAG_SIZE)
        {
            throw new InvalidDataException("Spliced data is too short.");
        }

        var header = shuffled[..HEADER_SIZE];
        ValidateHeader(header);
        if (!TryGetUnshuffledLength(shuffled, out var dataLength))
        {
            throw new InvalidDataException("Spliced data is truncated.");
        }

        var body = shuffled[HEADER_SIZE..];
        var fullFrames = body.Length / FRAME_SIZE;
        var finalFrameLength = body.Length % FRAME_SIZE;
        var output = new byte[dataLength];
        try
        {
            using var codec = new FrameCodec(key, header);
            int inputOffset = 0, outputOffset = 0;
            for (long index = 0; ; index++)
            {
                var isFinal = index == fullFrames;
                var frameLength = isFinal ? finalFrameLength : FRAME_SIZE;
                var count = frameLength - TAG_SIZE;
                codec.Decode(body.Slice(inputOffset, frameLength), output.AsSpan(outputOffset, count), index, isFinal);
                inputOffset += frameLength;
                outputOffset += count;
                if (isFinal)
                {
                    return output;
                }
            }
        }
        catch
        {
            CryptographicOperations.ZeroMemory(output);
            throw;
        }
    }

    /// <inheritdoc />
    public void Shuffle(Stream input, Stream output, ReadOnlySpan<byte> key)
    {
        ValidateStreams(input, output);
        ValidateKey(key);
        Span<byte> header = stackalloc byte[HEADER_SIZE];
        WriteHeader(header);
        output.Write(header);

        var chunk = new byte[CHUNK_SIZE];
        var frame = new byte[FRAME_SIZE];
        try
        {
            using var codec = new FrameCodec(key, header);
            for (long index = 0; ; index++)
            {
                var count = input.ReadAtLeast(chunk, CHUNK_SIZE, throwOnEndOfStream: false);
                var isFinal = count < CHUNK_SIZE;
                codec.Encode(chunk.AsSpan(0, count), frame.AsSpan(0, count + TAG_SIZE), index, isFinal);
                output.Write(frame, 0, count + TAG_SIZE);
                if (isFinal)
                {
                    return;
                }
            }
        }
        finally
        {
            CryptographicOperations.ZeroMemory(chunk);
            CryptographicOperations.ZeroMemory(frame);
        }
    }

    /// <inheritdoc />
    public void Unshuffle(Stream input, Stream output, ReadOnlySpan<byte> key)
    {
        ValidateStreams(input, output);
        ValidateKey(key);
        Span<byte> header = stackalloc byte[HEADER_SIZE];
        if (input.ReadAtLeast(header, HEADER_SIZE, throwOnEndOfStream: false) < HEADER_SIZE)
        {
            throw new InvalidDataException("Spliced data is too short.");
        }
        ValidateHeader(header);

        var frame = new byte[FRAME_SIZE];
        var chunk = new byte[CHUNK_SIZE];
        try
        {
            using var codec = new FrameCodec(key, header);
            for (long index = 0; ; index++)
            {
                var frameLength = input.ReadAtLeast(frame, FRAME_SIZE, throwOnEndOfStream: false);
                if (frameLength < TAG_SIZE)
                {
                    throw new InvalidDataException("Spliced data is truncated.");
                }

                var isFinal = frameLength < FRAME_SIZE;
                var count = frameLength - TAG_SIZE;
                codec.Decode(frame.AsSpan(0, frameLength), chunk.AsSpan(0, count), index, isFinal);
                output.Write(chunk, 0, count);
                if (isFinal)
                {
                    return;
                }
            }
        }
        finally
        {
            CryptographicOperations.ZeroMemory(chunk);
            CryptographicOperations.ZeroMemory(frame);
        }
    }

    private static void WriteHeader(Span<byte> header)
    {
        header[0] = FORMAT_VERSION;
        RandomNumberGenerator.Fill(header.Slice(1, STREAM_ID_SIZE));
    }

    private static void ValidateHeader(ReadOnlySpan<byte> header)
    {
        if (header[0] != FORMAT_VERSION)
        {
            throw new InvalidDataException($"Unsupported spliced data format version {header[0]}.");
        }
    }

    private static void ValidateKey(ReadOnlySpan<byte> key)
    {
        if (key.Length is > 0 and < MIN_KEY_SIZE)
        {
            throw new ArgumentException($"The key must be empty or at least {MIN_KEY_SIZE} bytes.", nameof(key));
        }
    }

    private static void ValidateStreams(Stream input, Stream output)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        if (ReferenceEquals(input, output))
        {
            throw new ArgumentException("The input and output streams must be different instances.", nameof(output));
        }
        if (!input.CanRead)
        {
            throw new ArgumentException("The input stream is not readable.", nameof(input));
        }
        if (!output.CanWrite)
        {
            throw new ArgumentException("The output stream is not writable.", nameof(output));
        }
    }
}
