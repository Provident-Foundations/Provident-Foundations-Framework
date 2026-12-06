using Provident.Foundations.Abstractions;
using Xunit;

namespace Provident.Foundations.Tests.Abstractions;

public class DisposableObjectBaseTests
{
	private sealed class DisposableProbe : DisposableObjectBase
	{
		public int DisposeCalls { get; private set; }

		public bool DisposedState => base.IsDisposed;

		protected override void Dispose(bool disposing)
		{
			DisposeCalls++;
			base.Dispose(disposing);
		}
	}

	[Fact]
	public void Dispose_raises_event_once_and_sets_disposed_state()
	{
		DisposableProbe disposableProbe = new DisposableProbe();
		int eventsRaised = 0;
		disposableProbe.Disposed += delegate
		{
			eventsRaised++;
		};
		disposableProbe.Dispose();
		disposableProbe.Dispose();
		Assert.True(disposableProbe.DisposedState);
		Assert.Equal(1, eventsRaised);
		Assert.Equal(2, disposableProbe.DisposeCalls);
	}
}
