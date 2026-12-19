[Setup]
AppId={{A2F76126-939A-469D-B42B-EE817F8B4210}
AppName=Asterion Edge Companion
AppVersion=0.4.3
AppPublisher=Asterion Project
DefaultDirName={localappdata}\Programs\AsterionEdge
DefaultGroupName=Asterion Edge
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\release
OutputBaseFilename=AsterionEdge-Setup-v0.4.3
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\SC-Xeneon-Companion.exe
CloseApplications=yes

[Tasks]
Name: "xeneon"; Description: "J’ai un Corsair XENEON EDGE (importe le widget dans iCUE)"; GroupDescription: "Où veux-tu afficher le cockpit ?"
Name: "tablette"; Description: "J’ai une tablette Android ou un iPad (affiche le QR code)"; GroupDescription: "Où veux-tu afficher le cockpit ?"; Flags: unchecked

[InstallDelete]
Type: files; Name: "{app}\asterion-star-citizen-cockpit-v*.icuewidget"

[Files]
Source: "..\release\Companion\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\asterion-star-citizen-cockpit-v0.4.3.icuewidget"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\docs\setup.md"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\Asterion Edge Companion"; Filename: "{app}\SC-Xeneon-Companion.exe"
Name: "{group}\Asterion Edge — Simulation"; Filename: "{app}\SC-Xeneon-Companion.exe"; Parameters: "--simulate"
Name: "{group}\Connecter une tablette"; Filename: "http://127.0.0.1:32147/tablet"
Name: "{group}\Importer le widget iCUE"; Filename: "{app}\asterion-star-citizen-cockpit-v0.4.3.icuewidget"
Name: "{group}\Désinstaller Asterion Edge"; Filename: "{uninstallexe}"

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "AsterionEdge"; ValueData: """{app}\SC-Xeneon-Companion.exe"" --background"; Flags: uninsdeletevalue; Check: not IsUpdate

[Run]
Filename: "{app}\SC-Xeneon-Companion.exe"; Parameters: "--background"; Description: "Démarrer Asterion en arrière-plan"; Flags: nowait postinstall skipifsilent; Tasks: not tablette
Filename: "{app}\SC-Xeneon-Companion.exe"; Parameters: "--background --tablet"; Description: "Démarrer Asterion et connecter la tablette"; Flags: nowait postinstall skipifsilent; Tasks: tablette
Filename: "{app}\asterion-star-citizen-cockpit-v0.4.3.icuewidget"; Description: "Importer le widget Asterion dans iCUE"; Flags: shellexec postinstall skipifsilent; Tasks: xeneon

[Code]
{ /UPDATE=1 is given by the Companion when the player presses "Mettre à jour": it closes, this installer waits for it, then starts it again. }
function IsUpdate: Boolean;
begin
  Result := ExpandConstant('{param:UPDATE|0}') = '1';
end;

function AppExe: String;
begin
  { Given by the Companion: the installation folder is not known yet when the setup stops early. }
  Result := ExpandConstant('{param:APPEXE|}');
end;

function InitializeSetup: Boolean;
var
  I: Integer;
begin
  if IsUpdate then
    for I := 1 to 100 do
      if CheckForMutexes('Local\AsterionEdgeCompanion') then
        Sleep(200)
      else
        Break;
  Result := True;
end;

{ Also after a failure: the previous version must come back rather than leave a black screen. }
procedure DeinitializeSetup;
var
  Code: Integer;
begin
  if IsUpdate then
    try
      Exec(AppExe, '--background', '', SW_SHOWNORMAL, ewNoWait, Code);
    except
    end;
end;
