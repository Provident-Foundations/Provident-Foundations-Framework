using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows;

namespace Provident.Foundations.Wpf.Controls.Mvvm;

/// <summary>
/// Provides the base implementation for view models.
/// </summary>
public abstract class ViewModelBase : ObservableObject, IDisposable
{
    #region Public Events
    /// <summary>
    /// Occurs when the instance is disposed.
    /// </summary>
    public event EventHandler? Disposed;
    #endregion

    #region Private Member Declarations
    /// <summary>
    /// Disposed flag.
    /// </summary>
    private bool _disposed;
    /// <summary>
    /// The optional reference to the parent the view model is attached to.
    /// </summary>
    private FrameworkElement? _parentReference;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="ViewModelBase"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    protected ViewModelBase()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ViewModelBase"/> class.
    /// </summary>
    /// <param name="parentReference">
    /// A reference to the WPF control or framework element the view model is being attached to.
    /// </param>
    protected ViewModelBase(FrameworkElement parentReference)
    {
        _parentReference = parentReference;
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
            OnDisposed(EventArgs.Empty);
        }
        _parentReference = null;
        _disposed = true;

    }

    /// <summary>
    /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Finalizes an instance of the <see cref="ViewModelBase"/> class.
    /// </summary>
    ~ViewModelBase()
    {
        Dispose(false);
    }
    #endregion

    #region Public Properties
    #endregion

    #region Protected 
    #endregion


    #region Event Methods
    /// <summary>
    /// Raises the <see cref="Disposed"/> event.
    /// </summary>
    /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
    private void OnDisposed(EventArgs e)
    {
        Disposed?.Invoke(this, e);
    }
    #endregion

    #region Protected Properties
    /// <summary>
    /// Gets the reference to the parent element the view model is attached to.
    /// </summary>
    /// <value>
    /// A <see cref="FrameworkElement"/> instance if provided; otherwise, <b>null</b>.
    /// </value>
    public FrameworkElement? Parent
    {
        get => _parentReference;
    }
    #endregion
}