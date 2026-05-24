using System.Collections.Generic;
using System.Drawing.Text;

namespace Lekhon.Fonts;

public class FontManager : IFontManager
{
    // A list of common Bangla fonts to check against for the MVP
    private readonly HashSet<string> _knownBanglaFonts = new(System.StringComparer.OrdinalIgnoreCase)
    {
        "SolaimanLipi",
        "Nikosh",
        "Kalpurush",
        "Siyam Rupali",
        "Vrinda",
        "Noto Sans Bengali",
        "Mukti Narrow"
    };

    public IEnumerable<string> GetInstalledBanglaFonts()
    {
        var banglaFonts = new List<string>();
        
        using var fontsCollection = new InstalledFontCollection();
        foreach (var fontFamily in fontsCollection.Families)
        {
            if (_knownBanglaFonts.Contains(fontFamily.Name))
            {
                banglaFonts.Add(fontFamily.Name);
            }
        }

        return banglaFonts;
    }
}
