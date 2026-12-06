using System;
using Provident.Foundations.Converters;
using Xunit;

namespace Provident.Foundations.Tests.Converters;

public class SafeConverterTests
{
	[Fact]
	public void Hex_conversion_round_trips_bytes_and_uses_uppercase()
	{
		byte[] array = new byte[4] { 0, 10, 254, 255 };
		Assert.Equal("000AFEFF", SafeConverter.ToHex(array));
		Assert.Equal(array, SafeConverter.HexToBytes("000AFEFF"));
		Assert.Equal("", SafeConverter.ToHex(null));
	}

	[Fact]
	public void HexToBytes_rejects_odd_length_input()
	{
		Assert.Throws<ArgumentException>(() => SafeConverter.HexToBytes("ABC"));
	}

	[Fact]
	public void AddBackslash_adds_only_missing_trailing_separator()
	{
		Assert.Equal("folder\\", SafeConverter.AddBackslash("folder"));
		Assert.Equal("folder\\", SafeConverter.AddBackslash("folder\\"));
		Assert.Equal("\\", SafeConverter.AddBackslash(""));
	}

	[Fact]
	public void Decimal_byte_conversion_round_trips_scale_and_sign()
	{
		Assert.Equal(-12345.6789m, SafeConverter.DecimalFromArray(SafeConverter.DecimalToArray(-12345.6789m)));
		Assert.Equal(0m, SafeConverter.DecimalFromArray(new byte[3] { 1, 2, 3 }));
	}

	[Fact]
	public void Safe_numeric_conversions_return_zero_for_invalid_values()
	{
		Assert.Equal(42, SafeConverter.ToInt32("42"));
		Assert.Equal(0, SafeConverter.ToInt32("invalid"));
		Assert.Equal(1.25f, SafeConverter.SafeToSingle("1.25"));
		Assert.Equal(0f, SafeConverter.SafeToSingle("invalid"));
		Assert.True(SafeConverter.IsNumeric("12345"));
		Assert.False(SafeConverter.IsNumeric("12x"));
	}
}
