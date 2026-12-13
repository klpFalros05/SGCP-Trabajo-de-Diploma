@echo off
set LOG=C:\SGCP\Backups\resguardos.log
sqlcmd -S .\SQLEXPRESS -E -b -i "C:\SGCP\Scripts\02_backup_log.sql" >> %LOG% 2>&1
if errorlevel 1 (echo %date% %time% - ERROR en el resguardo de log >> %LOG%) else (echo %date% %time% - Resguardo de log OK >> %LOG%)
