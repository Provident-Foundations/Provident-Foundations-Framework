using System;
using System.Text;
using Provident.Foundations.IO;
using Xunit;

namespace Provident.Foundations.Tests.IO;

public class FoundationCompressionTests
{
	[Fact]
	public void Compress_and_decompress_round_trip_text()
	{
		byte[] array = FoundationCompression.Compress("A deterministic compression round-trip payload.");
		Assert.NotEmpty(array);
		Assert.Equal(Encoding.Unicode.GetBytes("A deterministic compression round-trip payload."), FoundationCompression.Decompress(array));
	}

	[Fact]
	public void Compress_rejects_null_input()
	{
		byte[]? data = null;
		Assert.Throws<ArgumentNullException>(() => FoundationCompression.Compress(data));
	}
}
