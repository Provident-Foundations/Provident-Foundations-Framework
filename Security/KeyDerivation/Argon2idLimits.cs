namespace Provident.Foundations.Security.KeyDerivation;

/// <summary>
/// The range of Argon2id cost settings that may be used to encrypt, or accepted from encrypted data.
/// </summary>
/// <remarks>
/// The minimums refuse data deliberately encrypted with a weak (cheap to crack) cost. The maximums stop
/// forged data from making decryption stall or exhaust memory. The defaults accept both RFC 9106
/// recommended options (<see cref="Argon2idParameters.MaximumMemory"/> and
/// <see cref="Argon2idParameters.LowMemory"/>) and nothing weaker.
/// </remarks>
public sealed record Argon2idLimits
{
    /// <summary>The default limits.</summary>
    public static Argon2idLimits Default { get; } = new();

    /// <summary>Minimum memory, in KiB. Default: 64 MiB.</summary>
    public int MinMemoryKiB { get; init; } = 64 * 1024;

    /// <summary>Maximum memory, in KiB. Default: 2 GiB.</summary>
    public int MaxMemoryKiB { get; init; } = 2 * 1024 * 1024;

    /// <summary>Minimum memory multiplied by passes, in KiB. Default: 64 MiB x 3 passes.</summary>
    public long MinWorkKiB { get; init; } = 64L * 1024 * 3;

    /// <summary>Maximum memory multiplied by passes, in KiB. Default: 2 GiB x 6 passes.</summary>
    public long MaxWorkKiB { get; init; } = 2L * 1024 * 1024 * 6;

    /// <summary>Maximum number of passes. Default: 10.</summary>
    public int MaxPasses { get; init; } = 10;

    /// <summary>Maximum number of lanes. Default: 16.</summary>
    public int MaxLanes { get; init; } = 16;

    /// <summary>Returns whether <paramref name="cost"/> is within these limits.</summary>
    public bool Allows(Argon2idParameters cost) =>
        cost.MemoryKiB >= MinMemoryKiB && cost.MemoryKiB <= MaxMemoryKiB &&
        cost.Passes >= 1 && cost.Passes <= MaxPasses &&
        cost.Lanes >= 1 && cost.Lanes <= MaxLanes && cost.Lanes <= byte.MaxValue &&
        cost.WorkKiB >= MinWorkKiB && cost.WorkKiB <= MaxWorkKiB &&
        cost.MemoryKiB >= 8 * cost.Lanes;
}
