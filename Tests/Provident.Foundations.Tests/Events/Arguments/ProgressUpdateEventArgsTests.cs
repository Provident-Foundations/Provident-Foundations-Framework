using Provident.Foundations.Events.Arguments;
using Xunit;

namespace Provident.Foundations.Tests.Events.Arguments;

public class ProgressUpdateEventArgsTests
{
	[Fact]
	public void Constructors_populate_status_substatus_and_progress()
	{
		ProgressUpdateEventArgs e = new ProgressUpdateEventArgs();
		ProgressUpdateEventArgs e2 = new ProgressUpdateEventArgs("Working");
		ProgressUpdateEventArgs e3 = new ProgressUpdateEventArgs(25);
		ProgressUpdateEventArgs e4 = new ProgressUpdateEventArgs("Working", "Step 2", 75);
		Assert.Equal(string.Empty, e.Status);
		Assert.Equal(0, e.PercentDone);
		Assert.Equal("Working", e2.Status);
		Assert.Equal(0, e2.PercentDone);
		Assert.Equal(25, e3.PercentDone);
		Assert.Equal("Step 2", e4.SubStatus);
		Assert.Equal(75, e4.PercentDone);
	}
}
