using System;
using Provident.Foundations.Common;
using Xunit;

namespace Provident.Foundations.Tests.Common;

public class DateRangeTests
{
	[Fact]
	public void Constructor_normalizes_reversed_endpoints()
	{
		DateTime dateTime = new DateTime(2026, 6, 10);
		DateTime dateTime2 = new DateTime(2026, 6, 1);
		DateRange dateRange = new DateRange(dateTime, dateTime2);
		Assert.Equal(dateTime2, dateRange.StartDate);
		Assert.Equal(dateTime, dateRange.EndDate);
	}

	[Fact]
	public void SetDayStartAndEnd_expands_dates_to_day_boundaries()
	{
		DateRange dateRange = new DateRange(new DateTime(2026, 6, 1, 12, 30, 0), new DateTime(2026, 6, 2, 8, 15, 0));
		dateRange.SetDayStartAndEnd();
		Assert.Equal(new DateTime(2026, 6, 1), dateRange.StartDate);
		Assert.Equal(new DateTime(2026, 6, 2, 23, 59, 59), dateRange.EndDate);
	}

	[Fact]
	public void NewDateRange_spans_supported_datetime_domain()
	{
		DateRange dateRange = DateRange.NewDateRange();
		Assert.Equal(DateTime.MinValue, dateRange.StartDate);
		Assert.Equal(DateTime.MaxValue, dateRange.EndDate);
	}
}
