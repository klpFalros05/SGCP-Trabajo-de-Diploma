@echo off
rem Ejecuta el resguardo completo y deja un registro de la ejecución
set LOG=C:\SGCP\Backups\resguardos.log
echo %date% %time% - Inicio resguardo completo >> %LOG%
sqlcmd -S .\SQLEXPRESS -E -b -i "C:\SGCP\Scripts\01_backup_completo.sql" >> %LOG% 2>&1
if errorlevel 1 (echo %date% %time% - ERROR en el resguardo completo >> %LOG%) else (echo %date% %time% - Resguardo completo OK >> %LOG%)
rem Elimina resguardos completos de más de 30 días y logs de más de 7 días
forfiles /p "C:\SGCP\Backups\Completo" /m *.bak /d -30 /c "cmd /c del @path" 2>nul
forfiles /p "C:\SGCP\Backups\Log" /m *.trn /d -7 /c "cmd /c del @path" 2>nul
