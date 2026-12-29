@echo off
setlocal EnableExtensions DisableDelayedExpansion
chcp 65001 >nul
set "CATCURSOR_DIR=%~dp0Midnight"
set "CAT_EXE=%~dp0App\Cat Cursor.exe"
if not exist "%CAT_EXE%" goto missing
if not exist "%CATCURSOR_DIR%\styles.json" goto profile
if not exist "%CATCURSOR_DIR%\settings.json" goto profile
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; try { $sum=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash([IO.File]::ReadAllBytes($env:CAT_EXE))).Replace('-',''); if ($sum -ne '7B870CEE26A433BF1E055633B6C237249A395502ABB71E8F673DDAA9DE70CD50') { exit 2 } } catch { exit 2 }; exit 0"
if errorlevel 1 goto invalid
if /I "%~1"=="--check" goto passed
start "" "%CAT_EXE%"
exit /b %errorlevel%
:passed
echo OK / Cat Cursor 1.4 / Midnight
exit /b 0
:missing
echo 请从作者发布页下载 Cat-Cursor-Windows.zip，解压后把 Cat Cursor.exe 放进 App 文件夹。
echo https://github.com/brocketdesign/cat-cursor/releases/tag/v1.4
goto stop
:profile
echo 未找到 Midnight 里的样式或设置。请检查文件是否齐全。
goto stop
:invalid
echo 无法确认程序与 Cat Cursor 1.4 发布版本一致。已停止启动，请核对下载来源和版本。
:stop
if /I "%~1"=="--check" exit /b 1
pause
exit /b 1
