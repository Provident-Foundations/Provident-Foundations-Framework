using Provident.Foundations.Converters;
using Provident.Foundations.Enumerations;
using Xunit;

namespace Provident.Foundations.Tests.Converters;

public class FileFormatConverterTests
{
	private readonly FileFormatConverter _converter = new FileFormatConverter();

	[Theory]
	[InlineData(new object[]
	{
		FileFormats.Excel,
		"xlsx"
	})]
	[InlineData(new object[]
	{
		FileFormats.TextFile,
		"txt"
	})]
	[InlineData(new object[]
	{
		FileFormats.JavascriptObjectNotation,
		"json"
	})]
	public void Convert_and_ConvertBack_round_trip_file_extensions(FileFormats format, string extension)
	{
		Assert.Equal(extension, _converter.Convert(format));
		Assert.Equal(format, _converter.ConvertBack(extension.ToUpperInvariant()));
		Assert.Equal(format, _converter.ConvertBack(extension));
	}

	[Fact]
	public void ConvertBack_accepts_optional_leading_dot_and_unknown_values_default()
	{
		Assert.Equal(FileFormats.Excel, _converter.ConvertBack(".xlsx"));
		Assert.Equal(FileFormats.NotSpecified, _converter.ConvertBack("unknown"));
		Assert.Equal(string.Empty, _converter.Convert((FileFormats)(-1)));
	}
}
