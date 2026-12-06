using System;
using Provident.Foundations.Utility;
using Xunit;

namespace Provident.Foundations.Tests.Utility;

public class DataTypeProviderTests
{
	[Theory]
	[InlineData(new object[]
	{
		"int",
		typeof(int)
	})]
	[InlineData(new object[]
	{
		"System.String",
		typeof(string)
	})]
	[InlineData(new object[]
	{
		" DateTime ",
		typeof(DateTime)
	})]
	[InlineData(new object[]
	{
		"Nullable<int>",
		typeof(int?)
	})]
	[InlineData(new object[]
	{
		"Integer?",
		typeof(int?)
	})]
	[InlineData(new object[]
	{
		"Nullable(Of Boolean)",
		typeof(bool?)
	})]
	public void TryResolveType_resolves_supported_names(string name, Type expected)
	{
		Assert.True(DataTypeProvider.TryResolveType(name, out Type resolvedType));
		Assert.Equal(expected, resolvedType);
		Assert.Equal<Type>(expected, DataTypeProvider.ResolveTypeOrDefault(name));
	}

	[Theory]
	[InlineData(null)]
	[InlineData(new object[] { "" })]
	[InlineData(new object[] { "unknown type" })]
	[InlineData(new object[] { "Nullable<unknown>" })]
	[InlineData(new object[] { "Nullable<int" })]
	public void TryResolveType_returns_false_for_unsupported_names(string? name)
	{
		Assert.False(DataTypeProvider.TryResolveType(name, out Type resolvedType));
		Assert.Null(resolvedType);
		Assert.Null(DataTypeProvider.ResolveTypeOrDefault(name));
	}
}
