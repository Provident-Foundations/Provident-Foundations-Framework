using System;
using Provident.Foundations.Common;
using Xunit;

namespace Provident.Foundations.Tests.Common;

public class USAddressTests
{
	[Fact]
	public void ToString_formats_address_lines_and_city_state_postal_line()
	{
		using USAddress uSAddress = new USAddress
		{
			AddressLine1 = "1 Main Street",
			AddressLine2 = "Suite 2",
			City = "Boston",
			StateAbbreviation = "MA",
			ZipCode = "02108",
			ZipPlus4 = "1234"
		};
		Assert.Equal($"1 Main Street{Environment.NewLine}Suite 2{Environment.NewLine}Boston, MA 02108-1234", uSAddress.ToString());
	}

	[Fact]
	public void ZipPlus4IsValid_requires_exactly_four_digits()
	{
		using USAddress uSAddress = new USAddress
		{
			ZipPlus4 = "1234"
		};
		Assert.True(uSAddress.ZipPlus4IsValid);
		uSAddress.ZipPlus4 = "12A4";
		Assert.False(uSAddress.ZipPlus4IsValid);
	}
}
