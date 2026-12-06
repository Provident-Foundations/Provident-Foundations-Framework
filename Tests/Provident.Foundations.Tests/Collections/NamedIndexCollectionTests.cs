using Provident.Foundations.Collections;
using Xunit;

namespace Provident.Foundations.Tests.Collections;

public class NamedIndexCollectionTests
{
	private sealed class TestItem(string name)
	{
		public string Name { get; } = name;
	}

	private sealed class TestCollection : NamedIndexCollection<TestItem>
	{
		protected override string GetName(TestItem item)
		{
			return item.Name;
		}
	}

	[Fact]
	public void Add_lookup_and_remove_keep_list_and_name_index_consistent()
	{
		TestCollection testCollection = new TestCollection();
		TestItem testItem = new TestItem("first");
		TestItem item = new TestItem("first");
		TestItem testItem2 = new TestItem("second");
		testCollection.Add(testItem);
		testCollection.Add(item);
		testCollection.Add(testItem2);
		Assert.Equal(2, testCollection.Count);
		Assert.Same(testItem, testCollection["first"]);
		Assert.True(testCollection.Contains("second"));
		Assert.False(testCollection.Contains("missing"));
		testCollection.Remove("first");
		Assert.Single(testCollection);
		Assert.Null(testCollection["first"]);
		Assert.Same(testItem2, testCollection["second"]);
	}
}
