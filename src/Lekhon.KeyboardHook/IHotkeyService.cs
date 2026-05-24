using System;

namespace Lekhon.KeyboardHook;

public interface IHotkeyService : IDisposable
{
    event EventHandler HotkeyPressed;
    void Initialize(IntPtr hwnd);
    bool RegisterHotkey(uint modifiers, uint key);
    void UnregisterHotkey();
    void HandleWindowMessage(int msg, IntPtr wParam);
}
