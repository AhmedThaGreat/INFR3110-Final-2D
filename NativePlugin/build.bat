@echo off
rem Builds InvadersPlugin.dll. Run from the "x64 Native Tools Command Prompt for VS 2022".
rem Close Unity first, because it locks the dll.
cd /d "%~dp0"
if not exist obj mkdir obj
cl /nologo /LD /O2 /MT InvadersPlugin.cpp /Foobj\ /Fe:obj\InvadersPlugin.dll
if errorlevel 1 exit /b 1
copy /y obj\InvadersPlugin.dll ..\Assets\Plugins\InvadersPlugin.dll
