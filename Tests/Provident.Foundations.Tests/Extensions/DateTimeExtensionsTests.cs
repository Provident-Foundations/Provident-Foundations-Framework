using System;
using System.Collections.Generic;
using Provident.Foundations.Enumerations;
using Provident.Foundations.Extensions;
using Xunit;

namespace Provident.Foundations.Tests.Extensions;

public class DateTimeExtensionsTests
{
	[Fact]
	public void FirstDayOfPreviousMonth_returns_first_day_even_for_late_month_dates()
	{
		Assert.Equal(new DateTime(2026, 5, 1), new DateTime(2026, 6, 30).FirstDayOfPreviousMonth());
		Assert.Equal(new DateTime(2025, 12, 1), new DateTime(2026, 1, 1).FirstDayOfPreviousMonth());
	}

	[Fact]
	public void GenerateBiMonthlyDates_includes_first_and_fifteenth_inclusive()
	{
		List<DateTime> actual = new DateTime(2026, 1, 14).GenerateBiMonthlyDates(new DateTime(2026, 2, 1));
		Assert.Equal(new DateTime[2]
		{
			new DateTime(2026, 1, 15),
			new DateTime(2026, 2, 1)
		}, actual);
	}

	[Fact]
	public void GenerateByDaysOfWeekEachWeek_filters_selected_days_in_range()
	{
		List<DateTime> actual = new DateTime(2026, 6, 1).GenerateByDaysOfWeekEachWeek(new DateTime(2026, 6, 7), SelectedDays.Monday | SelectedDays.Friday);
		Assert.Equal(new DateTime[2]
		{
			new DateTime(2026, 6, 1),
			new DateTime(2026, 6, 5)
		}, actual);
	}

	[Fact]
	public void GenerateRangeInstances_returns_each_date_at_midnight_inclusive()
	{
		List<DateTime> actual = new DateTime(2026, 6, 1, 16, 0, 0).GenerateRangeInstances(new DateTime(2026, 6, 3, 1, 0, 0));
		Assert.Equal(new DateTime[3]
		{
			new DateTime(2026, 6, 1),
			new DateTime(2026, 6, 2),
			new DateTime(2026, 6, 3)
		}, actual);
	}

	[Fact]
	public void LastDayOfTheMonth_handles_leap_years()
	{
		Assert.Equal(new DateTime(2024, 2, 29), new DateTime(2024, 2, 4).LastDayOfTheMonth());
	}
}
