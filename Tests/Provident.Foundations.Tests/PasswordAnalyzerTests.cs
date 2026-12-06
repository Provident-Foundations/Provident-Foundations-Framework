using Provident.Foundations.Security.Password;
using Xunit;

namespace Provident.Foundations.Tests;

public class PasswordAnalyzerTests
{
	[Fact]
	public void VerifyPasswordAndCalculateStrength_accepts_password_meeting_required_rules()
	{
		PasswordAnalysisResults passwordAnalysisResults = PasswordAnalyzer.VerifyPasswordAndCalculateStrength("aB3!xY7#");
		Assert.True(passwordAnalysisResults.IsValid);
		Assert.True(passwordAnalysisResults.HasRequiredLength);
		Assert.True(passwordAnalysisResults.HasLowerCaseCharacter);
		Assert.True(passwordAnalysisResults.HasUpperCaseCharacter);
		Assert.True(passwordAnalysisResults.HasNumber);
		Assert.True(passwordAnalysisResults.HasSpecialCharacter);
		Assert.True(passwordAnalysisResults.Score > 0);
	}

	[Fact]
	public void VerifyPasswordAndCalculateStrength_rejects_password_shorter_than_minimum()
	{
		PasswordAnalysisResults passwordAnalysisResults = PasswordAnalyzer.VerifyPasswordAndCalculateStrength("Ab3!xY7");
		Assert.False(passwordAnalysisResults.IsValid);
		Assert.False(passwordAnalysisResults.HasRequiredLength);
		Assert.Equal(0, passwordAnalysisResults.Score);
		Assert.Equal(PasswordScoreRange.Invalid, passwordAnalysisResults.ScoreCategory);
	}

	[Fact]
	public void VerifyPasswordAndCalculateStrength_leaves_null_password_unanalyzed()
	{
		PasswordAnalysisResults passwordAnalysisResults = PasswordAnalyzer.VerifyPasswordAndCalculateStrength(null);
		Assert.False(passwordAnalysisResults.IsValid);
		Assert.Equal(PasswordScoreRange.NotAnalyzed, passwordAnalysisResults.ScoreCategory);
	}
}
