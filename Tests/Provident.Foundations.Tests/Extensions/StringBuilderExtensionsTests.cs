using System.Text;
using Provident.Foundations.Extensions;
using Xunit;

namespace Provident.Foundations.Tests.Extensions;

public class StringBuilderExtensionsTests
{
	[Fact]
	public void Append_helpers_add_expected_punctuation_and_spacing()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("A");
		stringBuilder.AppendComma();
		stringBuilder.AppendSpace();
		stringBuilder.AppendWithPrecedingSpace("B");
		stringBuilder.AppendDot();
		Assert.Equal("A,  B.", stringBuilder.ToString());
	}
}
