using System.IO;
using System.Text;
using Provident.Foundations.IO;
using Xunit;

namespace Provident.Foundations.Tests.IO;

public class SafeBinaryIOTests
{
	[Fact]
	public void SafeBinaryWriter_and_reader_preserve_binary_values()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (BinaryWriter writer = new BinaryWriter(memoryStream, Encoding.UTF8, leaveOpen: true))
		{
			using SafeBinaryWriter safeBinaryWriter = new SafeBinaryWriter(writer);
			safeBinaryWriter.Write(123456);
			safeBinaryWriter.Write(value: true);
			safeBinaryWriter.Flush();
		}
		memoryStream.Position = 0L;
		using BinaryReader reader = new BinaryReader(memoryStream, Encoding.UTF8, leaveOpen: true);
		using SafeBinaryReader safeBinaryReader = new SafeBinaryReader(reader);
		Assert.True(safeBinaryReader.CanRead);
		Assert.Equal(123456, safeBinaryReader.ReadInt32());
		Assert.True(safeBinaryReader.ReadBoolean());
	}

	[Fact]
	public void Reader_reads_prefixed_byte_arrays()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.UTF8, leaveOpen: true))
		{
			binaryWriter.Write(3);
			binaryWriter.Write(new byte[3] { 4, 5, 6 });
		}
		memoryStream.Position = 0L;
		using BinaryReader reader = new BinaryReader(memoryStream, Encoding.UTF8, leaveOpen: true);
		using SafeBinaryReader safeBinaryReader = new SafeBinaryReader(reader);
		Assert.Equal(new byte[3] { 4, 5, 6 }, safeBinaryReader.ReadByteArray());
	}
}
