using System;
using Provident.Foundations.Extensions;
using Xunit;

namespace Provident.Foundations.Tests.Extensions;

public class ArrayExtensionsTests
{
	[Fact]
	public void IsNullOrEmpty_distinguishes_null_empty_and_populated_arrays()
	{
		Assert.True(ArrayExtensions.IsNullOrEmpty(null));
		Assert.True(ArrayExtensions.IsNullOrEmpty(Array.Empty<int>()));
		Assert.False(ArrayExtensions.IsNullOrEmpty(new int[1] { 1 }));
	}

	[Fact]
	public void Compare_orders_by_length_then_element_values()
	{
		Assert.Equal(0, new int[2] { 1, 2 }.Compare(new int[2] { 1, 2 }));
		Assert.True(new int[1] { 1 }.Compare(new int[2] { 1, 2 }) < 0);
		Assert.True(new int[2] { 1, 3 }.Compare(new int[2] { 1, 2 }) > 0);
		Assert.True(((Array?)null).Compare(new int[1] { 1 }) < 0);
		Assert.Equal(0, ((Array?)null).Compare(null));
	}

	[Fact]
	public void ClearArray_clears_elements_and_accepts_null()
	{
		int[] array = new int[3] { 1, 2, 3 };
		array.ClearArray();
		((Array?)null).ClearArray();
		Assert.Equal(new int[3], array);
	}

	[Fact]
	public void FindTrailingWhitespace_returns_first_trailing_blank_line()
	{
		Assert.Equal(1, new string[3] { "text", " ", "" }.FindTrailingWhitespace());
		Assert.Equal(-1, new string[2] { "text", "more" }.FindTrailingWhitespace());
		Assert.Equal(-1, Array.Empty<string>().FindTrailingWhitespace());
	}
}
