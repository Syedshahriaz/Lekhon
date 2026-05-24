# Lekhon — Bangla Unicode Typing Software

## Project Overview

Lekhon is a Windows desktop Bangla typing software similar to Bijoy/Avro but fully Unicode-based, configurable, and extensible.

Primary goals:

* System-wide Bangla typing support
* Unicode-based output
* Multiple keyboard layouts
* Configurable key mappings
* Custom Bangla font support
* Lightweight and fast desktop application
* Installable Windows EXE package
* Future macOS support

---

# Core Product Vision

Lekhon should behave like a native input method/editor:

* User installs software
* User activates Bangla typing using hotkey
* User types Bangla anywhere in Windows
* User can switch layouts
* User can select fonts
* User can update/add mapping files later

The software must work globally across:

* Browser
* Microsoft Word
* VS Code
* Notepad
* Chat applications
* Email clients
* Design tools

---

# Acceptance Criteria

## Functional Requirements

### 1. Windows Desktop Application

* Final output must be installable EXE software
* Runs on Windows 10 and Windows 11
* System tray support required

### 2. System-Wide Bangla Typing

* Bangla typing works globally after activation
* Typing should work outside the application window
* Toggle Bangla mode ON/OFF using hotkey
* Visual toggle for Bangla/English mode in the System Tray menu

### 3. Unicode-Based Output

* All Bangla output must use Unicode
* No ANSI/Bijoy glyph output internally
* Unicode rendering must work everywhere

Example:

* ক = U+0995
* া = U+09BE

### 4. Keyboard Mapping File Support

* Key mappings stored in external JSON files
* English keys map to Bangla Unicode characters
* Layouts must be dynamically loaded

Example:

```json
{
  "k": "ক",
  "kh": "খ",
  "g": "গ"
}
```

### 5. Multiple Layout Support

* Multiple layouts supported
* User can switch layouts from settings/configuration
* Layout switching should work without restart

Examples:

* bijoy.json
* phonetic.json
* custom.json

### 6. Updatable Mapping Files

* Layout files editable without recompiling software
* New layouts can be added later
* User-defined layouts supported in future

### 7. Custom Font Support

* Support Bangla Unicode fonts
* Detect installed Bangla fonts
* User-selectable font dropdown

Supported examples:

* SolaimanLipi
* Nikosh
* Kalpurush
* Noto Sans Bengali

### 8. Settings System

* Persistent settings required
* Save selected:

  * Layout
  * Font
  * Hotkey
  * Startup preference

### 9. Global Hotkey Support

* User can enable/disable Bangla typing using hotkey

Default example:

```text
Ctrl + Alt + B
```

### 10. Installer Support

* Installer EXE required
* Optional desktop shortcut
* Optional startup registration

---

# Non-Functional Requirements

## Performance

* Low CPU usage
* Lightweight memory footprint
* Fast typing response
* Minimal latency

## Stability

* Must not crash during typing
* Must work with multiple applications
* Keyboard hook must recover gracefully

## Scalability

* Easy addition of new layouts
* Easy future macOS support
* Extensible typing engine

## Maintainability

* Modular architecture
* Clear separation of concerns
* Config-driven behavior

---

# Recommended Technology Stack

## Primary Stack

| Area         | Technology    |
| ------------ | ------------- |
| Language     | C#            |
| Framework    | .NET 8        |
| Desktop UI   | WPF           |
| Config       | JSON          |
| Installer    | Inno Setup    |
| Data Storage | JSON / SQLite |

---

# Recommended Solution Structure

```text
Lekhon.sln
│
├── Lekhon.UI
├── Lekhon.Core
├── Lekhon.KeyboardHook
├── Lekhon.Layouts
├── Lekhon.Config
├── Lekhon.Fonts
├── Lekhon.Installer
└── Docs
```

---

# Module Responsibilities

## Lekhon.UI

Purpose:

* WPF desktop UI
* Settings window
* Tray menu
* Font/layout selection

Responsibilities:

