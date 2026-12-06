using System;
using Provident.Foundations.Logging;
using Xunit;

namespace Provident.Foundations.Tests.Logging;

public class SimpleLogRecordTests
{
	[Fact]
	public void Json_round_trip_preserves_structured_log_fields()
	{
		SimpleLogRecord simpleLogRecord = new SimpleLogRecord
		{
			InformationMessage = "started",
			IsSuccess = true,
			LogDate = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc)
		};
		string jsonText = Assert.IsType<string>(simpleLogRecord.ToJson());
		SimpleLogRecord simpleLogRecord2 = Assert.IsType<SimpleLogRecord>(SimpleLogRecord.FromJson(jsonText));
		Assert.Equal(simpleLogRecord.InformationMessage, simpleLogRecord2.InformationMessage);
		Assert.Equal(simpleLogRecord.IsSuccess, simpleLogRecord2.IsSuccess);
		Assert.Equal(simpleLogRecord.LogDate, simpleLogRecord2.LogDate);
	}

	[Fact]
	public void FromJson_returns_null_for_invalid_json()
	{
		Assert.Null(SimpleLogRecord.FromJson("not json"));
	}
}
