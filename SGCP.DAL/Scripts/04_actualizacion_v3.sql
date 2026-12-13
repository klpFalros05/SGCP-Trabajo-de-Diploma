-- Actualización de una base SGCP existente a la versión 3 (13/12/2026)
-- * Agrega columnas ROWVERSION para el control de concurrencia de stock, ventas y cuentas corrientes.
-- * Reemplaza la clave de demostración "1234" de jperez y mlopez por "Compra2026" (hash BCrypt),
--   solo si todavía tienen la clave original sin cambiar.
-- El sistema lo ejecuta solo al iniciar. También se puede ejecutar a mano en SQL Server Management Studio
-- con la base SGCP seleccionada. Se puede ejecutar varias veces: no repite cambios ni borra datos.

-- 1) Resguardo previo (solo si la base todavía no está actualizada).
--    Se guarda en la carpeta de resguardos predeterminada de SQL Server.
IF COL_LENGTH('T_STOCK', 'STO_VERSION') IS NULL
   OR COL_LENGTH('T_VENTA', 'VEN_VERSION') IS NULL
   OR COL_LENGTH('T_CUENTA_CORRIENTE', 'CCO_VERSION') IS NULL
BEGIN
    DECLARE @archivo NVARCHAR(300) = DB_NAME() + N'_antes_v3_' + FORMAT(GETDATE(), 'yyyyMMdd_HHmmss') + N'.bak';
    DECLARE @sql NVARCHAR(600) = N'BACKUP DATABASE ' + QUOTENAME(DB_NAME()) + N' TO DISK = N''' + @archivo + N''' WITH COPY_ONLY, INIT, CHECKSUM';
    BEGIN TRY
        EXEC (@sql);
    END TRY
    BEGIN CATCH
        PRINT 'No se pudo hacer el resguardo previo: ' + ERROR_MESSAGE();
    END CATCH
END
GO

-- 2) Columnas de control de concurrencia optimista
IF COL_LENGTH('T_STOCK', 'STO_VERSION') IS NULL
    ALTER TABLE T_STOCK ADD STO_VERSION ROWVERSION;
GO
IF COL_LENGTH('T_VENTA', 'VEN_VERSION') IS NULL
    ALTER TABLE T_VENTA ADD VEN_VERSION ROWVERSION;
GO
IF COL_LENGTH('T_CUENTA_CORRIENTE', 'CCO_VERSION') IS NULL
    ALTER TABLE T_CUENTA_CORRIENTE ADD CCO_VERSION ROWVERSION;
GO

-- 3) Clave de demostración de los compradores (de "1234" a "Compra2026")
UPDATE T_USUARIO
SET USU_PASSWORD_HASH = N'$2a$12$eu0lwW7LG7AVtiPa4K/Mr.62Ujv8JrLn8AMianfva4Hf/p1xfvg0e'
WHERE USU_NOMBRE_USUARIO IN (N'jperez', N'mlopez')
  AND USU_PASSWORD_HASH = N'03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4';
GO
