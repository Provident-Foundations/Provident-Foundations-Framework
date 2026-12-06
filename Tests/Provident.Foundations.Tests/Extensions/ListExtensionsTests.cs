using System.Collections;
using Provident.Foundations.Extensions;
using Xunit;

namespace Provident.Foundations.Tests.Extensions;

public class ListExtensionsTests
{
	[Fact]
	public void IsNullOrEmpty_handles_null_empty_and_nonempty_lists()
	{
		Assert.True(((IList?)null).IsNullOrEmpty());
		Assert.True(new ArrayList().IsNullOrEmpty());
		Assert.False(new ArrayList { "value" }.IsNullOrEmpty());
	}
}
