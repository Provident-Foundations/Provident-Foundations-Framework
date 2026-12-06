using Provident.Foundations.Utility;
using Xunit;

namespace Provident.Foundations.Tests.Utility;

public class PersonNameBuilderTests
{
	[Fact]
	public void Constructor_parses_name_parts_and_formats_suffix()
	{
		using PersonNameBuilder personNameBuilder = new PersonNameBuilder("Dr Ada M Lovelace Jr");
		Assert.Equal("Dr", personNameBuilder.Prefix);
		Assert.Equal("Ada", personNameBuilder.FirstName);
		Assert.Equal("M", personNameBuilder.MiddleName);
		Assert.Equal("Lovelace", personNameBuilder.LastName);
		Assert.Equal("Jr", personNameBuilder.Suffix);
		Assert.Equal("Dr Ada M Lovelace, Jr", personNameBuilder.ToString());
		Assert.False(personNameBuilder.IsEmpty);
	}

	[Fact]
	public void Constructor_handles_two_part_and_empty_names()
	{
		using PersonNameBuilder personNameBuilder = new PersonNameBuilder("Ada Lovelace");
		using PersonNameBuilder personNameBuilder2 = new PersonNameBuilder("   ");
		Assert.Equal("Ada", personNameBuilder.FirstName);
		Assert.Null(personNameBuilder.MiddleName);
		Assert.Equal("Lovelace", personNameBuilder.LastName);
		Assert.Equal("Ada Lovelace", personNameBuilder.ToString());
		Assert.True(personNameBuilder2.IsEmpty);
		Assert.Equal(string.Empty, personNameBuilder2.ToString());
	}

	[Fact]
	public void Dispose_clears_all_name_parts()
	{
		PersonNameBuilder personNameBuilder = new PersonNameBuilder("Dr Ada M Lovelace Jr");
		personNameBuilder.Dispose();
		Assert.Null(personNameBuilder.Prefix);
		Assert.Null(personNameBuilder.FirstName);
		Assert.Null(personNameBuilder.MiddleName);
		Assert.Null(personNameBuilder.LastName);
		Assert.Null(personNameBuilder.Suffix);
		Assert.True(personNameBuilder.IsEmpty);
	}
}
