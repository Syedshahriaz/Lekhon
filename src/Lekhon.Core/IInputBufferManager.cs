namespace Lekhon.Core;

public interface IInputBufferManager
{
    string CurrentBuffer { get; }
    void Append(char c);
    void Clear();
}
