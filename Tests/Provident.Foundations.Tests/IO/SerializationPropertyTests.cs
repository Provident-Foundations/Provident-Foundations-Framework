using System;
using Provident.Foundations.IO;
using Xunit;

namespace Provident.Foundations.Tests.IO;

public class SerializationPropertyTests
{
	[Fact]
	public void Parses_property_name_and_type_metadata()
	{
		using SerializationProperty serializationProperty = new SerializationProperty("Count:System.Int32");
		Assert.Equal("Count", serializationProperty.PropertyName);
		Assert.Equal("System.Int32", serializationProperty.DataType);
		Assert.Equal<Type>(typeof(int), serializationProperty.PropertyType);
	}
}
