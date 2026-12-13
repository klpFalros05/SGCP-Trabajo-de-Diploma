-- Resguardo completo diario (22:00)
DECLARE @Archivo NVARCHAR(260) =
    N'C:\SGCP\Backups\Completo\SGCP_COMPLETO_' + FORMAT(SYSDATETIME(), 'yyyyMMdd_HHmm') + N'.bak';

BACKUP DATABASE SGCP
TO DISK = @Archivo
WITH INIT, CHECKSUM, NAME = N'SGCP - Resguardo completo';

RESTORE VERIFYONLY FROM DISK = @Archivo WITH CHECKSUM;
GO
