@echo off
setlocal
cd /d "%~dp0"
set "JAVA=java.exe"
if defined JAVA_HOME if exist "%JAVA_HOME%\bin\java.exe" set "JAVA=%JAVA_HOME%\bin\java.exe"
"%JAVA%" -Dfile.encoding=UTF-8 Build.java
set "RESULT=%ERRORLEVEL%"
if not "%RESULT%"=="0" echo Build failed. Install a 64-bit JDK 21, or check the error above.
if not defined CI pause
exit /b %RESULT%
