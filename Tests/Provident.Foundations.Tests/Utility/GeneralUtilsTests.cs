using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Provident.Foundations.Utility;
using Xunit;

namespace Provident.Foundations.Tests.Utility;

public class GeneralUtilsTests
{
	[Fact]
	public void CreateListBlocks_splits_input_into_bounded_ordered_chunks()
	{
		int num = 5;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		span[0] = 1;
		span[1] = 2;
		span[2] = 3;
		span[3] = 4;
		span[4] = 5;
		List<List<int>> list2 = GeneralUtils.CreateListBlocks(list, 2);
		Assert.Equal(3, list2.Count);
		Assert.Equal(new int[2] { 1, 2 }, list2[0]);
		Assert.Equal(new int[2] { 3, 4 }, list2[1]);
		Assert.Equal(new int[1] { 5 }, list2[2]);
	}

	[Fact]
	public void English_helpers_format_lists_and_plural_units()
	{
		Assert.Equal("red, green and blue", GeneralUtils.EnglishStringAppend(new string[4] { "red", "", "green", "blue" }));
		Assert.Equal("1 item", GeneralUtils.EnglishPlural(1, "item", "s"));
		Assert.Equal("2 items", GeneralUtils.EnglishPlural(2, "item", "s"));
		Assert.Equal("1", GeneralUtils.GetSingleEnglishForm("1"));
	}

	[Fact]
	public void CleanUpPhoneNumber_keeps_digits_and_removes_leading_country_code()
	{
		Assert.Equal("6175550123", "+1 (617) 555-0123".CleanUpPhoneNumber());
		Assert.Equal("", "   ".CleanUpPhoneNumber());
	}
}
