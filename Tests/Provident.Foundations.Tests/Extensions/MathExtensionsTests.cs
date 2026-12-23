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
		Assert.Equal(expected, MathExt.Percent(numerator, denominator));
	}

	[Theory]
	[InlineData(1, -8, -12)]
	[InlineData(-1, 8, -12)]
	[InlineData(-1, -8, 12)]
	[InlineData(0, 8, 0)]
	public void Percent_handles_negative_values_zero_numerator(int numerator, int denominator, int expected)
	{
		Assert.Equal(expected, MathExt.Percent(numerator, denominator));
	}

	[Fact]
	public void Percent_handles_zero_denominator()
	{
		Assert.Equal(0, MathExt.Percent(1, 0));
	}

	[Theory]
	[InlineData(1f, 8f, 12.5f)]
	[InlineData(-1f, 8f, -12.5f)]
	[InlineData(1f, -8f, -12.5f)]
	[InlineData(-1f, -8f, 12.5f)]
	[InlineData(0f, 8f, 0f)]
	public void PercentF_returns_fractional_percentage_for_positive_and_negative_values(float numerator, float denominator, float expected)
	{
		Assert.Equal(expected, MathExt.PercentF(numerator, denominator));
	}

	[Fact]
	public void PercentF_returns_zero_when_denominator_is_zero()
	{
		Assert.Equal(0f, MathExt.PercentF(1f, 0f));
		Assert.Equal(0f, MathExt.PercentF(-1f, -0f));
	}
}
