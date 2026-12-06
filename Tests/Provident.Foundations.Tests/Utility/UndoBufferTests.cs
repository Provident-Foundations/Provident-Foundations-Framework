using Provident.Foundations.Utility;
using Xunit;

namespace Provident.Foundations.Tests.Utility;

public class UndoBufferTests
{
	[Fact]
	public void Add_and_GetLast_use_LIFO_order_and_raise_change_events()
	{
		using UndoBuffer<string> undoBuffer = new UndoBuffer<string>();
		int changes = 0;
		undoBuffer.UndoBufferChanged += delegate
		{
			changes++;
		};
		undoBuffer.Add("first");
		undoBuffer.Add("second");
		Assert.True(undoBuffer.HasData);
		Assert.True(undoBuffer.IsSame("second"));
		Assert.Equal("second", undoBuffer.GetLast());
		Assert.Equal("first", undoBuffer.GetLast());
		Assert.Null(undoBuffer.GetLast());
		Assert.False(undoBuffer.HasData);
		Assert.Equal(4, changes);
	}
}
