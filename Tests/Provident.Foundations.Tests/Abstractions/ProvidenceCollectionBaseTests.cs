using System.Collections.Generic;
using System.Collections.Specialized;
using Provident.Foundations.Abstractions;
using Xunit;

namespace Provident.Foundations.Tests.Abstractions;

public class ProvidenceCollectionBaseTests
{
	private sealed class TestCollection : ProvidenceCollectionBase<string>
	{
	}

	[Fact]
	public void Mutations_raise_collection_changed_events_with_action()
	{
		TestCollection testCollection = new TestCollection();
		List<NotifyCollectionChangedAction> actions = new List<NotifyCollectionChangedAction>();
		testCollection.CollectionChanged += delegate(object? _, NotifyCollectionChangedEventArgs args)
		{
			actions.Add(args.Action);
		};
		testCollection.Add("one");
		testCollection.AddRange(new string[] { "two", "three" });
		testCollection.Remove("one");
		testCollection.Clear();
		Assert.Equal(new NotifyCollectionChangedAction[4]
		{
			NotifyCollectionChangedAction.Add,
			NotifyCollectionChangedAction.Add,
			NotifyCollectionChangedAction.Remove,
			NotifyCollectionChangedAction.Reset
		}, actions);
	}
}
