using System.Reflection;
using Provident.Foundations.WinForms.Controls;

namespace Provident.Foundations.WinForms.Tests.Controls;

public class IntegerTextBoxTests
{
    [Fact]
    public void Value_Get_WhenTextEmpty_ReturnsZeroAndSetsText()
    {
        using IntegerTextBox box = new();

        int result = box.Value;

        Assert.Equal(0, result);
        Assert.Equal("0", box.Text);
    }

    [Fact]
    public void Value_Set_UpdatesText()
    {
        using IntegerTextBox box = new();

        box.Value = 42;

        Assert.Equal("42", box.Text);
    }

    [Fact]
    public void Value_Get_InvalidText_RaisesExecutionErrorAndReturnsZero()
    {
        using IntegerTextBox box = new();
        box.Text = "not-a-number";

        bool raised = false;
        box.ExecutionError += (_, _) => raised = true;

        int result = box.Value;

        Assert.Equal(0, result);
        Assert.True(raised);
    }

    [Fact]
    public void OnKeyPress_Letter_IsHandled()
    {
        using IntegerTextBox box = new();
        KeyPressEventArgs args = new('A');

        InvokeOnKeyPress(box, args);

        Assert.True(args.Handled);
    }

    [Fact]
    public void OnKeyPress_Digit_IsNotHandled()
    {
        using IntegerTextBox box = new();
        KeyPressEventArgs args = new('9');

        InvokeOnKeyPress(box, args);

        Assert.False(args.Handled);
    }

    private static void InvokeOnKeyPress(IntegerTextBox box, KeyPressEventArgs args)
    {
        MethodInfo method = typeof(IntegerTextBox).GetMethod("OnKeyPress", BindingFlags.Instance | BindingFlags.NonPublic)!;
        _ = method.Invoke(box, [args]);
    }
}