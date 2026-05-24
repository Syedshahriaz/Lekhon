using System;

namespace Lekhon.KeyboardHook;

public class KeyPressedEventArgs : EventArgs
{
    public int VirtualKeyCode { get; set; }
    public bool Handled { get; set; } // Set to true to swallow the key press
}

public interface IKeyboardHookService : IDisposable
{
    event EventHandler<KeyPressedEventArgs> KeyPressed;
    void Start();
    void Stop();
}
