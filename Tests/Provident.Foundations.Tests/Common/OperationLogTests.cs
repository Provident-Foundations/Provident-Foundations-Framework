using System;
using Microsoft.Extensions.Logging;
using Provident.Foundations.Common;
using Xunit;

namespace Provident.Foundations.Tests.Common;

public class OperationLogTests
{
	[Fact]
	public void AddFailure_and_addInfo_create_entries_with_expected_details()
	{
		OperationLog operationLog = new OperationLog();
		operationLog.AddFailure("Invalid input", "input.csv", 12);
		operationLog.AddInfo("Import started");
		Assert.Equal(2, operationLog.Entries.Count);
		Assert.Equal(LogLevel.Error, operationLog.Entries[0].Level);
		Assert.Equal("Invalid input", operationLog.Entries[0].Message);
		Assert.Equal("input.csv", operationLog.Entries[0].File);
		Assert.Equal(12, operationLog.Entries[0].LineNumber);
		Assert.Equal(LogLevel.Information, operationLog.Entries[1].Level);
		Assert.Equal("Import started", operationLog.Entries[1].Message);
	}

	[Fact]
	public void AddFailure_from_operation_result_copies_exceptions()
	{
		InvalidOperationException ex = new InvalidOperationException("failed");
		OperationResult result = new OperationResult(ex, "Operation failed");
		OperationLog operationLog = new OperationLog();
		operationLog.AddFailure(result);
		OperationLogEntry operationLogEntry = Assert.Single(operationLog.Entries);
		Assert.Equal(LogLevel.Error, operationLogEntry.Level);
		Assert.Equal("Operation failed", operationLogEntry.Message);
		Assert.Same(ex, Assert.Single(operationLogEntry.Exceptions));
	}
}
