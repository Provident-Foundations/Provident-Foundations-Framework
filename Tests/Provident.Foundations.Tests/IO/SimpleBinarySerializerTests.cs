using Provident.Foundations.IO;
using Xunit;

namespace Provident.Foundations.Tests.IO;

public class SimpleBinarySerializerTests
{
	public sealed class SerializerFixture
	{
		public int Id { get; set; }

		public string? Name { get; set; }
	}

	[Fact]
	public void Serialize_and_deserialize_round_trip_public_model()
	{
		SerializerFixture serializerFixture = new SerializerFixture
		{
			Id = 42,
			Name = "test value"
		};
		byte[] serializedData = Assert.IsType<byte[]>(SimpleBinarySerializer.Serialize(serializerFixture));
		SerializerFixture serializerFixture2 = Assert.IsType<SerializerFixture>(SimpleBinarySerializer.Deserialize<SerializerFixture>(serializedData));
		Assert.Equal(serializerFixture.Id, serializerFixture2.Id);
		Assert.Equal(serializerFixture.Name, serializerFixture2.Name);
	}
}
