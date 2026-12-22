using System.ComponentModel;
using Provident.Foundations.Abstractions;
using Xunit;

namespace Provident.Foundations.Tests.Abstractions;

public class PropertyAwareBaseTests
{
	private sealed class TestModel : PropertyAwareBase
	{
		public string? Name { get; private set; }

		public void ChangeName(string value)
		{
			Name = value;
			OnPropertyChanged("Name");
		}
	}

	[Fact]
	public void OnPropertyChanged_raises_event_with_named_property()
	{
		TestModel testModel = new TestModel();
		PropertyChangedEventArgs? raised = null;
		testModel.PropertyChanged += delegate(object? _, PropertyChangedEventArgs args)
		{
			raised = args;
		};
		testModel.ChangeName("updated");
		Assert.Equal("Name", raised?.PropertyName);
		Assert.Equal("updated", testModel.Name);
	}
}
