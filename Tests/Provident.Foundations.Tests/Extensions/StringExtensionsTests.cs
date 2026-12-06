using System.IO;
using System.Text;
using Provident.Foundations.Extensions;
using Xunit;

namespace Provident.Foundations.Tests.Extensions;

public class StringExtensionsTests
{
	[Fact]
	public void CleanUpDollarText_removes_currency_markers()
	{
		Assert.Equal("123.45", "$123.45$".CleanUpDollarText());
	}

	[Theory]
	[InlineData(new object[] { "123.45", true, -1 })]
	[InlineData(new object[] { "12.3.4", true, 4 })]
	[InlineData(new object[] { "12.3", false, 2 })]
	[InlineData(new object[] { "12x", false, 2 })]
	public void FindFirstNonNumericCharacter_obeys_decimal_option(string value, bool floatingPoint, int expected)
	{
		Assert.Equal(expected, value.FindFirstNonNumericCharacter(floatingPoint));
	}

	[Theory]
	[InlineData(new object[] { "cities", "city" })]
	[InlineData(new object[] { "boxes", "box" })]
	[InlineData(new object[] { "glass", "glass" })]
	public void Singularize_handles_common_plural_endings(string plural, string singular)
	{
		Assert.Equal(singular, plural.Singularize());
	}

	[Theory]
	[InlineData(new object[] { "city", "cities" })]
	[InlineData(new object[] { "day", "days" })]
	[InlineData(new object[] { "box", "boxs" })]
	public void Pluralize_applies_supported_word_endings(string singular, string plural)
	{
		Assert.Equal(plural, singular.Pluralize());
	}

	[Fact]
	public void Properize_quotes_and_stream_conversion_preserve_content()
	{
		Assert.Equal("Hello World", "hELLO wORLD".Properize());
		Assert.Equal("\"sample\"", "sample".SurroundWithQuotes());
		using MemoryStream memoryStream = "content".ToStream();
		Assert.Equal(Encoding.UTF8.GetBytes("content"), memoryStream.ToArray());
	}
}
