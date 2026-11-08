namespace Provident.Foundations.Wpf.Controls.ErrorList;

/// <summary>
/// Provides an event arguments definition for communicating <see cref="ErrorEntry"/> instances.
/// </summary>
public class ErrorEntryEventArgs : EventArgs
{
    public ErrorEntryEventArgs()
    {

    }
    public ErrorEntryEventArgs(ErrorEntry entry)
    {
        Entry = entry;
    }
    ~ErrorEntryEventArgs()
    {
        Entry = null;
    }

    public ErrorEntry? Entry { get; set; }
}

