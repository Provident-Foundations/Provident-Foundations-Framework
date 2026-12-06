using Provident.Foundations.Converters;
using Xunit;

namespace Provident.Foundations.Tests.Converters;

public class BooleanConverterTests
{
	private readonly BooleanConverter _converter = new BooleanConverter();

	[Theory]
	[InlineData(new object[] { true, "Yes" })]
	[InlineData(new object[] { false, "No" })]
	public void Convert_returns_readable_boolean_text(bool value, string expected)
	{
		Assert.Equal(expected, _converter.Convert(value));
	}

	[Theory]
	[InlineData(new object[] { "yes" })]
	[InlineData(new object[] { "SI" })]
	[InlineData(new object[] { "True" })]
	[InlineData(new object[] { ".t." })]
	[InlineData(new object[] { ".y." })]
	[InlineData(new object[] { "-1" })]
	[InlineData(new object[] { "OK" })]
	public void ConvertBack_recognizes_supported_true_tokens(string value)
	{
		Assert.True(_converter.ConvertBack(value));
	}

	[Theory]
	[InlineData(new object[] { "no" })]
	[InlineData(new object[] { "" })]
	[InlineData(new object[] { "unknown" })]
	public void ConvertBack_returns_false_for_other_tokens(string value)
	{
		Assert.False(_converter.ConvertBack(value));
	}
}
