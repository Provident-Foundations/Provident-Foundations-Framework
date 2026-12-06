using Provident.Foundations.Common;
using Xunit;

namespace Provident.Foundations.Tests.Common;

public class CaseInsensitiveStringDictionaryTests
{
	[Fact]
	public void Keys_are_case_insensitive_and_original_key_casing_is_preserved()
	{
		using CaseInsensitiveStringDictionary<int> caseInsensitiveStringDictionary = new CaseInsensitiveStringDictionary<int>();
		caseInsensitiveStringDictionary.Add("Account", 12);
		Assert.Equal(12, caseInsensitiveStringDictionary["ACCOUNT"]);
		Assert.True(caseInsensitiveStringDictionary.ContainsKey("account"));
		Assert.Equal("Account", Assert.Single(caseInsensitiveStringDictionary.Keys));
		caseInsensitiveStringDictionary["aCcOuNt"] = 15;
		Assert.Equal(15, caseInsensitiveStringDictionary["Account"]);
		Assert.True(caseInsensitiveStringDictionary.Remove("Account"));
		Assert.False(caseInsensitiveStringDictionary.ContainsKey("account"));
		Assert.Empty(caseInsensitiveStringDictionary);
	}
}
