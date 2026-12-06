using System.IO;
using System.Text;
using Provident.Foundations.Extensions;
using Xunit;

namespace Provident.Foundations.Tests.Extensions;

public class DecimalExtensionsTests
{
	[Theory]
	[InlineData(new object[] { 0.0 })]
	[InlineData(new object[] { 123.456 })]
	[InlineData(new object[] { -987654.321 })]
	public void GetBytes_uses_binarywriter_decimal_representation(decimal value)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.UTF8, leaveOpen: true))
		{
			binaryWriter.Write(value);
		}
		Assert.Equal(memoryStream.ToArray(), value.GetBytes());
	}
}
