using Xunit;

namespace Provident.Foundations.Tests.Extensions;

public class MathExtensionsTests
{
	[Theory]
	[InlineData(new object[] { 1, 4, 25 })]
	[InlineData(new object[] { 2, 3, 66 })]
	[InlineData(new object[] { -1, 4, -25 })]
	[InlineData(new object[] { 1, 0, 0 })]
	public void Percent_returns_truncated_integer_percentage(int numerator, int denominator, int expected)
	{
		Assert.Equal(expected, Provident.Foundations.Extensions.Math.Percent(numerator, denominator));
	}

	[Fact]
	public void PercentF_returns_fractional_percentage_and_handles_zero_denominator()
	{
		Assert.Equal(12.5f, Provident.Foundations.Extensions.Math.PercentF(1f, 8f));
		Assert.Equal(0f, Provident.Foundations.Extensions.Math.PercentF(1f, 0f));
	}
}
