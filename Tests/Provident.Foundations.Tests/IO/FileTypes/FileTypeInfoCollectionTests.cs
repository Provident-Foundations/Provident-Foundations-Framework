using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Provident.Foundations.IO.FileTypes;
using Xunit;

namespace Provident.Foundations.Tests.IO.FileTypes;

public class FileTypeInfoCollectionTests
{
	[Fact]
	public void Indexer_finds_initial_and_later_entries_case_insensitively()
	{
		FileTypeInfo fileTypeInfo = new FileTypeInfo
		{
			Extension = ".txt",
			Description = "Text"
		};
		int num = 1;
		List<FileTypeInfo> list = new List<FileTypeInfo>(num);
		CollectionsMarshal.SetCount(list, num);
		CollectionsMarshal.AsSpan(list)[0] = fileTypeInfo;
		using FileTypeInfoCollection fileTypeInfoCollection = new FileTypeInfoCollection(list);
		FileTypeInfo fileTypeInfo2 = new FileTypeInfo
		{
			Extension = ".json",
			Description = "JSON"
		};
		fileTypeInfoCollection.Add(fileTypeInfo2);
		Assert.Same(fileTypeInfo, fileTypeInfoCollection[".TXT"]);
		Assert.Same(fileTypeInfo2, fileTypeInfoCollection[".JSON"]);
		Assert.Null(fileTypeInfoCollection[".missing"]);
	}

	[Fact]
	public void Dispose_clears_entries_and_disables_indexer()
	{
		int num = 1;
		List<FileTypeInfo> list = new List<FileTypeInfo>(num);
		CollectionsMarshal.SetCount(list, num);
		CollectionsMarshal.AsSpan(list)[0] = new FileTypeInfo
		{
			Extension = ".txt"
		};
		FileTypeInfoCollection fileTypes = new FileTypeInfoCollection(list);
		fileTypes.Dispose();
		Assert.Empty(fileTypes);
		Assert.Throws<ObjectDisposedException>(() => fileTypes[".txt"]);
	}
}
