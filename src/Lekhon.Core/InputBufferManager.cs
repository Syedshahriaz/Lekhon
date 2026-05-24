using System.Text;

namespace Lekhon.Core;

public class InputBufferManager : IInputBufferManager
{
    private readonly StringBuilder _buffer = new();

    public string CurrentBuffer => _buffer.ToString();

    public void Append(char c)
    {
        _buffer.Append(c);
    }

    public void Clear()
    {
        _buffer.Clear();
    }
}
