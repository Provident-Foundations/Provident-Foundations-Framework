using Provident.Foundations.Financial;
using Xunit;

namespace Provident.Foundations.Tests.Financial;

public class BINTableTests
{
	[Fact]
	public void Finds_matching_card_rule_and_rejects_nonmatching_or_short_numbers()
	{
		using BINTable bINTable = new BINTable();
		BINRule bINRule = Assert.IsType<BINRule>(bINTable.GetMatchingRule("4111111111111111"));
		Assert.Equal("VISA", bINRule.BankOrIssuerName);
		Assert.Null(bINTable.GetMatchingRule("1234567890123456"));
		Assert.Null(bINTable.GetMatchingRule("41111"));
	}

	[Fact]
	public void BINRule_copies_image_data_and_matches_prefix_and_length_range()
	{
		using BINRule bINRule = new BINRule
		{
			PrefixMin = "400000",
			PrefixMax = "499999",
			CardNumberMinLength = 16,
			CardNumberMaxLength = 19
		};
		byte[] array = (bINRule.ImageData = new byte[3] { 1, 2, 3 });
		array[0] = 9;
		byte[] array3 = Assert.IsType<byte[]>(bINRule.ImageData);
		Assert.Equal(new byte[3] { 1, 2, 3 }, array3);
		array3[0] = 8;
		Assert.Equal(new byte[3] { 1, 2, 3 }, bINRule.ImageData);
		Assert.True(bINRule.Matches("4111111111111111"));
		Assert.False(bINRule.Matches("5111111111111111"));
	}
}
