using Provident.Foundations.Utility;

namespace Provident.Foundations.Tests.Utility;

/// <summary>
/// Tests for <see cref="DataTypeProvider"/>.
/// </summary>
public class DataTypeProviderTests
{
    [Theory]
    [InlineData("int", typeof(int))]
    [InlineData("Integer", typeof(int))]
    [InlineData("System.Int32", typeof(int))]
    [InlineData("string", typeof(string))]
    [InlineData("System.String", typeof(string))]
    [InlineData("Guid", typeof(Guid))]
    [InlineData("System.Guid", typeof(Guid))]
    [InlineData("datetime", typeof(DateTime))] // case-insensitive
    public void TryResolveType_KnownAliases_ReturnsExpectedType(string input, Type expected)
    {
        bool success = DataTypeProvider.TryResolveType(input, out Type? result);

        Assert.True(success);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("int?")]
    [InlineData("Int32?")]
    [InlineData("System.Int32?")]
    [InlineData("Nullable<int>")]
    [InlineData("Nullable<System.Int32>")]
    [InlineData("Nullable(Of Integer)")]
    public void TryResolveType_NullableValueSyntax_ReturnsNullableInt(string input)
    {
        bool success = DataTypeProvider.TryResolveType(input, out Type? result);

        Assert.True(success);
        Assert.Equal(typeof(int?), result);
    }

    [Theory]
    [InlineData("string?")]
    [InlineData("Nullable<string>")]
    [InlineData("Nullable(Of String)")]
    public void TryResolveType_NullableReferenceSyntax_ReturnsReferenceType(string input)
    {
        bool success = DataTypeProvider.TryResolveType(input, out Type? result);

        Assert.True(success);
        Assert.Equal(typeof(string), result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("CustomerType")]
    [InlineData("Nullable<>")]
    [InlineData("Nullable(Of )")]
    public void TryResolveType_InvalidInput_ReturnsFalse(string? input)
    {
        bool success = DataTypeProvider.TryResolveType(input, out Type? result);

        Assert.False(success);
        Assert.Null(result);
    }

    [Fact]
    public void ResolveTypeOrDefault_UnresolvedName_ReturnsNull()
    {
        Type? result = DataTypeProvider.ResolveTypeOrDefault("NotARealType");

        Assert.Null(result);
    }
}