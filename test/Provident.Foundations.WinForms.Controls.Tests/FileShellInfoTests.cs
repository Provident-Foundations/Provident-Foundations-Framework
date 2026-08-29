using Provident.Foundations.Constants;
using Provident.Foundations.WinForms.Shell;

namespace Provident.Foundations.WinForms.Tests.Shell;

public class FileShellInfoTests
{
    [Fact]
    public void GetFileTypeDescription_WithoutExtension_ReturnsGenericDescription()
    {
        string? value = FileShellInfo.GetFileTypeDescription("README");

        Assert.Equal(FoundationConstants.FileDescGeneric, value);
    }

    [Theory]
    [InlineData(10, " bytes")]
    [InlineData(1024, " KB")]
    [InlineData(1048576, " MB")]
    public void FormatFileSize_ReturnsExpectedSuffix(long size, string suffix)
    {
        string value = FileShellInfo.FormatFileSize(size);

        Assert.EndsWith(suffix, value);
    }
}