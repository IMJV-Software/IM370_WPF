@echo off
setlocal
if "%MITTOOLS%"=="" set mittools=c:\mittools
if exist %mittools% goto tools_found
REM No mittools, clone them now
git clone ssh://dev.mit.com.sg:29418/tools %mittools%
:tools_found
if not exist %mittools% (
  echo Mittools not found! %mittools%
  exit/b 1
)
:tools_found
set FAILED=0
copy %mittools%\update-tools.cmd %temp%\update-tools.cmd
call %temp%\update-tools.cmd

REM SET MitLibRoot=D:\mitlib
if "%MitLibRoot%"=="" (
  SET MitLibRoot=C:\mitlib.pub
)

REM Make sure that we can find Visual Studio 10
call "%VS100COMNTOOLS%\vsvars32.bat" || goto vs10_vars_failed 
REM Some project use ..\..\Machine\ to copy items. It's better to use an environment 
REM variable to point to the Machine folderset MitLibRoot=%cd%\mitlib\vs10
set MachineDir=%cd%\Machine
REM Update the MitLib to the correct version
devenv MitApp.Desktop.sln /useenv
goto end
:vs10_vars_failed
Echo Unable to find Visual Studio 10. Please set VS100COMNTOOLS
PAUSE
:end
