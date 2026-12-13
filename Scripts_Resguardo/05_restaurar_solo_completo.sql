-- Restauración simple: vuelve la base al último resguardo completo
-- (se usa cuando no hay resguardos de log, por ejemplo en la PC de prueba)
-- Reemplazar el nombre del archivo por el que figura en la pantalla "Resguardo" del sistema
USE master;
ALTER DATABASE SGCP SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

RESTORE DATABASE SGCP
FROM DISK = N'C:\SGCP\Backups\Completo\SGCP_COMPLETO_20261204_2200.bak'
WITH REPLACE, RECOVERY, CHECKSUM;

ALTER DATABASE SGCP SET MULTI_USER;
GO
