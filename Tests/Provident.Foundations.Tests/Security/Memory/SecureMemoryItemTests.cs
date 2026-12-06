using Provident.Foundations.Security.Memory;
using Xunit;

namespace Provident.Foundations.Tests.Security.Memory;

public class SecureMemoryItemTests
{
	[Fact]
	public void SecureInt32_round_trips_values_and_clears_on_request()
	{
		using SecureInt32 secureInt = new SecureInt32(-1234567);
		Assert.False(secureInt.IsNull);
		Assert.Equal(4, secureInt.Length);
		Assert.Equal(-1234567, secureInt.Value);
		secureInt.ClearStorage();
		Assert.True(secureInt.IsNull);
		Assert.Equal(0, secureInt.Value);
	}

	[Fact]
	public void SecureByteArray_and_secure_string_round_trip_without_aliasing_input()
	{
		byte[] array = new byte[3] { 10, 20, 30 };
		using SecureByteArray secureByteArray = new SecureByteArray(array);
		array[0] = 99;
		Assert.Equal(new byte[3] { 10, 20, 30 }, secureByteArray.Value);
		using SecureString secureString = new SecureString("sensitive value");
		Assert.Equal("sensitive value", secureString.Value);
		secureString.IsAscii = true;
		secureString.Value = "ASCII only";
		Assert.Equal("ASCII only", secureString.Value);
	}
}
