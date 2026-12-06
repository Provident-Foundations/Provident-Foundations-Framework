using System.Security.Cryptography;

namespace Provident.Foundations.Security.Memory;

/// <summary>
/// A fixed-size buffer for key material, allocated on the pinned object heap so the garbage collector
/// never moves (and so never leaves stray copies of) its contents, and wiped on <see cref="Dispose"/>.
/// </summary>
internal sealed class SecretBuffer : IDisposable
{
    private byte[]? _buffer;

    /// <summary>Allocates a zero-filled, pinned buffer of <paramref name="length"/> bytes.</summary>
    public SecretBuffer(int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        _buffer = GC.AllocateArray<byte>(length, pinned: true);
    }

    /// <summary>The buffer's contents.</summary>
    /// <exception cref="ObjectDisposedException">The buffer has been disposed.</exception>
    public Span<byte> Span => Array;

    /// <summary>
    /// The underlying array, for APIs that only accept arrays. Never keep a reference to it beyond
    /// this buffer's lifetime.
    /// </summary>
    /// <exception cref="ObjectDisposedException">The buffer has been disposed.</exception>
    public byte[] Array => _buffer ?? throw new ObjectDisposedException(nameof(SecretBuffer));

    /// <summary>Wipes the contents.</summary>
    public void Dispose()
    {
        if (_buffer is not null)
        {
            CryptographicOperations.ZeroMemory(_buffer);
            _buffer = null;
        }
    }
}
