using Provident.Foundations.Networking.Tcp;
using Xunit;

namespace Provident.Foundations.Tests.Networking.Tcp;

public class TcpClientOptionsTests
{
	[Fact]
	public void Default_returns_new_options_with_expected_defaults()
	{
		using TcpClientOptions tcpClientOptions = TcpClientOptions.Default;
		using TcpClientOptions actual = TcpClientOptions.Default;
		Assert.NotSame(tcpClientOptions, actual);
		Assert.Equal(80, tcpClientOptions.Port);
		Assert.True(tcpClientOptions.NoDelay);
		Assert.Equal(1024000, tcpClientOptions.ReceiveBufferSize);
		Assert.Equal(1024000, tcpClientOptions.SendBufferSize);
		Assert.Equal(3000, tcpClientOptions.ReceiveTimeout);
		Assert.Equal(3000, tcpClientOptions.SendTimeout);
	}

	[Fact]
	public void Port_accepts_the_full_valid_range_and_ignores_out_of_range_values()
	{
		using TcpClientOptions tcpClientOptions = new TcpClientOptions();
		tcpClientOptions.Port = 443;
		Assert.Equal(443, tcpClientOptions.Port);
		tcpClientOptions.Port = 65535;
		Assert.Equal(65535, tcpClientOptions.Port);
		tcpClientOptions.Port = -1;
		Assert.Equal(65535, tcpClientOptions.Port);
		tcpClientOptions.Port = 65536;
		Assert.Equal(65535, tcpClientOptions.Port);
	}
}
