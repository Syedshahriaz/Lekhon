using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using Lekhon.Config;
using Lekhon.Core;
using Lekhon.Fonts;
using Lekhon.KeyboardHook;
using Lekhon.Layouts;
using Lekhon.UI.ViewModels;
using Hardcodet.Wpf.TaskbarNotification;
using System.Drawing;

namespace Lekhon.UI;

public partial class App : Application
{
    private ServiceProvider _serviceProvider = null!;
    private TaskbarIcon _taskbarIcon = null!;
    private TypingEngine _typingEngine = null!;
    private IKeyboardHookService _keyboardHook = null!;
    private IHotkeyService _hotkeyService = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            _serviceProvider = serviceCollection.BuildServiceProvider();

            _taskbarIcon = new TaskbarIcon
            {
                Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location),
                ToolTipText = "Lekhon Bangla Typing"
            };
            
            var contextMenu = new ContextMenu();

            var toggleMenuItem = new MenuItem { Header = "Enable Bangla (Ctrl+Alt+B)", IsCheckable = true, IsChecked = true };
            toggleMenuItem.Click += (s, args) => 
            {
                _typingEngine.IsTypingEnabled = toggleMenuItem.IsChecked;
            };

            var settingsMenuItem = new MenuItem { Header = "Settings" };
            settingsMenuItem.Click += (s, args) => ShowSettings();
            
            var exitMenuItem = new MenuItem { Header = "Exit" };
            exitMenuItem.Click += (s, args) => Shutdown();

            contextMenu.Items.Add(toggleMenuItem);
            contextMenu.Items.Add(new Separator());
            contextMenu.Items.Add(settingsMenuItem);
            contextMenu.Items.Add(exitMenuItem);
            _taskbarIcon.ContextMenu = contextMenu;

            _keyboardHook = _serviceProvider.GetRequiredService<IKeyboardHookService>();
            _keyboardHook.Start();

            _typingEngine = _serviceProvider.GetRequiredService<TypingEngine>();
            _typingEngine.IsTypingEnabled = true;

            // Hotkey setup
            _hotkeyService = _serviceProvider.GetRequiredService<IHotkeyService>();
            var dummyWindow = new Window();
            var helper = new WindowInteropHelper(dummyWindow);
            var hwnd = helper.EnsureHandle();
            HwndSource.FromHwnd(hwnd)?.AddHook(HwndHook);
            _hotkeyService.Initialize(hwnd);
            
            // MOD_CONTROL | MOD_ALT = 0x0002 | 0x0001 = 3, B = 0x42
            _hotkeyService.RegisterHotkey(3, 0x42); 
            _hotkeyService.HotkeyPressed += (s, args) => 
            {
                _typingEngine.IsTypingEnabled = !_typingEngine.IsTypingEnabled;
                toggleMenuItem.IsChecked = _typingEngine.IsTypingEnabled;
                _taskbarIcon.ShowBalloonTip("Lekhon", _typingEngine.IsTypingEnabled ? "Bangla Typing Enabled" : "English Typing Enabled", BalloonIcon.Info);
            };
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Startup failed: {ex.Message}\n{ex.StackTrace}", "Lekhon Error", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
        }
    }

    private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        _hotkeyService.HandleWindowMessage(msg, wParam);
        return IntPtr.Zero;
    }

    private void ShowSettings()
    {
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
        mainWindow.Activate();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        string baseDir = AppContext.BaseDirectory;
        
        var settingsManager = new SettingsManager(System.IO.Path.Combine(baseDir, "settings"));
        services.AddSingleton<ISettingsManager>(settingsManager);
        
        var layoutManager = new LayoutManager(System.IO.Path.Combine(baseDir, "layouts"));
        layoutManager.LoadLayout(System.IO.Path.Combine(baseDir, "layouts", settingsManager.Current.ActiveLayout));
        services.AddSingleton<ILayoutManager>(layoutManager);
        
        services.AddSingleton<IFontManager, FontManager>();

        services.AddSingleton<IKeyboardHookService, GlobalKeyboardHook>();
        services.AddSingleton<ITextInjectionService, TextInjectionService>();
        services.AddSingleton<IHotkeyService, GlobalHotkeyService>();

        services.AddSingleton<IInputBufferManager, InputBufferManager>();
        services.AddSingleton<IUnicodeComposer, UnicodeComposer>();
        services.AddSingleton<IMappingResolver, MappingResolver>();

        services.AddSingleton<TypingEngine>();

        services.AddTransient<MainViewModel>();
        services.AddTransient<MainWindow>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _hotkeyService?.Dispose();
        _taskbarIcon?.Dispose();
        _keyboardHook?.Stop();
        _keyboardHook?.Dispose();
        base.OnExit(e);
    }
}
