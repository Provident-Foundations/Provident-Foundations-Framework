using System.Text.Json.Serialization;

namespace Provident.Foundations.Abstractions;

/// <summary>
/// Provides the base implementation of the <see cref="IDisposable"/>  pattern.
/// </summary>
public abstract class DisposableObjectBase : IDisposable
{
    /// <summary>
    /// Occurs when the instance is disposed.
    /// </summary>
    public event EventHandler? Disposed;

    /// <summary>
    /// Disposed flag.
    /// </summary>
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="DisposableObjectBase"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    protected DisposableObjectBase()
    {
    }
    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposing">
    /// <b>true</b> to release both managed and unmanaged resources;
    /// <b>false</b> to release only unmanaged resources.
    /// </param>
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _disposed = true;
            OnDisposed(EventArgs.Empty);
        }
    }

    /// <summary>
    /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;

        try
        {
            Dispose(true);
        }
        finally
        {
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }

    /// <summary>
    /// Finalizes an instance of the <see cref="DisposableObjectBase"/> class.
    /// </summary>
    ~DisposableObjectBase()
    {
        Dispose(false);
    }
    /// <summary>
    /// Gets a value indicating whether this instance is disposed.
    /// </summary>
    /// <value>
    /// <c>true</c> if this instance is disposed; otherwise, <c>false</c>.
    /// </value>
    [JsonIgnore()]
    protected bool IsDisposed => _disposed;
    /// <summary>
    /// Raises the <see cref="Disposed" /> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> instance containing the event data.
    /// </param>
    protected void OnDisposed(EventArgs e)
    {
        Disposed?.Invoke(this, e);
    }
}