using Provident.Foundations.Events.Arguments;
using Xunit;

namespace Provident.Foundations.Tests.Events.Arguments;

public class StringEventArgsTests
{
	[Fact]
	public void Constructor_stores_content()
	{
		StringEventArgs e = new StringEventArgs("message");
		Assert.Equal("message", e.Content);
	}
}
