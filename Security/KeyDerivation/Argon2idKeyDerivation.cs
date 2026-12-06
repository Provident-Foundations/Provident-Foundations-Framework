using System.Runtime.CompilerServices;
using Isopoh.Cryptography.Argon2;
using Provident.Foundations.Security.Memory;
using Provident.Foundations.Security.Passwords;

namespace Provident.Foundations.Security.KeyDerivation;

/// <summary>
/// Argon2id key derivation (RFC 9106, version 0x13) that wipes its working memory and releases it promptly.
/// </summary>
/// <remarks>
/// <para>
/// Uses Isopoh.Cryptography.Argon2, which keeps the password copy, every working block and the output in
/// pinned arrays that it zeroes when disposed. The password is converted with <see cref="PasswordText"/>.
/// </para>
/// <para>
/// The working memory (up to 2 GiB) is managed memory, which the GC keeps reserved after use. To return it to
/// the operating system promptly, a blocking, aggressive full collection runs after each derivation of at
/// least <see cref="RELEASE_THRESHOLD_KIB"/> when enabled. This is for memory use only; secrecy does not
/// depend on it, because the memory is wiped first.
/// </para>
/// <para>
/// Derivations are serialized process-wide, so concurrent callers cannot multiply the peak memory. A caller
/// that waits longer than the queue timeout gets a <see cref="TimeoutException"/>.
/// </para>
/// </remarks>
internal sealed class Argon2idKeyDerivation : IPasswordKeyDerivation
{
    /// <summary>Working memory at or above which a collection runs after derivation.</summary>
    public const int RELEASE_THRESHOLD_KIB = 256 * 1024;

    private static readonly SemaphoreSlim OneAtATime = new(1, 1);

    private readonly bool _releaseMemory;
    private readonly TimeSpan _queueTimeout;

    /// <param name="releaseMemoryAfterUse">
    /// Whether to force a collection after large derivations to return memory to the operating system.
    /// </param>
    /// <param name="queueTimeout">
    /// How long to wait for another derivation to finish; <see cref="Timeout.InfiniteTimeSpan"/> to wait forever.
    /// </param>
    public Argon2idKeyDerivation(bool releaseMemoryAfterUse = true, TimeSpan? queueTimeout = null)
    {
        _releaseMemory = releaseMemoryAfterUse;
        _queueTimeout = queueTimeout ?? Timeout.InfiniteTimeSpan;
    }

    /// <inheritdoc />
    public void DeriveKey(ReadOnlySpan<char> password, ReadOnlySpan<byte> salt, Argon2idParameters cost, Span<byte> output)
    {
        using var passwordBytes = PasswordText.ToUtf8(password);
        EnsureMemoryAvailable(cost);

        if (!OneAtATime.Wait(_queueTimeout))
        {
            throw new TimeoutException("Timed out waiting for another key derivation to finish.");
        }

        try
        {
            Derive(passwordBytes, salt, cost, output);
        }
        catch (Exception ex) when (IsOutOfMemory(ex))
        {
            throw new InsufficientMemoryException(
                $"Key derivation could not allocate the {cost.MemoryKiB / 1024} MiB it needs.", ex);
        }
        finally
        {
            try
            {
                if (_releaseMemory && cost.MemoryKiB >= RELEASE_THRESHOLD_KIB)
                {
                    GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);
                }
            }
            finally
            {
                OneAtATime.Release();
            }
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Derive(SecretBuffer password, ReadOnlySpan<byte> salt, Argon2idParameters cost, Span<byte> output)
    {
        var config = new Argon2Config
        {
            Type = Argon2Type.HybridAddressing,
            Version = Argon2Version.Nineteen,
            Password = password.Array,
            Salt = salt.ToArray(),
            TimeCost = cost.Passes,
            MemoryCost = cost.MemoryKiB,
            Lanes = cost.Lanes,
            Threads = System.Math.Min(cost.Lanes, Environment.ProcessorCount),
            HashLength = output.Length,
            ClearPassword = true,
        };

        using var argon2 = new Argon2(config);
        using var hash = argon2.Hash();
        hash.Buffer.AsSpan(0, output.Length).CopyTo(output);
    }

    private static bool IsOutOfMemory(Exception ex) => ex switch
    {
        OutOfMemoryException => true,
        AggregateException aggregate => aggregate.Flatten().InnerExceptions.Any(IsOutOfMemory),
        _ => ex.InnerException is not null && IsOutOfMemory(ex.InnerException),
    };

    private static void EnsureMemoryAvailable(Argon2idParameters cost)
    {
        var requiredBytes = cost.MemoryKiB * 1024L;
        var availableBytes = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
        if (requiredBytes > availableBytes)
        {
            throw new InsufficientMemoryException(
                $"Key derivation needs {requiredBytes / (1024 * 1024)} MiB but only {availableBytes / (1024 * 1024)} MiB is available.");
        }
    }
}
