-- Restauración: último completo + logs posteriores en orden
USE master;
ALTER DATABASE SGCP SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

-- 1) Resguardo de la cola del log (si la base todavía está accesible)
BACKUP LOG SGCP TO DISK = N'C:\SGCP\Backups\Log\SGCP_COLA.trn' WITH NORECOVERY, NO_TRUNCATE;

-- 2) Último resguardo completo
RESTORE DATABASE SGCP
FROM DISK = N'C:\SGCP\Backups\Completo\SGCP_COMPLETO_20261203_2200.bak'
WITH NORECOVERY, REPLACE, CHECKSUM;

-- 3) Logs posteriores, del más antiguo al más nuevo
RESTORE LOG SGCP FROM DISK = N'C:\SGCP\Backups\Log\SGCP_LOG_20261204_0900.trn' WITH NORECOVERY;
RESTORE LOG SGCP FROM DISK = N'C:\SGCP\Backups\Log\SGCP_LOG_20261204_1000.trn' WITH NORECOVERY;
-- ... resto de los logs del día
RESTORE LOG SGCP FROM DISK = N'C:\SGCP\Backups\Log\SGCP_COLA.trn' WITH NORECOVERY;

-- 4) Dejar la base operativa
RESTORE DATABASE SGCP WITH RECOVERY;
ALTER DATABASE SGCP SET MULTI_USER;
GO
