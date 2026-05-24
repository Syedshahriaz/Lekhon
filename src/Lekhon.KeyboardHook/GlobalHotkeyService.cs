using System;

namespace Lekhon.KeyboardHook;

public class GlobalHotkeyService : IHotkeyService
{
    private IntPtr _hwnd = IntPtr.Zero;
    private readonly int _id = 9000; // Arbitrary ID for the hotkey
    
    public event EventHandler? HotkeyPressed;

    public void Initialize(IntPtr hwnd)
    {
        _hwnd = hwnd;
    }

    public bool RegisterHotkey(uint modifiers, uint key)
    {
        if (_hwnd == IntPtr.Zero) return false;
        
        UnregisterHotkey();
        return Win32Api.RegisterHotKey(_hwnd, _id, modifiers, key);
    }

    public void UnregisterHotkey()
    {
        if (_hwnd != IntPtr.Zero)
        {
            Win32Api.UnregisterHotKey(_hwnd, _id);
        }
    }

    public void HandleWindowMessage(int msg, IntPtr wParam)
    {
        if (msg == Win32Api.WM_HOTKEY && wParam.ToInt32() == _id)
        {
            HotkeyPressed?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Dispose()
    {
        UnregisterHotkey();
    }
}
