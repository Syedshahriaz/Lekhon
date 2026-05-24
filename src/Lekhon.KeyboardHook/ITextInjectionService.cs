namespace Lekhon.KeyboardHook;

public interface ITextInjectionService
{
    void InjectUnicode(string text);
    void SendBackspace();
}
