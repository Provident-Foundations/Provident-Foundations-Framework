using System;
using System.Linq;
using Provident.Foundations.Security;
using Xunit;

namespace Provident.Foundations.Tests.Security;

public class AesKeyStoreTests
{
	[Fact]
	public void Key_and_IV_are_concatenated_and_cloned_independently()
	{
		byte[] array = (from value in Enumerable.Range(0, 32)
			select (byte)value).ToArray();
		byte[] array2 = (from value in Enumerable.Range(32, 16)
			select (byte)value).ToArray();
		using AesKeyStore aesKeyStore = new AesKeyStore(array, array2);
		byte[] array3 = Assert.IsType<byte[]>(aesKeyStore.ConcatenateKeyIVData());
		using AesKeyStore aesKeyStore2 = aesKeyStore.Clone();
		Assert.Equal(48, array3.Length);
		Assert.Equal(array, array3[..32]);
		Assert.Equal(array2, array3[32..]);
		Assert.Equal(array3, aesKeyStore2.ConcatenateKeyIVData());
		Assert.NotSame(aesKeyStore.Key, aesKeyStore2.Key);
		Assert.True(aesKeyStore.VerifyKeySize(array));
		Assert.True(aesKeyStore.VerifyIVSize(array2));
	}

	[Fact]
	public void Base64_import_and_clear_preserve_expected_key_material_lifecycle()
	{
		byte[] array = (from value in Enumerable.Range(0, 48)
			select (byte)value).ToArray();
		using AesKeyStore aesKeyStore = new AesKeyStore();
		aesKeyStore.SetKeyIVDataFromBase64String(Convert.ToBase64String(array));
		Assert.Equal(array, aesKeyStore.ConcatenateKeyIVData());
		aesKeyStore.ClearKeyMemory();
		Assert.Null(aesKeyStore.Key);
		Assert.Null(aesKeyStore.IV);
	}
}
