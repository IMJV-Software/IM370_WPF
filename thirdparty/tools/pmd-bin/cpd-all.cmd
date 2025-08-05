@echo off
setlocal
set root=%cd%
set pmd-bin-dir=%~dp0
set logdir=%root%\logs
set pmd-tmp-dir=%logdir%\cpd-temp
set logfile=%logdir%\pmd-cpd.xml
if not exist %logdir% mkdir %logdir%
if exist %logfile% del %logfile%
if "%1"=="" (
  echo Please specify target. Usage: cpd-all mitcontrol
  exit/b 1
)
rmdir /s/q %pmd-tmp-dir%
mkdir %pmd-tmp-dir%
xcopy/s/v %1\*.cs %pmd-tmp-dir%
pushd %pmd-tmp-dir%
del/s *.Designer.cs
del/s *.i.cs
del/s *.g.cs
call %pmd-bin-dir%\bin\cpd.bat --minimum-tokens 100 --files %pmd-tmp-dir% --encoding "utf-8" --language cs --format xml>%logfile%
popd
for %%f in (%logfile%) do if "%%~zf"=="0" copy %pmd-bin-dir%\empty.xml %logfile%

exit/b 0
