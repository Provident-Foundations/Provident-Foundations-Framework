using System;
using System.Text;
using Provident.Foundations.Security;
using Xunit;

namespace Provident.Foundations.Tests;

public class KeyGeneratorTests
{
	[Fact]
	public void CreateKeyData_matches_pbkdf2_sha256_known_vector()
	{
		byte[] bytes = Encoding.UTF8.GetBytes("password");
		byte[] bytes2 = Encoding.UTF8.GetBytes("salt");
		byte[] expected = Convert.FromHexString("120FB6CFFCF8B32C43E7225256C4F837A86548C92CCC35480805987CB70BE17B4DBF3A2F3DAD3377264BB7B8E8330D4E");
		byte[] actual = KeyGenerator.CreateKeyData(bytes, bytes2, 1);
		Assert.Equal(expected, actual);
	}
}