* Settings screen
* System tray
* User interactions
* Status display

---

## Lekhon.Core

Purpose:

* Main typing engine
* Unicode composition
* Input processing

Responsibilities:

* Buffer management
* Mapping resolution
* Kar handling
* Jukto letter generation
* Unicode output generation

---

## Lekhon.KeyboardHook

Purpose:

* Global keyboard capture

Responsibilities:

* Install keyboard hooks
* Listen for key press events
* Forward key events to typing engine
* Toggle typing mode

---

## Lekhon.Layouts

Purpose:

* Store keyboard mapping files

Responsibilities:

* Load JSON layouts
* Parse mapping files
* Runtime layout switching

---

## Lekhon.Config

Purpose:

* Persistent user settings

Responsibilities:

* Read/write settings
* Store selected layout
* Store selected font
* Store hotkeys

---

## Lekhon.Fonts

Purpose:

* Font management

Responsibilities:

* Detect installed Bangla fonts
* Provide font list
* Apply selected fonts

---

## Lekhon.Installer

Purpose:

* Installer creation

Responsibilities:

* EXE setup generation
* Shortcut creation
* Startup registration

---

# Architecture Overview

```text
Keyboard Input
    ↓
Global Keyboard Hook
    ↓
Typing Engine
    ↓
Input Buffer
    ↓
Layout Mapping Resolver
    ↓
Unicode Composer
    ↓
Unicode Text Injection
    ↓
Target Application
```

---

# Typing Engine Design

## Input Buffer System

Purpose:

* Temporarily store typed keys
* Match multi-character patterns

Example:

```text
k + h → খ
```

The engine must support:

* Single key mapping
* Multi-key mapping
* Longest match detection

---

# Unicode Composer

Purpose:

* Compose valid Bangla Unicode sequences

Responsibilities:

* Kar positioning
* Jukto letter handling
* Character ordering

Example:

```text
k + i → কি
```

Internally:

```text
ক + ি
```

---

# Jukto Letter Support

Examples:

```text
ক + ্ + ষ = ক্ষ
ন + ্ + দ = ন্দ
```

Requirements:

* Unicode sequence generation
* Conjunct rule engine
* Complex composition support

---

# Layout File Specification

## Format

JSON

## Example

```json
{
  "k": "ক",
  "kh": "খ",
  "g": "গ",
  "i": "ি",
  "a": "া"
}
```

## Future Extension Possibilities

```json
{
  "name": "Phonetic",
  "version": "1.0",
  "mappings": {
    "k": "ক",
    "kh": "খ"
  }
}
```

---

# Settings File Structure

Recommended:

```json
{
  "activeLayout": "phonetic.json",
  "selectedFont": "SolaimanLipi",
  "hotkey": "Ctrl+Alt+B",
  "startWithWindows": true,
  "typingEnabled": true
}
```

---

# APIs and Windows Features Required

## 1. Global Keyboard Hook API

### API

```text
SetWindowsHookEx
```

Purpose:

* Capture global keyboard events

Related APIs:

* CallNextHookEx
* UnhookWindowsHookEx

Namespace:

```csharp
user32.dll
```

---

## 2. Text Injection API

### API

```text
SendInput
```

Purpose:

* Inject Unicode text into target application

Alternative APIs:

* keybd_event
* SendKeys

Recommended:

* SendInput

---

## 3. Hotkey Registration API

### API

```text
RegisterHotKey
```

Purpose:

* Global activation shortcut

---

## 4. System Tray API

### WPF/Windows Feature

```text
NotifyIcon
```

Purpose:

* Tray icon support
* Right-click menu

---

## 5. Font Detection

Namespace:

```csharp
System.Drawing.Text
```

Purpose:

* Read installed system fonts

---

## 6. Startup Registration

Windows Registry:

```text
HKCU\Software\Microsoft\Windows\CurrentVersion\Run
```

Purpose:

* Auto-start with Windows

---

# Recommended NuGet Packages

