using System.Collections.Generic;
using Provident.Foundations.Collections;
using Xunit;

namespace Provident.Foundations.Tests.Collections;

public class UniqueStringCollectionTests
{
	[Fact]
	public void Add_reports_new_value_and_does_not_add_duplicates()
	{
		UniqueStringCollection uniqueStringCollection = new UniqueStringCollection();
		Assert.Equal(0, uniqueStringCollection.Add("alpha"));
		Assert.Equal(-1, uniqueStringCollection.Add("alpha"));
		Assert.Equal(-1, uniqueStringCollection.Add(null));
		Assert.Single(uniqueStringCollection);
	}

	[Fact]
	public void AddRange_adds_only_missing_values()
	{
		UniqueStringCollection uniqueStringCollection = new UniqueStringCollection { "first" };
		uniqueStringCollection.AddRange(new string[] { "first", "second", "third" });
		Assert.Equal(3, uniqueStringCollection.Count);
		Assert.Contains("second", (HashSet<string>)uniqueStringCollection);
		Assert.Contains("third", (HashSet<string>)uniqueStringCollection);
	}
}
