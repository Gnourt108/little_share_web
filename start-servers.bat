@echo off
echo ========================================
echo    LITTLE SHARE - KHOI DONG SERVER
echo ========================================

REM Lấy IP address của máy tính
for /f "tokens=2 delims=:" %%a in ('ipconfig ^| findstr /c:"IPv4 Address"') do (
    for /f "tokens=1" %%b in ("%%a") do (
        set LOCAL_IP=%%b
        goto :found
    )
)
:found

echo.
echo IP Address của máy tính: %LOCAL_IP%
echo.
echo QR Code sẽ hoạt động với URL:
echo   - Frontend: http://%LOCAL_IP%:7069
echo   - API: http://%LOCAL_IP%:7125
echo.
echo ========================================

REM Khởi động API server
echo Đang khởi động API Server...
start "API Server" cmd /k "cd /d \"little_share_api 3\little_share_api\little_share_api\" && dotnet run --urls=\"http://localhost:7125;http://0.0.0.0:7125\""

REM Đợi 3 giây
timeout /t 3 /nobreak > nul

REM Khởi động Frontend server  
echo Đang khởi động Frontend Server...
start "Frontend Server" cmd /k "cd /d \"little_share_fe 2\little_share_fe\little_share_fe\" && dotnet run --urls=\"http://localhost:7069;http://0.0.0.0:7069\""

echo.
echo ========================================
echo  CẢ HAI SERVER ĐANG KHỞI ĐỘNG...
echo ========================================
echo.
echo Truy cập ứng dụng tại:
echo   - Localhost: http://localhost:7069
echo   - Network: http://%LOCAL_IP%:7069
echo.
echo QR Code từ điện thoại sẽ hoạt động!
echo.
pause