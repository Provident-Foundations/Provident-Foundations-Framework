using Provident.Foundations.Utility;
using Xunit;

namespace Provident.Foundations.Tests.Utility;

public class BufferBuilderTests
{
	[Fact]
	public void Append_concatenates_full_and_partial_arrays()
	{
		using BufferBuilder bufferBuilder = new BufferBuilder();
		bufferBuilder.Append(new byte[2] { 1, 2 });
		bufferBuilder.Append(new byte[3] { 3, 4, 5 }, 1, 2);
		bufferBuilder.Append(null);
		Assert.Equal(new byte[4] { 1, 2, 4, 5 }, bufferBuilder.ToArray());
	}

	[Fact]
	public void Close_releases_buffer_and_ToArray_returns_null()
	{
		BufferBuilder bufferBuilder = new BufferBuilder();
		bufferBuilder.Append(new byte[1] { 7 });
		bufferBuilder.Close();
		Assert.Null(bufferBuilder.ToArray());
	}
}
