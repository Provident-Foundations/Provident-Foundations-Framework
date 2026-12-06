using Provident.Foundations.Security;
using Xunit;

namespace Provident.Foundations.Tests.Security;

public class PasswordKeyCreatorTests
{
	[Fact]
	public void Primary_key_derivation_is_repeatable_and_sensitive_to_inputs()
	{
		byte[] array = PasswordKeyCreator.CreatePrimaryKeyData("user", "password");
		byte[] actual = PasswordKeyCreator.CreatePrimaryKeyData("user", "password");
		byte[] actual2 = PasswordKeyCreator.CreatePrimaryKeyData("other", "password");
		Assert.Equal(48, array.Length);
		Assert.Equal(array, actual);
		Assert.NotEqual(array, actual2);
		Assert.NotEqual(array, PasswordKeyCreator.CreateKeyVariant(array));
	}
}
