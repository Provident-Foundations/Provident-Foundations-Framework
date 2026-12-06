using System;
using Provident.Foundations.Common;
using Xunit;

namespace Provident.Foundations.Tests.Common;

public class TimeTests
{
	[Fact]
	public void Constructor_extracts_components_and_clamps_out_of_range_seconds()
	{
		Time time = new Time(12, 34, 56);
		Assert.Equal(12, time.Hour);
		Assert.Equal(34, time.Minute);
		Assert.Equal(56, time.Second);
		Assert.Equal(86399, new Time(90000).TotalSeconds);
		Assert.Equal(0, new Time(-1).TotalSeconds);
	}

	[Fact]
	public void AddMethods_clamp_at_midnight_and_end_of_day()
	{
		Assert.Equal(Time.MinValue, new Time(0, 0, 1).AddSeconds(-2));
		Assert.Equal(Time.MaxValue, new Time(23, 59, 58).AddSeconds(2));
		Assert.Equal(new Time(1, 30), new Time(0, 30).AddHours(1));
	}

	[Fact]
	public void Time_compares_and_formats_clock_values()
	{
		Time morning = new Time(9, 5);
		Time other = new Time(21, 5);
		Assert.True(morning.CompareTo(other) < 0);
		Assert.Equal(0, morning.CompareTo(new Time(9, 5)));
		Assert.Throws<ArgumentException>(() => morning.CompareTo("09:05"));
	}
}
