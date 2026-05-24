# Lekhon Development Documentation

This document tracks the ongoing development of the **Lekhon — Bangla Unicode Typing Software**. It serves as an internal log to recall project structure, completed implementations, and what's next.

## Architecture Status

**Solution:** `Lekhon.slnx`
**Directory Structure:** Clean MVVM / Clean Architecture structure with separation of concerns.

### Project Dependencies
* **Lekhon.UI**: Depends on all other projects (Composition Root).
* **Lekhon.Core**: Depends on `Lekhon.Layouts`, `Lekhon.Config`, and `Lekhon.KeyboardHook`.
* **Lekhon.KeyboardHook**: Independent (Interfaces and OS-level hooks).
* **Lekhon.Layouts**: Independent (JSON parsing logic).
* **Lekhon.Config**: Independent (User settings).
* **Lekhon.Fonts**: Independent.

---

## Completed Phases

### Phase 1 — Foundation (Completed)
* Initialized `Lekhon.slnx` and all internal `.csproj` libraries.
* Wired up cross-project references.
* Installed essential NuGet packages: `CommunityToolkit.Mvvm`, `Newtonsoft.Json`, `Hardcodet.NotifyIcon.Wpf`, `Serilog`, `Microsoft.Extensions.DependencyInjection`.
* Prepared folder structure (`layouts/`, `fonts/`, `installer/`, etc.).
* Added initial placeholder JSON layouts (`phonetic.json`, `bijoy.json`, `custom.json`).

### Phase 2 — Keyboard Engine (Completed)
* **Location:** `Lekhon.KeyboardHook`
* `Win32Api.cs`: Configured P/Invoke definitions (`SetWindowsHookEx`, `SendInput`).
* `GlobalKeyboardHook.cs`: Implemented global keystroke capture logic. Provides `KeyPressed` event and allows swallowing keystrokes so OS doesn't print raw English letters.
* `TextInjectionService.cs`: Provides Unicode string injection and backspace simulation back to the OS.

### Phase 3 — Layout Engine (Completed)
* **Location:** `Lekhon.Layouts`
* `KeyboardLayout.cs`: Data model for JSON layout definition.
* `LayoutManager.cs`: Loads JSON layouts and tracks the active layout.
* `MappingResolver.cs`: Logic to resolve user input against the layout mappings. Crucially includes `IsPartialMatch` for multi-key sequences (e.g., detecting if `k` is the start of `kh`).

### Phase 4 — Unicode Composition (Completed)
* **Location:** `Lekhon.Core`
* `InputBufferManager.cs`: Accumulates typed keys dynamically.
* `UnicodeComposer.cs`: Base processor ready to handle Kar placement and Jukto letter rules (via virama `্`).
* `TypingEngine.cs`: The core coordinator. Hooks into `GlobalKeyboardHook`, resolves keystrokes via `MappingResolver`, handles partial matches, clears OS letters via `TextInjectionService.SendBackspace`, and pushes Unicode out.

---

## Pending Phases

### Phase 5 — Configuration System (Completed)
* **Location:** `Lekhon.Config` and `Lekhon.Fonts`
* `AppSettings.cs`: Model defining settings state (Layout, Font, Hotkey, Autostart).
* `SettingsManager.cs`: Handles saving and loading JSON preferences from `settings.json`.
* `FontManager.cs`: Uses `System.Drawing.Text.InstalledFontCollection` to detect available Bangla fonts installed on the system.

### Phase 6 — Activation System (Completed)
* **Location:** `Lekhon.KeyboardHook`
* `IHotkeyService.cs` & `GlobalHotkeyService.cs`: Implements `RegisterHotKey` Windows API. Relies on the UI window handle (`HWND`) to listen for `WM_HOTKEY` system messages and triggers `HotkeyPressed` event so `TypingEngine` can toggle.

### Phase 7 — UI & Settings (Completed)
* **Location:** `Lekhon.UI`
* `MainViewModel.cs`: Combines data from `SettingsManager`, `LayoutManager`, and `FontManager` so the UI can bind to it effortlessly via MVVM.
* `MainWindow.xaml`: The WPF Settings Window containing ComboBoxes for Layout and Font switching.
* `App.xaml.cs`: The Composition Root! Removed default `StartupUri`, set up Microsoft Dependency Injection (`ServiceCollection`), initialized all engines, and built the `TaskbarIcon` (System Tray menu).
* Now, the app launches silently to the system tray, capturing keystrokes globally, and toggling Bangla input via `Ctrl+Alt+B`. Users can right-click the tray icon to visually toggle between Bangla and English mode, open Settings, or Exit.

### Phase 8 — Installer & Testing (Completed)
* **Location:** `installer/setup.iss`
* Wrote the Inno Setup script. It automatically packages the `.NET publish` binaries along with the `layouts` folder.
* Adds support for creating Desktop Shortcuts and adding `Lekhon` to the Windows Startup folder so it auto-runs.
* **Testing:** The user can now publish the release build and compile the setup to distribute the `.exe`!

---
*End of Document. MVP is Fully Completed!*
