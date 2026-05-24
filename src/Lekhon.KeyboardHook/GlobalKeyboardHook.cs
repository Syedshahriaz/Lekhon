using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Serilog;

namespace Lekhon.KeyboardHook;

public class GlobalKeyboardHook : IKeyboardHookService
{
    private IntPtr _hookId = IntPtr.Zero;
    private Win32Api.LowLevelKeyboardProc _proc;

    public event EventHandler<KeyPressedEventArgs>? KeyPressed;

    public GlobalKeyboardHook()
    {
        _proc = HookCallback;
    }

    public void Start()
    {
        if (_hookId == IntPtr.Zero)
        {
            _hookId = SetHook(_proc);
            Log.Information("Global keyboard hook started.");
        }
    }

    public void Stop()
    {
        if (_hookId != IntPtr.Zero)
        {
            Win32Api.UnhookWindowsHookEx(_hookId);
            _hookId = IntPtr.Zero;
            Log.Information("Global keyboard hook stopped.");
        }
    }

    private IntPtr SetHook(Win32Api.LowLevelKeyboardProc proc)
    {
        using (Process curProcess = Process.GetCurrentProcess())
        using (ProcessModule curModule = curProcess.MainModule!)
        {
            return Win32Api.SetWindowsHookEx(Win32Api.WH_KEYBOARD_LL, proc,
                Win32Api.GetModuleHandle(curModule.ModuleName), 0);
        }
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && (wParam == (IntPtr)Win32Api.WM_KEYDOWN || wParam == (IntPtr)Win32Api.WM_SYSKEYDOWN))
        {
            int vkCode = Marshal.ReadInt32(lParam);
            var eventArgs = new KeyPressedEventArgs { VirtualKeyCode = vkCode };
            
            KeyPressed?.Invoke(this, eventArgs);

            if (eventArgs.Handled)
            {
                // Swallow the key press so it doesn't go to other apps
                return (IntPtr)1;
            }
        }

        return Win32Api.CallNextHookEx(_hookId, nCode, wParam, lParam);
    }

    public void Dispose()
    {
        Stop();
    }
}
