@echo off
rem Ejecutar una vez como administrador: crea las carpetas de resguardo
rem y le da permiso de escritura al servicio de SQL Server Express
mkdir C:\SGCP\Backups\Completo 2>nul
mkdir C:\SGCP\Backups\Log 2>nul
mkdir C:\SGCP\Scripts 2>nul
mkdir C:\SGCP\Prueba 2>nul
icacls C:\SGCP /grant "NT Service\MSSQL$SQLEXPRESS":(OI)(CI)M
copy /Y "%~dp0*.sql" C:\SGCP\Scripts\
copy /Y "%~dp0resguardo_*.bat" C:\SGCP\Scripts\
echo Listo. Carpetas creadas en C:\SGCP
pause
