namespace Provident.Foundations.Wpf.Controls.SolutionExplorer
{
    /// <summary>
    /// Provides an event arguments definition for events that reference <see cref="SolutionExplorerNode"/> instances.
    /// </summary>
    public sealed class SolutionExplorerNodeEventArgs : EventArgs
    {
        public SolutionExplorerNodeEventArgs(SolutionExplorerNode node)
        {
            Node = node;
        }
        ~SolutionExplorerNodeEventArgs()
        {
            Node = null;
        }
        public SolutionExplorerNode? Node { get; set; }
    }
}
