@echo off
setlocal enabledelayedexpansion

set "CSC="
for /f "delims=" %%i in ('dir /s /b "%WINDIR%\Microsoft.NET\Framework64\csc.exe" 2^>nul') do set "CSC=%%i"
if "%CSC%"=="" for /f "delims=" %%i in ('dir /s /b "%WINDIR%\Microsoft.NET\Framework\csc.exe" 2^>nul') do set "CSC=%%i"

if "%CSC%"=="" (
  echo Impossibile trovare csc.exe. Verifica che .NET Framework sia installato ^(e' incluso in Windows dalla versione 7 in su^).
  pause
  exit /b 1
)

echo Uso compilatore: %CSC%
"%CSC%" /nologo /target:winexe /win32icon:app.ico /reference:System.Web.Extensions.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Management.dll /reference:System.ServiceProcess.dll /reference:System.IO.Compression.FileSystem.dll /reference:System.Net.dll /out:RcloneMountManager.exe Program.cs MainForm.cs MountEditForm.cs MountAdvancedParamsForm.cs TextPromptForm.cs PasswordPromptForm.cs MountStore.cs Settings.cs RcloneConfig.cs RcloneNameValidator.cs PresetStore.cs ProcessDetector.cs MountPointDetector.cs FullConfigExport.cs ZipCrypto.cs Lang.cs DefaultStrings.cs EnglishStrings.cs LanguageFiles.cs DependencyChecker.cs DependencyInstaller.cs DependencyInstallForm.cs InstallProgressForm.cs LinksConfig.cs AboutForm.cs LicenseViewerForm.cs CreateFolderPromptForm.cs MountPointKind.cs AppIcon.cs FrenchStrings.cs SpanishStrings.cs PortugueseStrings.cs RussianStrings.cs ArabicStrings.cs ChineseStrings.cs AutoStartManager.cs AssemblyInfo.cs

if errorlevel 1 (
  echo.
  echo Compilazione fallita.
  pause
  exit /b 1
)

echo.
echo Compilazione completata: RcloneMountManager.exe
pause
