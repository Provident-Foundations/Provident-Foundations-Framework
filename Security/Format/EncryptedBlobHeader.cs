using System.Buffers.Binary;
using System.Security.Cryptography;
using Provident.Foundations.Security.KeyDerivation;

namespace Provident.Foundations.Security.Format;

/// <summary>
/// The clear header at the start of every encrypted blob.
/// </summary>
/// <remarks>
/// Layout (integers big-endian): <c>[version:1][memoryKiB:4][passes:4][lanes:1][salt:16]</c>. The header
/// is needed before decryption to derive the keys, and is authenticated as AES-GCM associated data.
/// </remarks>
internal sealed class EncryptedBlobHeader
{
    /// <summary>The format version this code writes and reads.</summary>
    public const byte CURRENT_VERSION = 3;

    /// <summary>The salt length, in bytes.</summary>
    public const int SALT_SIZE = 16;

    /// <summary>The header length, in bytes.</summary>
    public const int SIZE = 1 + 4 + 4 + 1 + SALT_SIZE;

    private readonly byte[] _salt;

    private EncryptedBlobHeader(Argon2idParameters cost, byte[] salt)
    {
        Cost = cost;
        _salt = salt;
    }

    /// <summary>The Argon2id cost used to derive the keys.</summary>
    public Argon2idParameters Cost { get; }

    /// <summary>The random salt.</summary>
    public ReadOnlySpan<byte> Salt => _salt;

    /// <summary>Creates a header for a new encryption, with a fresh random salt.</summary>
    public static EncryptedBlobHeader CreateNew(Argon2idParameters cost) =>
        new(cost, RandomNumberGenerator.GetBytes(SALT_SIZE));

    /// <summary>
    /// Reads and validates the header at the start of <paramref name="blob"/>.
    /// </summary>
    /// <param name="blob">The encrypted blob (only the first <see cref="SIZE"/> bytes are read).</param>
    /// <param name="limits">The cost settings to accept.</param>
    /// <exception cref="EncryptedDataException">
    /// The blob is too short, has an unsupported version, or its cost is outside <paramref name="limits"/>.
    /// </exception>
    public static EncryptedBlobHeader Read(ReadOnlySpan<byte> blob, Argon2idLimits limits)
    {
        if (blob.Length < SIZE)
        {
            throw new EncryptedDataException(EncryptedDataError.Malformed, "Encrypted data is too short.");
        }

        if (blob[0] != CURRENT_VERSION)
        {
            throw new EncryptedDataException(EncryptedDataError.UnsupportedVersion,
                $"Unsupported format version {blob[0]}.");
        }

        var cost = new Argon2idParameters(
            MemoryKiB: BinaryPrimitives.ReadInt32BigEndian(blob.Slice(1, 4)),
            Passes: BinaryPrimitives.ReadInt32BigEndian(blob.Slice(5, 4)),
            Lanes: blob[9]);
        if (!limits.Allows(cost))
        {
            throw new EncryptedDataException(EncryptedDataError.CostOutOfRange,
                "Key derivation cost settings are outside the allowed range.");
        }

        return new EncryptedBlobHeader(cost, blob.Slice(10, SALT_SIZE).ToArray());
    }

    /// <summary>Writes the header to the first <see cref="SIZE"/> bytes of <paramref name="destination"/>.</summary>
    public void WriteTo(Span<byte> destination)
    {
        destination[0] = CURRENT_VERSION;
        BinaryPrimitives.WriteInt32BigEndian(destination.Slice(1, 4), Cost.MemoryKiB);
        BinaryPrimitives.WriteInt32BigEndian(destination.Slice(5, 4), Cost.Passes);
        destination[9] = checked((byte)Cost.Lanes);
        _salt.CopyTo(destination.Slice(10, SALT_SIZE));
    }
}
