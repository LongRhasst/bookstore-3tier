@echo off
rem Bien dich bang trinh bien dich C# co san trong Windows, khong can cai Visual Studio
rem   build.bat        : bien dich vao thu muc bin
rem   build.bat test   : bien dich va chay kiem thu
rem   build.bat run    : bien dich va mo chuong trinh
setlocal
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set OPT=/nologo /codepage:65001 /warn:4

"%CSC%" %OPT% /target:library /out:bin\BookStore.DTO.dll src\BookStore.DTO\*.cs || exit /b 1
"%CSC%" %OPT% /target:library /out:bin\BookStore.DAL.dll /r:bin\BookStore.DTO.dll /r:System.Data.dll src\BookStore.DAL\*.cs || exit /b 1
"%CSC%" %OPT% /target:library /out:bin\BookStore.BLL.dll /r:bin\BookStore.DTO.dll /r:bin\BookStore.DAL.dll src\BookStore.BLL\*.cs || exit /b 1
rem GUI chi tham chieu BLL va DTO, khong goi thang DAL
"%CSC%" %OPT% /target:winexe /out:bin\BookStore.exe /r:bin\BookStore.DTO.dll /r:bin\BookStore.BLL.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Configuration.dll src\BookStore.GUI\*.cs || exit /b 1
copy /y src\BookStore.GUI\App.config bin\BookStore.exe.config >nul
echo Build OK: bin\BookStore.exe

if /i "%1"=="test" (
  if "%BOOKSTORE_TEST_CONNECTION_STRING%"=="" (
    echo Set BOOKSTORE_TEST_CONNECTION_STRING to a SQL Server master connection for isolated tests.
    exit /b 1
  )
  "%CSC%" %OPT% /target:exe /out:bin\Tests.exe /r:bin\BookStore.DTO.dll /r:bin\BookStore.BLL.dll /r:System.Data.dll tests\Tests.cs tests\SqlServerTestDatabase.cs || exit /b 1
  bin\Tests.exe database\BookStore_SQLServer.sql || exit /b 1
  "%CSC%" %OPT% /target:exe /out:bin\GuiTests.exe /r:bin\BookStore.exe /r:bin\BookStore.DTO.dll /r:bin\BookStore.BLL.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Data.dll /r:System.Design.dll tests\GuiTests.cs tests\SqlServerTestDatabase.cs || exit /b 1
  bin\GuiTests.exe database\BookStore_SQLServer.sql || exit /b 1
)
if /i "%1"=="run" start "" bin\BookStore.exe
exit /b 0
