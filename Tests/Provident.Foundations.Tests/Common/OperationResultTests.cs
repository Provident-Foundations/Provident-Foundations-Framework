using System;
using Provident.Foundations.Common;
using Xunit;

namespace Provident.Foundations.Tests.Common;

public class OperationResultTests
{
	[Fact]
	public void OperationResult_tracks_failures_messages_and_exception_copy()
	{
		Exception ex = new InvalidOperationException("failed");
		using OperationResult operationResult = new OperationResult(ex, "could not complete");
		using OperationResult operationResult2 = new OperationResult();
		operationResult.AddMessage("diagnostic");
		operationResult.CopyTo(operationResult2);
		Assert.False(operationResult.Success);
		Assert.True(operationResult.HasExceptions);
		Assert.Same(ex, operationResult.FirstException);
		Assert.Equal("could not complete", operationResult2.Message);
		Assert.False(operationResult2.Success);
		Assert.Same(ex, operationResult2.FirstException);
		Assert.Equal("diagnostic", Assert.Single(operationResult.Messages!));
	}

	[Fact]
	public void Generic_result_reports_data_presence()
	{
		using OperationResult<string> operationResult = new OperationResult<string>("payload");
		Assert.True(operationResult.Success);
		Assert.True(operationResult.HasData);
		Assert.Equal("payload", operationResult.DataContent);
	}
}
