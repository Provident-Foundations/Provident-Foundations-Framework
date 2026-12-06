using System;
using System.IO;
using Microsoft.Extensions.Logging;
using Provident.Foundations.Logging;
using Xunit;

namespace Provident.Foundations.Tests.Logging;

public class TextLogTests
{
	[Fact]
	public void Log_writes_enabled_levels_and_skips_disabled_levels()
	{
		using MemoryStream destinationStream = new MemoryStream();
		using StringWriter stringWriter = new StringWriter();
		using TextLog textLog = new TextLog(destinationStream, stringWriter)
		{
			UseDatePrefix = false,
			InformationEnabled = false
		};
		textLog.Log(LogLevel.Error, "failure", null, (string state, Exception? _) => state);
		textLog.Log(LogLevel.Information, "ignored", null, (string state, Exception? _) => state);
		Assert.True(textLog.CanWrite);
		Assert.Equal("failure" + Environment.NewLine, stringWriter.ToString());
	}

	[Fact]
	public void Dispose_flushes_but_does_not_dispose_caller_owned_streams()
	{
		MemoryStream memoryStream = new MemoryStream();
		StringWriter stringWriter = new StringWriter();
		TextLog textLog = new TextLog(memoryStream, stringWriter)
		{
			UseDatePrefix = false
		};
		textLog.Log(LogLevel.Information, "entry", null, (string state, Exception? _) => state);
		textLog.Dispose();
		Assert.True(memoryStream.CanWrite);
		Assert.Equal("entry" + Environment.NewLine, stringWriter.ToString());
		memoryStream.Dispose();
		stringWriter.Dispose();
	}
}
