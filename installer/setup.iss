[Setup]
AppName=Lekhon Bangla Typing
AppVersion=1.0.0
AppPublisher=Lekhon Team
DefaultDirName={autopf}\Lekhon
DefaultGroupName=Lekhon
OutputDir=..\build
OutputBaseFilename=LekhonSetup
Compression=lzma
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=lowest

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "startup"; Description: "Start Lekhon automatically when Windows starts"; GroupDescription: "Additional options:"

[Files]
; You must run "dotnet publish -c Release" in src\Lekhon.UI first before compiling this script
Source: "..\src\Lekhon.UI\bin\Release\net10.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\layouts\*"; DestDir: "{app}\layouts"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Lekhon"; Filename: "{app}\Lekhon.UI.exe"
Name: "{autodesktop}\Lekhon"; Filename: "{app}\Lekhon.UI.exe"; Tasks: desktopicon
Name: "{userstartup}\Lekhon"; Filename: "{app}\Lekhon.UI.exe"; Tasks: startup

[Run]
Filename: "{app}\Lekhon.UI.exe"; Description: "{cm:LaunchProgram,Lekhon}"; Flags: nowait postinstall skipifsilent
