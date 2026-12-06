using System;
using Provident.Foundations.Extensions;
using Xunit;

namespace Provident.Foundations.Tests.Extensions;

public class TimeSpanExtensionsTests
{
	[Theory]
	[InlineData(new object[] { 1, 1, 1, "1 day, 1 hour and 1 minute" })]
	[InlineData(new object[] { 0, 1, 2, "1 hour and 2 minutes" })]
	[InlineData(new object[] { 0, 0, 1, "1 minute" })]
	[InlineData(new object[] { 0, 0, 0, "" })]
	public void ToEnglishDisplayString_includes_nonzero_components_with_pluralization(int days, int hours, int minutes, string expected)
	{
		Assert.Equal(expected, new TimeSpan(days, hours, minutes, 0).ToEnglishDisplayString());
	}
}
