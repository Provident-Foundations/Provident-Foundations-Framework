using System.Text;
using Provident.Foundations.Security.Memory;

namespace Provident.Foundations.Security.Passwords;

/// <summary>
/// Converts passwords to the exact bytes fed to key derivation, so that the same visible password always
/// gives the same key and different passwords never collapse into one.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>Unpaired surrogates (half of an emoji) and U+FFFD (the replacement character left by a failed
/// decode) are rejected, rather than silently becoming the same replacement character.</item>
/// <item>The text is normalized to Unicode NFC, so "é" typed as one character or as "e" plus a combining
/// accent gives the same key on every platform.</item>
/// <item>Encoding is strict UTF-8. Every intermediate copy lives in a <see cref="SecretBuffer"/>.</item>
/// </list>
/// </remarks>
internal static class PasswordText
{
    private const char REPLACEMENT_CHARACTER = '�';

    private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    /// <summary>Normalizes <paramref name="password"/> to NFC and encodes it as strict UTF-8.</summary>
    /// <returns>The password bytes; dispose to wipe them.</returns>
    /// <exception cref="ArgumentException">The password contains invalid characters.</exception>
    public static SecretBuffer ToUtf8(ReadOnlySpan<char> password)
    {
        Validate(password);

        if (password.IsNormalized(NormalizationForm.FormC))
        {
            return Encode(password);
        }

        var normalizedLength = password.GetNormalizedLength(NormalizationForm.FormC);
        using var normalized = new SecretBuffer(normalizedLength * sizeof(char));
        var chars = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, char>(normalized.Span);
        if (!password.TryNormalize(chars, out var written, NormalizationForm.FormC))
        {
            throw new ArgumentException("The password could not be normalized.", nameof(password));
        }
        return Encode(chars[..written]);
    }

    /// <summary>Counts the characters a person would see (Unicode code points), not UTF-16 units.</summary>
    /// <exception cref="ArgumentException">The password contains invalid characters.</exception>
    public static int CountCharacters(ReadOnlySpan<char> password)
    {
        Validate(password);
        if (password.IsNormalized(NormalizationForm.FormC))
        {
            return CountCodePoints(password);
        }

        var normalizedLength = password.GetNormalizedLength(NormalizationForm.FormC);
        using var normalized = new SecretBuffer(normalizedLength * sizeof(char));
        var chars = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, char>(normalized.Span);
        if (!password.TryNormalize(chars, out var written, NormalizationForm.FormC))
        {
            throw new ArgumentException("The password could not be normalized.", nameof(password));
        }
        return CountCodePoints(chars[..written]);
    }

    private static int CountCodePoints(ReadOnlySpan<char> password)
    {
        var count = 0;
        foreach (var _ in password.EnumerateRunes())
        {
            count++;
        }
        return count;
    }

    /// <summary>Rejects unpaired surrogates and the replacement character.</summary>
    /// <exception cref="ArgumentException">The password contains invalid characters.</exception>
    public static void Validate(ReadOnlySpan<char> password)
    {
        if (password.Contains(REPLACEMENT_CHARACTER))
        {
            throw new ArgumentException(
                "The password contains the Unicode replacement character (U+FFFD), which usually means it was damaged when read.",
                nameof(password));
        }

        foreach (var rune in password.EnumerateRunes())
        {
            if (rune.Value == REPLACEMENT_CHARACTER)
            {
                throw new ArgumentException(
                    "The password contains an incomplete character (an unpaired UTF-16 surrogate).", nameof(password));
            }
        }
    }

    private static SecretBuffer Encode(ReadOnlySpan<char> password)
    {
        var bytes = new SecretBuffer(StrictUtf8.GetByteCount(password));
        StrictUtf8.GetBytes(password, bytes.Span);
        return bytes;
    }
}