| Package                  | Purpose             |
| ------------------------ | ------------------- |
| CommunityToolkit.Mvvm    | MVVM support        |
| Newtonsoft.Json          | JSON handling       |
| Hardcodet.NotifyIcon.Wpf | System tray support |
| Serilog                  | Logging             |

---

# Development Phases

# Phase 1 — Foundation

## Step 1

Install:

* Visual Studio
* .NET 8 SDK
* Git

## Step 2

Create solution structure

## Step 3

Create basic WPF application

## Step 4

Add system tray support

---

# Phase 2 — Keyboard Engine

## Step 5

Implement global keyboard hook

## Step 6

Capture keystrokes globally

## Step 7

Implement basic Unicode injection

---

# Phase 3 — Layout Engine

## Step 8

Create JSON layout parser

## Step 9

Implement single key mappings

## Step 10

Implement multi-key matching

---

# Phase 4 — Unicode Composition

## Step 11

Build input buffer manager

## Step 12

Add kar handling

## Step 13

Add jukto letter support

---

# Phase 5 — Configuration System

## Step 14

Build settings manager

## Step 15

Implement layout switching

## Step 16

Implement font selection

---

# Phase 6 — Activation System

## Step 17

Add global hotkey support

## Step 18

Add typing mode toggle

---

# Phase 7 — Installer

## Step 19

Create installer using Inno Setup

## Step 20

Generate final setup EXE

---

# Phase 8 — Testing

## Step 21

Test in:

* Browser
* Word
* VS Code
* Notepad
* Chat applications

## Step 22

Fix edge cases

---

# Future Features

## Transliteration Mode

Example:

```text
ami banglay likhi
```

→

```text
আমি বাংলায় লিখি
```

---

## Layout Editor

Allow users to:

* Create layouts
* Edit mappings
* Export JSON

---

## Dictionary Support

Features:

* Suggestions
* Prediction
* Autocomplete

---

## Cloud Sync

Future possibility:

* Sync layouts
* Sync preferences

---

# Recommended Coding Standards

## Architecture

* MVVM pattern for WPF
* Dependency Injection
* Service-based architecture

## Naming

* PascalCase for classes
* camelCase for variables
* Clear module naming

## Error Handling

* Global exception handling
* Logging support
* Graceful recovery

## Logging

Recommended:

* Serilog
* File logging

---

# Security Considerations

Because the software uses keyboard hooks:

* Keep code transparent
* Avoid unnecessary permissions
* Sign installer if possible
* Prevent false antivirus detection

---

# Recommended MVP Scope

Version 1 MVP should include:

* Global keyboard hook
* Single layout
* Unicode output
* ON/OFF hotkey
* Basic settings window
* System tray
* Installer

Avoid initially:

* Prediction engine
* AI suggestions
* Cloud sync
* Advanced transliteration

---

# Recommended Development Order

1. Keyboard Hook
2. Unicode Injection
3. Mapping Engine
4. Buffer System
5. Kar Handling
6. Layout Switching
7. Settings UI
8. Font Support
9. Installer
10. Optimization

---

# Definition of Success

The project is considered successful when:

* User can install EXE
* User can type Bangla anywhere in Windows
* Unicode output works correctly
* Layouts can be switched dynamically
* Fonts can be configured
* Typing latency is minimal
* Software is stable and lightweight

---

# Future macOS Plan

Future macOS version should:

* Reuse typing engine
* Replace keyboard hook implementation
* Replace OS integration layer

Keep platform-specific code isolated.

Recommended abstraction:

```text
IKeyboardHookService
ITextInjectionService
IHotkeyService
```

---

# Suggested Initial Repository Structure

```text
/Docs
/src
/tests
/layouts
/fonts
/build
/installer
```

---

# Suggested Initial Layout Files

```text
layouts/
├── phonetic.json
├── bijoy.json
└── custom.json
```

---

# Suggested Initial Fonts

```text
fonts/
├── SolaimanLipi.ttf
├── Nikosh.ttf
└── Kalpurush.ttf
```

---

# End of Master Documentation
