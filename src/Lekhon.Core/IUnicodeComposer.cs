namespace Lekhon.Core;

public interface IUnicodeComposer
{
    string Compose(string newChar, string previousContext);
}
