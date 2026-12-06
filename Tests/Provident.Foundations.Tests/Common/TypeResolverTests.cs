using System;
using Provident.Foundations.Common;
using Xunit;

namespace Provident.Foundations.Tests.Common;

public class TypeResolverTests
{
	[Fact]
	public void ResolveTypeForInterface_returns_concrete_implementation_from_same_assembly()
	{
		Assert.Equal<Type>(typeof(ResolverFixture), TypeResolver.ResolveTypeForInterface(typeof(IResolverFixture)));
		Assert.Null(TypeResolver.ResolveTypeForInterface(null));
		Assert.Null(TypeResolver.ResolveTypeForInterface(typeof(string)));
	}
}
