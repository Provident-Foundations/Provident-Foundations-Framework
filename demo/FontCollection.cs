using Provident.Foundations.Collections;
using System.Drawing.Text;

namespace Provident.Foundations.Demo.UI;


/// <summary>
/// Contains a list of installed Windows Fonts.
/// </summary>
public sealed class FontCollection : NamedIndexCollection<Font>
{
    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="FontCollection"/> class.
    /// </summary>
    public FontCollection()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FontCollection"/> class.
    /// </summary>
    /// <param name="fontList">
    /// An <see cref="IEnumerable{T}"/> list of <see cref="Font"/> instances to add to the collection.
    /// </param>
    public FontCollection(IEnumerable<Font> fontList)
    {
        AddRange(fontList);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FontCollection"/> class.
    /// </summary>
    /// <param name="installedFonts">
    /// A <see cref="InstalledFontCollection"/> instance containing the list of installed fonts.
    /// </param>
    public FontCollection(InstalledFontCollection installedFonts)
    {
        foreach(var fontInstance in installedFonts.Families)
        {
            Add(new Font(fontInstance, 12F));
        }
    }

    /// <summary>
    /// Gets the name / key value of the specified instance.
    /// </summary>
    /// <param name="item">
    /// The <see cref="Font"/> instance being added to the collection.
    /// </param>
    /// <returns>
    /// A string containing the font family name.
    /// </returns>
    protected override string GetName(Font item)
    {
        return item.FontFamily.Name;
    }
    #endregion

    #region Public Method / Function Overrides
    /// <summary>
    /// Removes all elements from the <see cref="FontCollection" />.
    /// </summary>
    /// <remarks>
    /// Calling this clear method will invoke <see cref="Font.Dispose"/> on all the contained font instances.
    /// </remarks>
    public override void Clear()
    {
        int length = Count;
        for(int index = length-1; index>=0; index--)
        {
            this[index].Dispose();
        }
        base.Clear();
    }
    #endregion

}
