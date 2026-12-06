using System;
using System.Linq;
using Provident.Foundations.Security;
using Xunit;

namespace Provident.Foundations.Tests;

public class BitSplicerTests
{
	[Fact]
	public void SpliceBits_matches_known_vector_and_restores_original()
	{
		byte[] array = new byte[3] { 1, 2, 3 };
		byte[] expected = Convert.FromHexString("0100010101001001");
		byte[] array2 = Assert.IsType<byte[]>(BitSplicer.SpliceBits(array));
		Assert.Equal(expected, array2);
		Assert.Equal(array, BitSplicer.UnSpliceBits(array2));
	}

	[Theory]
	[InlineData(new object[] { 1 })]
	[InlineData(new object[] { 2 })]
	[InlineData(new object[] { 3 })]
	[InlineData(new object[] { 16 })]
	[InlineData(new object[] { 64 })]
	public void UnSpliceBits_restores_input_of_various_lengths(int length)
	{
		byte[] array = (from index in Enumerable.Range(0, length)
			select (byte)(index * 37 + 11)).ToArray();
		byte[] splicedData = Assert.IsType<byte[]>(BitSplicer.SpliceBits(array));
		Assert.Equal(array, BitSplicer.UnSpliceBits(splicedData));
	}
}
