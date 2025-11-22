@echo off
echo ==========================================
echo Assignment 2 - Dock Optimization Experiment
echo ==========================================

REM Projeyi Release modunda derle ve çalıştır
REM "src" kısmını proje klasörünüzün adıyla değiştirin veya 
REM script csproj ile aynı yerdeyse sadece "." kullanın.

echo Building and Running the project...
echo.

REM --configuration Release: Performans ölçümü için Release modu şarttır (daha hızlıdır).
REM "sample_data.csv": Kodunuza gönderilecek argümandır.

dotnet run --configuration Release --project "./src" --property:WarningLevel=0 

echo.
echo ==========================================
echo Experiment Finished.
echo ==========================================
pause