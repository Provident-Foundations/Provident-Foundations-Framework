using System;
using System.IO;
using Provident.Foundations.IO.Mru;
using Xunit;

namespace Provident.Foundations.Tests.IO.Mru;

public class MruFileEntryListTests
{
	[Fact]
	public void AddFile_contains_and_remove_use_case_insensitive_file_names()
	{
		MruFileEntryList mruFileEntryList = new MruFileEntryList();
		mruFileEntryList.AddFile("C:\\Docs\\Report.txt", "Quarterly report");
		Assert.True(mruFileEntryList.ContainsFile("c:\\docs\\report.TXT"));
		Assert.Equal("Quarterly report", mruFileEntryList[0].DisplayText);
		Assert.Equal("Report.txt", mruFileEntryList[0].FileNameOnly);
		mruFileEntryList.RemoveFile("c:\\docs\\report.txt");
		Assert.Empty(mruFileEntryList);
		Assert.False(mruFileEntryList.ContainsFile("C:\\Docs\\Report.txt"));
	}

	[Fact]
	public void Save_and_populate_stream_round_trip_entry_fields()
	{
		MruFileEntryList mruFileEntryList = new MruFileEntryList
		{
			new MruFileEntry
			{
				Id = 42,
				DisplayText = "Report",
				FileName = "C:\\Docs\\Report.txt",
				MruData = "custom value",
				Permissions = 3
			}
		};
		using MemoryStream memoryStream = new MemoryStream();
		mruFileEntryList.SaveToStream(memoryStream);
		memoryStream.Position = 0L;
		MruFileEntryList collection = new MruFileEntryList(memoryStream);
		MruFileEntry mruFileEntry = Assert.Single(collection);
		Assert.Equal(42, mruFileEntry.Id);
		Assert.Equal("Report", mruFileEntry.DisplayText);
		Assert.Equal("C:\\Docs\\Report.txt", mruFileEntry.FileName);
		Assert.Equal("custom value", mruFileEntry.MruData);
		Assert.Equal(3, mruFileEntry.Permissions);
	}

	[Fact]
	public void PopulateFromStream_rejects_unreadable_streams()
	{
		MruFileEntryList entries = new MruFileEntryList();
		Assert.Throws<ArgumentException>(delegate
		{
			Stream? nullStream = null;
			entries.PopulateFromStream(nullStream);
		});
	}
}
