namespace Lekhon.Core;

public class UnicodeComposer : IUnicodeComposer
{
    public string Compose(string newChar, string previousContext)
    {
        // Basic composition
        // Jukto letters (like n + d = nd) would be handled by generating the virama (্) dynamically
        return newChar;
    }
}
