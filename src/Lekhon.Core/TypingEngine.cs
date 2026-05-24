using System;
using Lekhon.KeyboardHook;
using Lekhon.Layouts;

namespace Lekhon.Core;

public class TypingEngine : IDisposable
{
    private readonly IKeyboardHookService _keyboardHook;
    private readonly ITextInjectionService _textInjection;
    private readonly IMappingResolver _mappingResolver;
    private readonly IInputBufferManager _bufferManager;
    private readonly IUnicodeComposer _composer;

    public bool IsTypingEnabled { get; set; } = true;

    public TypingEngine(
        IKeyboardHookService keyboardHook,
        ITextInjectionService textInjection,
        IMappingResolver mappingResolver,
        IInputBufferManager bufferManager,
        IUnicodeComposer composer)
    {
        _keyboardHook = keyboardHook;
        _textInjection = textInjection;
        _mappingResolver = mappingResolver;
        _bufferManager = bufferManager;
        _composer = composer;

        _keyboardHook.KeyPressed += OnKeyPressed;
    }

    private string _lastInjectedUnicode = "";

    private void OnKeyPressed(object? sender, KeyPressedEventArgs e)
    {
        if (!IsTypingEnabled) return;

        char keyChar = (char)e.VirtualKeyCode;
        
        if (char.IsLetterOrDigit(keyChar))
        {
            bool isShift = (Lekhon.KeyboardHook.Win32Api.GetKeyState(Lekhon.KeyboardHook.Win32Api.VK_SHIFT) & 0x8000) != 0;
            bool isCapsLock = (Lekhon.KeyboardHook.Win32Api.GetKeyState(Lekhon.KeyboardHook.Win32Api.VK_CAPITAL) & 0x0001) != 0;
            bool isUpper = isShift ^ isCapsLock;
            
            char c = isUpper ? char.ToUpper(keyChar) : char.ToLower(keyChar);
            string newBuffer = _bufferManager.CurrentBuffer + c;
            
            string? mapped = _mappingResolver.ResolveMapping(newBuffer);
            
            if (mapped != null)
            {
                // Remove the previously injected characters for the old buffer
                for(int i = 0; i < _lastInjectedUnicode.Length; i++)
                {
                    _textInjection.SendBackspace();
                }

                string composed = _composer.Compose(mapped, "");
                _textInjection.InjectUnicode(composed);
                
                _lastInjectedUnicode = composed;
                _bufferManager.Clear();
                foreach (var ch in newBuffer) _bufferManager.Append(ch); // update buffer
                
                if (!_mappingResolver.IsPartialMatch(newBuffer))
                {
                    _bufferManager.Clear();
                    _lastInjectedUnicode = "";
                }
                
                e.Handled = true;
            }
            else if (_mappingResolver.IsPartialMatch(newBuffer))
            {
                // Partial match but no full match (rare, but handles dead keys)
                for(int i = 0; i < _lastInjectedUnicode.Length; i++)
                {
                    _textInjection.SendBackspace();
                }
                
                _lastInjectedUnicode = "";
                _bufferManager.Clear();
                foreach (var ch in newBuffer) _bufferManager.Append(ch); // update buffer
                
                e.Handled = true;
            }
            else
            {
                // No match for newBuffer. 
                // Let's check if the current character 'c' alone is a match
                string? singleMapped = _mappingResolver.ResolveMapping(c.ToString());
                if (singleMapped != null)
                {
                    string composed = _composer.Compose(singleMapped, "");
                    _textInjection.InjectUnicode(composed);
                    
                    if (_mappingResolver.IsPartialMatch(c.ToString()))
                    {
                        _bufferManager.Clear();
                        _bufferManager.Append(c);
                        _lastInjectedUnicode = composed;
                    }
                    else
                    {
                        _bufferManager.Clear();
                        _lastInjectedUnicode = "";
                    }
                    e.Handled = true;
                }
                else if (_mappingResolver.IsPartialMatch(c.ToString()))
                {
                    _bufferManager.Clear();
                    _bufferManager.Append(c);
                    _lastInjectedUnicode = "";
                    e.Handled = true;
                }
                else
                {
                    _bufferManager.Clear();
                    _lastInjectedUnicode = "";
                    // Not handled, let it type English
                }
            }
        }
        else
        {
            // If they press Space, Enter, or Backspace, clear the internal buffer
            if (e.VirtualKeyCode == 0x20 || e.VirtualKeyCode == 0x0D || e.VirtualKeyCode == 0x08)
            {
                _bufferManager.Clear();
                _lastInjectedUnicode = "";
            }
        }
    }

    public void Dispose()
    {
        _keyboardHook.KeyPressed -= OnKeyPressed;
    }
}
