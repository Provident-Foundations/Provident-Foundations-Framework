using Provident.Foundations.Validation;
using Xunit;

namespace Provident.Foundations.Tests.Validation;

public class ValidationMessageTests
{
	[Fact]
	public void Default_message_represents_success()
	{
		ValidationMessage validationMessage = new ValidationMessage();
		Assert.True(validationMessage.IsValid);
		Assert.Equal(string.Empty, validationMessage.ErrorMessage);
	}

	[Fact]
	public void Error_message_constructor_marks_result_invalid()
	{
		ValidationMessage validationMessage = new ValidationMessage("Required field is missing");
		Assert.False(validationMessage.IsValid);
		Assert.Equal(ValidationLevel.Error, validationMessage.Level);
		Assert.Equal("Required field is missing", validationMessage.ErrorMessage);
	}

	[Fact]
	public void Dispose_clears_attached_metadata()
	{
		ValidationMessage validationMessage = new ValidationMessage("warning", ValidationLevel.Warning)
		{
			PropertyName = "Name",
			Tag = new object()
		};
		validationMessage.Dispose();
		Assert.Null(validationMessage.ErrorMessage);
		Assert.Null(validationMessage.PropertyName);
		Assert.Null(validationMessage.Tag);
		Assert.Equal(ValidationLevel.NoneOrNotSpecified, validationMessage.Level);
	}

	[Fact]
	public void Collection_checks_all_entries_for_validity()
	{
		ValidationMessageCollection validationMessageCollection = new ValidationMessageCollection();
		Assert.True(validationMessageCollection.AreAllValid());
		validationMessageCollection.Add(new ValidationMessage("notice", ValidationLevel.Warning));
		Assert.True(validationMessageCollection.AreAllValid());
		validationMessageCollection.Add(new ValidationMessage("failure"));
		Assert.False(validationMessageCollection.AreAllValid());
	}
}
