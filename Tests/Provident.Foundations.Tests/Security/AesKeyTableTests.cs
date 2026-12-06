using System.Linq;
using Provident.Foundations.Security;
using Xunit;

namespace Provident.Foundations.Tests.Security;

public class AesKeyTableTests
{
	[Fact]
	public void Next_returns_six_key_records_in_order_and_wraps()
	{
		byte[] array = (from value in Enumerable.Range(0, 288)
			select (byte)value).ToArray();
		using AesKeyTable aesKeyTable = new AesKeyTable(array);
		for (int num = 0; num < 6; num++)
		{
			Assert.Equal(array.Skip(num * 48).Take(48), aesKeyTable.Next());
		}
		Assert.Equal(array[..48], aesKeyTable.Next());
		aesKeyTable.Reset();
		Assert.Equal(array[..48], aesKeyTable.Next());
	}
}
