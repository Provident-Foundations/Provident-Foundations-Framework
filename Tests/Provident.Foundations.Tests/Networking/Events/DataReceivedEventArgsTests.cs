using System;
using System.Text;
using Provident.Foundations.Networking.Events;
using Xunit;

namespace Provident.Foundations.Tests.Networking.Events;

public class DataReceivedEventArgsTests
{
	[Fact]
	public void Constructor_copies_data_and_exposes_text_and_length()
	{
		byte[] bytes = Encoding.UTF8.GetBytes("hello");
		DataReceivedEventArgs e = new DataReceivedEventArgs(bytes);
		bytes[0] = 0;
		Assert.Equal(5, e.Length);
		Assert.Equal("hello", e.DataAsString);
		Assert.Equal("hello", e.DataAsUTF8String);
		Assert.NotNull(e.ReceivedDate);
		Assert.False(DataReceivedEventArgs.IsNullOrEmpty(e));
	}

	[Fact]
	public void Length_limited_constructor_copies_only_received_bytes()
	{
		DataReceivedEventArgs e = new DataReceivedEventArgs(new byte[4] { 65, 66, 67, 68 }, 2);
		Assert.Equal(new byte[2] { 65, 66 }, e.Data);
		Assert.Equal("AB", e.DataAsString);
	}

	[Fact]
	public void IsNullOrEmpty_detects_null_and_empty_data()
	{
		Assert.True(DataReceivedEventArgs.IsNullOrEmpty(null));
		Assert.True(DataReceivedEventArgs.IsNullOrEmpty(new DataReceivedEventArgs()));
		Assert.True(DataReceivedEventArgs.IsNullOrEmpty(new DataReceivedEventArgs(Array.Empty<byte>(), 0)));
	}
}
