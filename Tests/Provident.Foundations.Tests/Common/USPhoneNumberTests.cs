using Provident.Foundations.Common;
using Xunit;

namespace Provident.Foundations.Tests.Common;

public class USPhoneNumberTests
{
	[Fact]
	public void Parses_ten_digit_number_and_formats_it()
	{
		using USPhoneNumber uSPhoneNumber = new USPhoneNumber("6175550123");
		Assert.False(uSPhoneNumber.IsNaPN);
		Assert.Equal("1", uSPhoneNumber.CountryCode);
		Assert.Equal("617", uSPhoneNumber.AreaCode);
		Assert.Equal("555", uSPhoneNumber.Prefix);
		Assert.Equal("0123", uSPhoneNumber.Number);
		Assert.Equal("6175550123", uSPhoneNumber.ToString());
		Assert.Equal("+1 (617) 555 - 0123", uSPhoneNumber.ToString(formatted: true, withCountryCode: true));
	}

	[Fact]
	public void Clone_copies_number_and_equality_uses_number_parts()
	{
		using USPhoneNumber uSPhoneNumber = new USPhoneNumber("2125550199");
		using USPhoneNumber uSPhoneNumber2 = uSPhoneNumber.Clone();
		Assert.NotSame(uSPhoneNumber, uSPhoneNumber2);
		Assert.Equal(uSPhoneNumber, uSPhoneNumber2);
		Assert.Equal(uSPhoneNumber.GetHashCode(), uSPhoneNumber2.GetHashCode());
	}

	[Fact]
	public void Invalid_components_are_rejected_and_empty_input_is_NaPN()
	{
		using USPhoneNumber uSPhoneNumber = USPhoneNumber.NaPN;
		Assert.True(uSPhoneNumber.IsNaPN);
		Assert.Equal(string.Empty, uSPhoneNumber.ToString());
		uSPhoneNumber.AreaCode = "12A";
		Assert.Null(uSPhoneNumber.AreaCode);
	}
}
