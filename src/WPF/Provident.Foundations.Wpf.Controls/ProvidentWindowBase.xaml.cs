using System.Windows;
using System.Windows.Input;

namespace Provident.Foundations.Wpf.Controls;

/// <summary>
/// Provides a base definition for enhancing the standard WPF <see cref="Window"/> class.
/// </summary>
public class ProvidentWindowBase : Window, IDisposable
{
    #region Public Events
    /// <summary>
    /// Occurs when the instance is disposed.
    /// </summary>
    public event EventHandler? Disposed;
    #endregion

    #region Private Member Declarations
    /// <summary>
    /// The disposed flag.
    /// </summary>
    private bool _isDisposed;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="ProvidentWindowBase"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public ProvidentWindowBase()
    {
    }

    /// <summary>
    /// Cleans up any resources being used.
    /// </summary>
    /// <param name="disposing">
    /// <b>true</b> if managed resources should be disposed; otherwise, <b>false</b>.
    /// </param>
    protected virtual void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            if (disposing)
            {
                Disposed?.Invoke(this, EventArgs.Empty);
            }
            _isDisposed = true;
        }
    }

    /// <summary>
    /// Cleans up any resources being used.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Class destructor.
    /// </summary>
    ~ProvidentWindowBase()
    {
        Dispose(false);

    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets a value indicating whether the instance has been disposed.
    /// </summary>
    /// <value>
    /// <b>true</b> if the instance has been disposed; otherwise, <b>false</b>.
    /// </value>
    public bool IsDisposed => _isDisposed;
    #endregion

    #region Protected Method Overrides
    /// <summary>
    /// Raises the <see cref="Activated"/> event.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnActivated(EventArgs e)
    {
        AssignEventHandlers();
        base.OnActivated(e);
    }

    /// <summary>
    /// Raises the <see cref="Closed"/> event.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
    }

    /// <summary>
    /// Raises the <see cref="Deactivated"/> event.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnDeactivated(EventArgs e)
    {
        RemoveEventHandlers();
        base.OnDeactivated(e);
    }

    /// <summary>
    /// Initializes the window and its components.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
    }

    #endregion

    #region Protected Methods
    /// <summary>
    /// Creates and assigns the event handlers for the controls on the window.
    /// </summary>
    protected virtual void AssignEventHandlers()
    {
    }

    /// <summary>
    /// Removes the event handlers for the controls on the window.
    /// </summary>
    protected virtual void RemoveEventHandlers()
    {
    }

    /// <summary>
    /// Sets the state of the dialog when idle.
    /// </summary>
    protected virtual void SetIdleState()
    {
        ForceCursor = true;
        Cursor = Cursors.Arrow;

        var mainContent = Content as FrameworkElement;

        if (mainContent is not null)
        {
            mainContent.IsEnabled = false;
        }
    }


    /// <summary>
    /// Sets the state of the dialog when busy.
    /// </summary>
    protected virtual void SetBusyState()
    {
        ForceCursor = true;
        Cursor = Cursors.Wait;
        var mainContent = Content as FrameworkElement;

        if (mainContent is not null)
        {
            mainContent.IsEnabled = true;
        }
    }

    /// <summary>
    /// Sets the state of the controls on the dialog based on the current state.
    /// </summary>
    protected virtual void SetDisplayState()
    {

    }


    /// <summary>
    /// Sets the state of the controls on the dialog based on the user's security information.
    /// </summary>
    /// <remarks>
    /// This provides an overridable routine for setting role-based or user-based security in the UI.
    /// </remarks>
    protected virtual void SetSecurityState()
    {

    }

    /// <summary>
    /// Sets the state of the dialog.
    /// </summary>
    protected void SetState()
    {
        SetDisplayState();
        SetSecurityState();
    }
    #endregion

}