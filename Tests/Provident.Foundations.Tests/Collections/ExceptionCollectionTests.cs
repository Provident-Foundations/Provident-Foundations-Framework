using System;
using Provident.Foundations.Collections;
using Xunit;

namespace Provident.Foundations.Tests.Collections;

public class ExceptionCollectionTests
{
	[Fact]
	public void Clone_copies_collection_without_replacing_exception_instances()
	{
		Exception ex = new InvalidOperationException("first");
		Exception ex2 = new ArgumentException("second");
		using ExceptionCollection exceptionCollection = new ExceptionCollection { ex, ex2 };
		ExceptionCollection exceptionCollection2 = exceptionCollection.Clone();
		Assert.NotSame(exceptionCollection, exceptionCollection2);
		Assert.Equal(2, exceptionCollection2.Count);
		Assert.Same(ex, exceptionCollection2[0]);
		Assert.Same(ex2, exceptionCollection2[1]);
	}

	[Fact]
	public void Dispose_clears_collection()
	{
		ExceptionCollection exceptionCollection = new ExceptionCollection
		{
			new Exception("error")
		};
		exceptionCollection.Dispose();
		Assert.Empty(exceptionCollection);
	}
}
