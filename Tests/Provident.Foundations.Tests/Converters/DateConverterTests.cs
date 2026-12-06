using System;
using Provident.Foundations.Converters;
using Xunit;

namespace Provident.Foundations.Tests.Converters;

public class DateConverterTests
{
	private readonly DateConverter _converter = new DateConverter();

	[Theory]
	[InlineData(new object[] { "02/29/2024", 2024, 2, 29 })]
	[InlineData(new object[] { "2024-02-29", 2024, 2, 29 })]
	[InlineData(new object[] { "20240229", 2024, 2, 29 })]
	public void Convert_parses_supported_date_formats(string input, int year, int month, int day)
	{
		Assert.Equal(new DateTime(year, month, day), _converter.Convert(input));
	}

	[Fact]
	public void Convert_uses_default_date_for_empty_or_invalid_values()
	{
		Assert.Equal(new DateTime(1900, 1, 1), _converter.Convert(""));
		Assert.Equal(new DateTime(1900, 1, 1), _converter.Convert("20240230"));
	}

	[Fact]
	public void ConvertBack_and_DateOnly_conversion_preserve_calendar_date()
	{
		DateTime convertedValue = new DateTime(2025, 12, 31, 23, 45, 0);
		Assert.Equal("12/31/2025", _converter.ConvertBack(convertedValue));
		Assert.Equal(new DateOnly(2025, 12, 31), _converter.ConvertToDateOnly("2025-12-31"));
	}
}
