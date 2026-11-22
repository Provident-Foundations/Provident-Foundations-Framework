using System.Collections.ObjectModel;

namespace Provident.Foundations.VisualStudio.Win32.UI.SolutionExplorer.Data.Abstractions;

/// <summary>
/// Provides the base definition for collections containing <see cref="ISolutionExplorerTreeData"/>
/// instances.
/// </summary>
/// <typeparam name="T">
/// The data type of the type being stored in the collection.
/// </typeparam>
public abstract class SeCollectionBase<T> : ObservableCollection<T> where T : ISolutionExplorerTreeData
{
    #region Private Member Declarations
    private Dictionary<string, T> _itemRegistry;
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="SeCollectionBase{T}"/> class.
    /// </summary>
    protected SeCollectionBase()
    {
        _itemRegistry = new Dictionary<string, T>();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SeCollectionBase{T}"/> class using the specified source data.
    /// </summary>
    /// <param name="sourceData">
    /// The source data to initialize the collection with.
    /// </param>
    protected SeCollectionBase(IEnumerable<T> sourceData) : base()
    {
        _itemRegistry = new Dictionary<string, T>();
        foreach (T item in sourceData)
        {
            Add(item);
        }
    }
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Removes all items from the collection.
    /// </summary>
    protected override void ClearItems()
    {
        _itemRegistry?.Clear();
        base.ClearItems();
    }

    /// <summary>
    /// Inserts an item into the collection at the specified index.
    /// </summary>
    /// <param name="index">
    /// An integer specifying the ordinal index.
    /// </param>
    /// <param name="item">
    /// The instance to be inserted.
    /// </param>
    protected override void InsertItem(int index, T item)
    {
        if (_itemRegistry.TryAdd(item.Name, item))
        {
            base.InsertItem(index, item);
        }
    }

    /// <summary>
    /// Removes the item at the specified index from the collection.
    /// </summary>
    /// <param name="index">
    /// The ordinal index of the item to be removed.
    /// </param>
    protected override void RemoveItem(int index)
    {
        T item = base[index];
        _itemRegistry.Remove(item.Name);
        base.RemoveItem(index);
    }

    /// <summary>
    /// Replaces the item at the specified index with the specified item.
    /// </summary>
    /// <param name="index">
    /// An integer specifying the ordinal index.
    /// </param>
    /// <param name="item">
    /// The new <typeparamref name="T"/> instance replacing the old one.
    /// </param>
    protected override void SetItem(int index, T item)
    {
        _itemRegistry[item.Name] = item;
        base.SetItem(index, item);
    }
    #endregion
}
