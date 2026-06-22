@echo off
chcp 65001 >nul
setlocal EnableDelayedExpansion
set "ROOT=%~dp0"
set "RUN_DIR=C:\dev\campus-trade-api"

echo ========================================
echo   校园二手交易 - 后端 API
echo   发布目录: %RUN_DIR%
echo   启动后访问: http://localhost:5000/health
echo   按 Ctrl+C 可停止服务
echo ========================================
echo.

if not exist "C:\dev" mkdir "C:\dev"

echo [1/4] 停止占用 5000 端口的旧进程...
for /f "tokens=5" %%a in ('netstat -ano ^| findstr ":5000" ^| findstr "LISTENING"') do (
  echo        结束 PID %%a
  taskkill /F /PID %%a >nul 2>&1
)
timeout /t 2 /nobreak >nul

echo [2/4] 正在编译并发布到 C:\dev...
cd /d "%ROOT%src\CampusTrade.Api"
dotnet publish -c Release -o "%RUN_DIR%"
if errorlevel 1 goto fail

echo [3/4] 同步配置文件...
copy /Y "%ROOT%src\CampusTrade.Api\appsettings.json" "%RUN_DIR%\" >nul
if exist "%ROOT%src\CampusTrade.Api\appsettings.Development.json" (
  copy /Y "%ROOT%src\CampusTrade.Api\appsettings.Development.json" "%RUN_DIR%\" >nul
)

if not exist "%RUN_DIR%\wwwroot\uploads" mkdir "%RUN_DIR%\wwwroot\uploads"

echo [4/4] 启动 API...
set ASPNETCORE_ENVIRONMENT=Development
cd /d "%RUN_DIR%"
dotnet CampusTrade.Api.dll --urls http://0.0.0.0:5000
goto end

:fail
echo.
echo [启动失败] 常见原因：
echo   1. 仍有旧后端窗口未关 - 关掉所有 dotnet 黑窗口后重试
echo   2. 未安装 .NET 10 SDK
echo   3. 或用 VS 打开 backend\CampusTrade.sln 按 F5 运行
echo.
pause
exit /b 1

:end
pause
