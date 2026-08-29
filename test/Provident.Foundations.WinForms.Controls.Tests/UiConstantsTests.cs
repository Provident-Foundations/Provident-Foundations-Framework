using Provident.Foundations.WinForms;

namespace Provident.Foundations.WinForms.Tests;

public class UiConstantsTests
{
    [Fact]
    public void CreateStandardFont_ReturnsExpectedFont()
    {
        using Font font = UiConstants.CreateStandardFont();

        Assert.Equal(UiConstants.StandardFontName, font.Name);
        Assert.Equal(UiConstants.StandardFontSize, font.Size);
    }

    [Theory]
    [InlineData(true, "IsHandleCreated: True")]
    [InlineData(false, "IsHandleCreated: False")]
    public void IsHandleCreatedText_ReturnsExpectedValue(bool value, string expected)
    {
        string result = UiConstants.IsHandleCreatedText(value);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void MethodStartText_WithTypeAndMethod_ReturnsExpected()
    {
        string result = UiConstants.MethodStartText("MyType", "MyMethod");
        Assert.Equal("MyType::MyMethod();", result);
    }

    [Fact]
    public void MethodStartText_WithNulls_ReturnsEmpty()
    {
        string result = UiConstants.MethodStartText(null, null);
        Assert.Equal(string.Empty, result);
    }
}