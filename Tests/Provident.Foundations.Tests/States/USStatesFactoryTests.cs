using Provident.Foundations.Enumerations;
using Provident.Foundations.States;
using Xunit;

namespace Provident.Foundations.Tests.States;

public class USStatesFactoryTests
{
	[Theory]
	[InlineData(new object[]
	{
		"Massachusetts",
		USStates.Massachusetts
	})]
	[InlineData(new object[]
	{
		"ma",
		USStates.Massachusetts
	})]
	[InlineData(new object[]
	{
		"CA",
		USStates.California
	})]
	public void GetState_accepts_state_names_and_abbreviations_case_insensitively(string value, USStates expected)
	{
		Assert.Equal(expected, USStatesFactory.GetState(value));
	}

	[Fact]
	public void Factory_exposes_state_records_and_unknown_values_return_no_match()
	{
		Assert.Equal("California", USStatesFactory.GetStateName(USStates.California));
		Assert.Equal("CA", USStatesFactory.GetStateAbbreviation(USStates.California));
		Assert.Equal(USStates.SouthDakota, USStatesFactory.GetState("SD"));
		Assert.Null(USStatesFactory.GetStateInstance("Not a state"));
		Assert.Equal(USStates.UnknownOrNotSpecified, USStatesFactory.GetState("Not a state"));
		Assert.Equal(54, USStatesFactory.States.Count);
	}

	[Fact]
	public void StateCollection_lookup_is_case_insensitive_and_clone_copies_entries()
	{
		USStateCollection uSStateCollection = new USStateCollection
		{
			new USState
			{
				Name = "California",
				Abbreviation = "CA"
			}
		};
		USStateCollection uSStateCollection2 = uSStateCollection.Clone();
		Assert.Same(uSStateCollection[0], uSStateCollection.GetStateByAbbreviation("ca"));
		Assert.NotSame(uSStateCollection, uSStateCollection2);
		Assert.Same(uSStateCollection[0], uSStateCollection2[0]);
	}
}
