; Unreal Game Forge — Inno Setup kurulum betiği
; Derleme: iscc /DAppVersion=0.1.0 /DPublishDir=..\artifacts\publish packaging\UnrealGameForge.iss
#ifndef AppVersion
  #define AppVersion "0.1.0"
#endif
#ifndef PublishDir
  #define PublishDir "..\artifacts\publish"
#endif

[Setup]
AppId={{6B1E3D52-9C1A-4E7B-8F0D-5A2C7E4B9D13}
AppName=Unreal Game Forge
AppVersion={#AppVersion}
AppPublisher=Unreal Game Forge
AppPublisherURL=https://github.com/duygusalbilal-cyber/UNREAL-GAME-FORGE
DefaultDirName={autopf}\Unreal Game Forge
DefaultGroupName=Unreal Game Forge
; Yönetici yetkisi yalnızca kullanıcı "tüm kullanıcılar için" kurmayı seçerse istenir.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=commandline dialog
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
OutputDir=..\artifacts
OutputBaseFilename=UNREAL-GAME-FORGE-SETUP
SetupIconFile=..\src\Forge.Desktop\Assets\forge.ico
UninstallDisplayIcon={app}\UnrealGameForge.exe
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
SetupLogging=yes
DisableProgramGroupPage=yes

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\Unreal Game Forge"; Filename: "{app}\UnrealGameForge.exe"
Name: "{autodesktop}\Unreal Game Forge"; Filename: "{app}\UnrealGameForge.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\UnrealGameForge.exe"; Description: "{cm:LaunchProgram,Unreal Game Forge}"; Flags: nowait postinstall skipifsilent

; Kaldırma yalnızca {app} klasörünü siler. Oyun projeleri, yedekler ve %LOCALAPPDATA%\UnrealGameForge
; içindeki ayarlar/loglar KASITLI OLARAK silinmez.
