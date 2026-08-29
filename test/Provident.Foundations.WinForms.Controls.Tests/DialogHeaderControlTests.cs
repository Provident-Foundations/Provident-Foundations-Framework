using Provident.Foundations.WinForms.Controls;

namespace Provident.Foundations.WinForms.Tests.Controls;

public class DialogHeaderControlTests
{
    [Fact]
    public void Height_IsAlways64()
    {
        using DialogHeaderControl control = new();

        control.Height = 250;

        Assert.Equal(64, control.Height);
    }

    [Fact]
    public void Size_Setter_CoercesHeightTo64()
    {
        using DialogHeaderControl control = new();

        control.Size = new Size(800, 999);

        Assert.Equal(800, control.Size.Width);
        Assert.Equal(64, control.Size.Height);
    }

    [Fact]
    public void Caption_And_Instructions_RoundTrip()
    {
        using DialogHeaderControl control = new();

        control.Caption = "Title";
        control.Instructions = "Help text";

        Assert.Equal("Title", control.Caption);
        Assert.Equal("Help text", control.Instructions);
    }
}