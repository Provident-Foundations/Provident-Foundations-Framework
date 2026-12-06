using System.Linq;
using System.Text;
using Provident.Foundations.Security;
using Xunit;

namespace Provident.Foundations.Tests;

public class AesProviderTests
{
	[Fact]
	public void Encrypt_and_decrypt_round_trip_with_imported_key_and_iv()
	{
		using AesProvider aesProvider = new AesProvider();
		byte[] keyData = (from value in Enumerable.Range(0, 32)
			select (byte)value).ToArray();
		byte[] ivData = (from value in Enumerable.Range(0, 16)
			select (byte)(value + 32)).ToArray();
		byte[] bytes = Encoding.UTF8.GetBytes("Library encryption round-trip test.");
		aesProvider.SetKeyIV(keyData, ivData);
		byte[] array = Assert.IsType<byte[]>(aesProvider.Encrypt(bytes));
		Assert.NotEqual(bytes, array);
		Assert.Equal(bytes, aesProvider.Decrypt(array));
	}
}
