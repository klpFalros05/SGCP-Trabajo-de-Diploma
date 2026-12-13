-- Resguardo del registro de transacciones (cada hora, de 9 a 21)
DECLARE @Archivo NVARCHAR(260) =
    N'C:\SGCP\Backups\Log\SGCP_LOG_' + FORMAT(SYSDATETIME(), 'yyyyMMdd_HHmm') + N'.trn';

BACKUP LOG SGCP
TO DISK = @Archivo
WITH INIT, CHECKSUM, NAME = N'SGCP - Registro de transacciones';

RESTORE VERIFYONLY FROM DISK = @Archivo WITH CHECKSUM;
GO
