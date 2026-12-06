using System;
using Provident.Foundations.Utility;
using Xunit;

namespace Provident.Foundations.Tests.Utility;

public class ByteArrayUtilTests
{
	[Fact]
	public void CopyToNewArray_creates_independent_copy_and_preserves_null()
	{
		int[] array = new int[3] { 1, 2, 3 };
		int[] array2 = Assert.IsType<int[]>(ByteArrayUtil.CopyToNewArray(array));
		array2[0] = 9;
		Assert.Equal(1, array[0]);
		Assert.Null(ByteArrayUtil.CopyToNewArray<int>(null));
	}

	[Fact]
	public void ConcatenateArrays_preserves_order_and_clear_zeros_values()
	{
		byte[] array = ByteArrayUtil.ConcatenateArrays(new byte[2] { 1, 2 }, Array.Empty<byte>(), new byte[1] { 3 });
		Assert.Equal(new byte[3] { 1, 2, 3 }, array);
		ByteArrayUtil.Clear(array);
		Assert.Equal(new byte[3], array);
		Assert.True(ByteArrayUtil.IsNullOrEmpty(null));
		Assert.True(ByteArrayUtil.IsNullOrEmpty(Array.Empty<byte>()));
	}
}
