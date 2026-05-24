using System.Collections.Generic;

namespace Lekhon.Fonts;

public interface IFontManager
{
    IEnumerable<string> GetInstalledBanglaFonts();
}
