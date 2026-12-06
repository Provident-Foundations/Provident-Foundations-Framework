namespace Provident.Foundations.Security.KeyDerivation;

/// <summary>
/// The cost settings for one Argon2id run.
/// </summary>
/// <param name="MemoryKiB">Memory to use, in KiB.</param>
/// <param name="Passes">Number of passes over that memory.</param>
/// <param name="Lanes">Degree of parallelism (1-255).</param>
public readonly record struct Argon2idParameters(int MemoryKiB, int Passes, int Lanes)
{
    /// <summary>RFC 9106 section 4, first recommended option: 2 GiB, 1 pass, 4 lanes.</summary>
    public static Argon2idParameters MaximumMemory { get; } = new(2 * 1024 * 1024, 1, 4);

    /// <summary>RFC 9106 section 4, second recommended option: 64 MiB, 3 passes, 4 lanes.</summary>
    public static Argon2idParameters LowMemory { get; } = new(64 * 1024, 3, 4);

    /// <summary>The total work: memory multiplied by passes, in KiB.</summary>
    public long WorkKiB => (long)MemoryKiB * Passes;

    /// <inheritdoc />
    public override string ToString() => $"{MemoryKiB / 1024} MiB, {Passes} pass(es), {Lanes} lane(s)";
}
