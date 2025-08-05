@echo off
setlocal
set root=%CD%
REM Cleanup and create
rmdir /q logs
mkdir logs

for %%p in (%*) do (
    if "%%p"=="vs10" set vsx=vs10
    if "%%p"=="VS10" set vsx=vs10
    if "%%p"=="clean" set clean=clean
    if "%%p"=="CLEAN" set clean=clean
    if "%%p"=="quick" set clean=quick
    if "%%p"=="QUICK" set clean=quick
    if "%%p"=="test" set test=test
    if "%%p"=="TEST" set test=test
    if "%%p"=="notest" set test=notest
    if "%%p"=="NOTEST" set test=notest
    if "%%p"=="debug" set config=Debug
    if "%%p"=="DEBUG" set config=Debug
    if "%%p"=="Debug" set config=Debug
    if "%%p"=="benchdebug" set config=BenchDebug
    if "%%p"=="BENCHDEBUG" set config=BenchDebug
    if "%%p"=="BenchDebug" set config=BenchDebug
    if "%%p"=="cpd" set run_cpd=true
    if "%%p"=="cccc" set run_cccc=true
    if "%%p"=="ccm" set run_ccm=true
    if "%%p"=="cloc" set run_cloc=true
    if "%%p"=="coverage" set run_coverage=true
    if "%%p"=="coverage" set run_test=notest
) 

:qa_check
REM run quality tools before compile 
if "%run_cpd%"=="true" call thirdparty\tools\pmd-bin\cpd-all.cmd src
if "%run_ccm%"=="true" call %mittools%\ccm.cmd src
if "%run_cccc%"=="true" call %mittools%\cccc-all.cmd src
if "%run_cloc%"=="true" call %mittools%\cloc.cmd src
goto vs10

:vs10
REM
REM Visual Studio 10 build
REM 
call "%VS100COMNTOOLS%\vsvars32.bat"
msbuild  MitApp.proj /target:Clean;StyleCop;Rebuild /l:FileLogger,Microsoft.Build.Engine;logfile=msbuild.log || goto error
if "%run_test%"=="test" msbuild  MitApp.proj /target:RunTests || goto error
if "%run_coverage%"=="true" msbuild  MitApp.proj /target:RunCoverage;CoverageReport;Cover2Emma || goto error
REM Run FxCop separate from Compile or else the FxCop warning end up in the compile log
msbuild  MitApp.proj /target:FxCop || goto error
goto end

:error
Echo ERROR: Build failed.
exit /b 1
:end
exit /b 0

