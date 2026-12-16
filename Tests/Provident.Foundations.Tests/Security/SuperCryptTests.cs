using Provident.Foundations.Security;
using Provident.Foundations.Security.KeyDerivation;
using Xunit;

namespace Provident.Foundations.Tests.Security;

public class SuperCryptTests
{
    private static readonly PasswordEncryptionOptions FastOptions = new()
    {
        Cost = Argon2idParameters.LowMemory,
        MinPasswordLength = 1,
    };

    [Fact]
    public void Encrypt_and_decrypt_round_trip_using_authenticated_format()
    {
        using SuperCrypt crypt = new SuperCrypt("code phrase", "password", 1234, FastOptions);
        byte[] original = [1, 2, 3, 4, 5, 6, 7];

        byte[]? encrypted = crypt.Encrypt(original);

        Assert.NotNull(encrypted);
        Assert.Equal(3, encrypted[0]);
        Assert.Equal(original, crypt.Decrypt(encrypted));
    }

    [Fact]
    public void String_round_trip_preserves_non_ascii_text()
    {
        using SuperCrypt crypt = new SuperCrypt("code phrase", "password", 1234, FastOptions);

        byte[]? encrypted = crypt.Encrypt("héllo wörld");

        Assert.NotNull(encrypted);
        Assert.Equal("héllo wörld", crypt.DecryptAsString(encrypted));
    }

    [Fact]
    public void Wrong_pin_or_altered_data_fails_authentication()
    {
        byte[]? encrypted;
        using (SuperCrypt crypt = new SuperCrypt("code phrase", "password", 1234, FastOptions))
        {
            encrypted = crypt.Encrypt("secret");
        }
        Assert.NotNull(encrypted);

        using SuperCrypt wrongPin = new SuperCrypt("code phrase", "password", 1235, FastOptions);
        EncryptedDataException wrong = Assert.Throws<EncryptedDataException>(() => wrongPin.Decrypt(encrypted));
        Assert.Equal(EncryptedDataError.AuthenticationFailed, wrong.Error);

        encrypted[^1] ^= 1;
        using SuperCrypt correct = new SuperCrypt("code phrase", "password", 1234, FastOptions);
        Assert.Throws<EncryptedDataException>(() => correct.Decrypt(encrypted));
    }

    [Fact]
    public void Code_phrase_and_password_boundaries_are_not_ambiguous()
    {
        byte[]? encrypted;
        using (SuperCrypt crypt = new SuperCrypt("ab", "cd", 1, FastOptions))
        {
            encrypted = crypt.Encrypt("secret");
        }
        Assert.NotNull(encrypted);

        using SuperCrypt shifted = new SuperCrypt("abc", "d", 1, FastOptions);
        Assert.Throws<EncryptedDataException>(() => shifted.Decrypt(encrypted));
    }
}
