using System.Drawing.Text;

namespace Provident.Foundations.Demo.UI;

/// <summary>
/// Provides a static mechanism for loading and storing the list of installed Windows Fonts.
/// </summary>
public static class ApplicationFontCache
{
    /// <summary>
    /// Contains the list of installed fonts provided by the system.
    /// </summary>
    private static InstalledFontCollection _installedFonts;
    /// <summary>
    /// Contains a list of font instances by name.
    /// </summary>
    private static FontCollection _namedFonts;

    /// <summary>
    /// Initializes the static instance of the <see cref="ApplicationFontCache"/>.
    /// </summary>
    static ApplicationFontCache()
    {
        _installedFonts = new InstalledFontCollection();
        _namedFonts = new FontCollection(_installedFonts);
    }

    /// <summary>
    /// Gets the static reference to the list of fonts in the cache.
    /// </summary>
    /// <value>
    /// A <see cref="FontCollection"/> instance containing the list.
    /// </value>
    /// 
    public static FontCollection Fonts => _namedFonts;

    /// <summary>
    /// Clears and reloads the contents of the font cache.
    /// </summary>
    public static void Reset()
    {
        _namedFonts?.Clear();
        _installedFonts = new InstalledFontCollection();
        _namedFonts = new FontCollection(_installedFonts);
    }
}
