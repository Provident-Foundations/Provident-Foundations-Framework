using Provident.Foundations.Financial;
using Xunit;

namespace Provident.Foundations.Tests.Financial;

public class BINRuleTests
{
	[Fact]
	public void Matches_inclusive_prefix_and_card_length_boundaries()
	{
		using BINRule bINRule = new BINRule
		{
			PrefixMin = "400000",
			PrefixMax = "499999",
			CardNumberMinLength = 16,
			CardNumberMaxLength = 19
		};
		Assert.True(bINRule.Matches("4000001234567890"));
		Assert.True(bINRule.Matches("4999991234567890123"));
		Assert.False(bINRule.Matches("3999991234567890"));
		Assert.False(bINRule.Matches("5000001234567890"));
		Assert.False(bINRule.Matches("400000123456789"));
		Assert.False(bINRule.Matches("40000012345678901234"));
	}

	[Fact]
	public void Matches_rejects_empty_and_non_numeric_prefixes()
	{
		using BINRule bINRule = new BINRule
		{
			PrefixMin = "400000",
			PrefixMax = "499999",
			CardNumberMinLength = 16,
			CardNumberMaxLength = 19
		};
		Assert.False(bINRule.Matches(string.Empty));
		Assert.False(bINRule.Matches("abcdef1234567890"));
	}

	[Fact]
	public void ImageData_getter_and_setter_copy_bytes()
	{
		byte[] array = new byte[3] { 1, 2, 3 };
		using BINRule bINRule = new BINRule
		{
			ImageData = array
		};
		array[0] = 9;
		byte[] imageData = bINRule.ImageData;
		imageData[1] = 8;
		Assert.Equal(new byte[3] { 1, 2, 3 }, bINRule.ImageData);
	}
}
