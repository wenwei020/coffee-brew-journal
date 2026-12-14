#pragma codepage 65001

#define ProductName "咖啡有记"
#define ProductVersion "1.2.0"

[Setup]
AppId={{5A49F6F4-6D91-4D17-A0C4-24B1DE7C8A31}
AppName={#ProductName}
AppVersion={#ProductVersion}
AppVerName={#ProductName} {#ProductVersion}
AppPublisher=V60&845
AppCopyright=Copyright 2026 V60&845
DefaultDirName={localappdata}\Programs\咖啡有记
DefaultGroupName=咖啡有记
DisableProgramGroupPage=yes
OutputDir=..\dist
OutputBaseFilename=咖啡有记安装程序-1.2.0
SetupIconFile=CoffeeBrewDesk.ico
UninstallDisplayIcon={app}\CoffeeBrewDesk.ico
UninstallDisplayName=咖啡有记
VersionInfoVersion=1.2.0.0
VersionInfoCompany=V60&845
VersionInfoDescription=咖啡有记安装程序
VersionInfoProductName=咖啡有记
PrivilegesRequired=lowest
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
MinVersion=10.0.17763
WizardStyle=modern
Compression=lzma2/fast
SolidCompression=yes
CloseApplications=yes
CloseApplicationsFilter=咖啡有记.exe,CoffeeBrewDesk.exe
RestartApplications=no
SetupLogging=yes
Uninstallable=yes

[Languages]
Name: "chinesesimp"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

[Messages]
WelcomeLabel1=欢迎安装 [name]
WelcomeLabel2=为每一杯咖啡留下可复现的记录。录入咖啡豆信息与冲煮参数，整理历史方案，比较每次尝试；再到咖啡学院搜索并阅读教程，逐步找到喜欢的风味。数据保存在本机，适合希望持续练习、复现好喝一杯的咖啡爱好者。

[Tasks]
Name: "desktopicon"; Description: "在桌面创建“咖啡有记”快捷方式"; GroupDescription: "快捷方式："; Flags: checkedonce

[Files]
Source: "payload\*"; DestDir: "{app}"; Excludes: "coffee-brew.db"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "payload\coffee-brew.db"; DestDir: "{app}"; Flags: onlyifdoesntexist
Source: "CoffeeBrewDesk.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "prerequisites\NDP48-x86-x64-AllOS-ENU.exe"; Flags: dontcopy
Source: "prerequisites\MicrosoftEdgeWebView2RuntimeInstallerX64.exe"; Flags: dontcopy

[Icons]
Name: "{autoprograms}\咖啡有记\咖啡有记"; Filename: "{app}\咖啡有记.exe"; WorkingDir: "{app}"; IconFilename: "{app}\CoffeeBrewDesk.ico"; Comment: "咖啡豆与冲煮记录，咖啡学院"
Name: "{autoprograms}\咖啡有记\卸载咖啡有记"; Filename: "{uninstallexe}"; IconFilename: "{app}\CoffeeBrewDesk.ico"
Name: "{autodesktop}\咖啡有记"; Filename: "{app}\咖啡有记.exe"; WorkingDir: "{app}"; IconFilename: "{app}\CoffeeBrewDesk.ico"; Tasks: desktopicon; Comment: "咖啡有记"

[Run]
Filename: "{app}\咖啡有记.exe"; Description: "启动咖啡有记"; WorkingDir: "{app}"; Flags: postinstall nowait skipifsilent

[Code]
const
  WebView2Key = 'SOFTWARE\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}';
  DotNetKey = 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full';
  DotNet48Release = 528040;

function IsDotNet48Installed: Boolean;
var
  ReleaseVersion: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM64, DotNetKey, 'Release', ReleaseVersion) and
    (ReleaseVersion >= DotNet48Release);
  if not Result then
    Result := RegQueryDWordValue(HKLM32, DotNetKey, 'Release', ReleaseVersion) and
      (ReleaseVersion >= DotNet48Release);
end;

function HasWebView2At(const RootKey: Integer): Boolean;
var
  Version: string;
begin
  Result := RegQueryStringValue(RootKey, WebView2Key, 'pv', Version) and
    (Version <> '') and (Version <> '0.0.0.0');
end;

function IsWebView2Installed: Boolean;
begin
  Result := HasWebView2At(HKLM64) or HasWebView2At(HKLM32) or HasWebView2At(HKCU);
end;

function RunPrerequisite(const FileName, Params: string; Elevate: Boolean;
  var ExitCode: Integer; var NeedsRestart: Boolean): Boolean;
var
  FullPath: string;
  Started: Boolean;
begin
  ExtractTemporaryFile(FileName);
  FullPath := ExpandConstant('{tmp}\') + FileName;
  ExitCode := -1;
  if Elevate then
    Started := ShellExec('runas', FullPath, Params, '', SW_HIDE, ewWaitUntilTerminated, ExitCode)
  else
    Started := Exec(FullPath, Params, '', SW_HIDE, ewWaitUntilTerminated, ExitCode);

  Result := Started and ((ExitCode = 0) or (ExitCode = 3010) or (ExitCode = 1641));
  if Started and ((ExitCode = 3010) or (ExitCode = 1641)) then
    NeedsRestart := True;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  ExitCode: Integer;
begin
  Result := '';
  if not IsDotNet48Installed then begin
    if not RunPrerequisite('NDP48-x86-x64-AllOS-ENU.exe', '/q /norestart', True,
      ExitCode, NeedsRestart) or not IsDotNet48Installed then begin
      Result := '.NET Framework 4.8 安装未完成。请重试安装；若系统要求重启，请先重启电脑。';
      Exit;
    end;
  end;

  if not IsWebView2Installed then begin
    if not RunPrerequisite('MicrosoftEdgeWebView2RuntimeInstallerX64.exe', '/silent /install', False,
      ExitCode, NeedsRestart) or not IsWebView2Installed then begin
      Result := 'Microsoft Edge WebView2 Runtime 安装未完成。请重试安装。';
      Exit;
    end;
  end;
end;
