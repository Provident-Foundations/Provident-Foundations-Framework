using System;
using Provident.Foundations.Events.Arguments;
using Xunit;

namespace Provident.Foundations.Tests.Events.Arguments;

public class ExceptionEventArgsTests
{
	[Fact]
	public void Constructors_store_exception_and_error_message()
	{
		Exception ex = new InvalidOperationException("failed");
		ExceptionEventArgs e = new ExceptionEventArgs(ex);
		ExceptionEventArgs e2 = new ExceptionEventArgs("failed");
		ExceptionEventArgs e3 = new ExceptionEventArgs(ex, "reported");
		Assert.Same(ex, e.Exception);
		Assert.Null(e.ErrorMessage);
		Assert.Equal("failed", e2.ErrorMessage);
		Assert.Null(e2.Exception);
		Assert.Same(ex, e3.Exception);
		Assert.Equal("reported", e3.ErrorMessage);
	}
}
