rem Ejecutar una vez como administrador para programar los resguardos
schtasks /create /tn "SGCP Resguardo completo" /tr "C:\SGCP\Scripts\resguardo_completo.bat" /sc daily /st 22:00 /ru "%COMPUTERNAME%\%USERNAME%" /rp *
schtasks /create /tn "SGCP Resguardo log" /tr "C:\SGCP\Scripts\resguardo_log.bat" /sc daily /st 09:00 /ri 60 /du 12:00 /ru "%COMPUTERNAME%\%USERNAME%" /rp *
