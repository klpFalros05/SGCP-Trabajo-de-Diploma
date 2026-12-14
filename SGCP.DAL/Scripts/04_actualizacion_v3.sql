-- Actualización de una base SGCP existente a la versión 3 (13/12/2026)
-- * Agrega columnas ROWVERSION para el control de concurrencia de stock, ventas y cuentas corrientes.
-- * Amplía la columna de operación de las auditorías de productos y pagos (MODIFICACION tiene 12 letras).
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

-- 4) Operación de auditoría: "MODIFICACION" tiene 12 letras y la columna admitía 10,
--    por lo que toda modificación de un producto (o de un pago) fallaba. Se amplía a 12.
IF COL_LENGTH('T_AUDITORIA_PRODUCTO', 'APR_OPERACION') < 12
BEGIN
    ALTER TABLE T_AUDITORIA_PRODUCTO DROP CONSTRAINT CK_APR_OPERACION;
    ALTER TABLE T_AUDITORIA_PRODUCTO ALTER COLUMN APR_OPERACION VARCHAR(12) NOT NULL;
    ALTER TABLE T_AUDITORIA_PRODUCTO ADD CONSTRAINT CK_APR_OPERACION CHECK (APR_OPERACION IN ('ALTA','MODIFICACION','BAJA'));
END
GO
IF COL_LENGTH('T_AUDITORIA_PAGO', 'APA_OPERACION') < 12
BEGIN
    ALTER TABLE T_AUDITORIA_PAGO DROP CONSTRAINT CK_APA_OPERACION;
    ALTER TABLE T_AUDITORIA_PAGO ALTER COLUMN APA_OPERACION VARCHAR(12) NOT NULL;
    ALTER TABLE T_AUDITORIA_PAGO ADD CONSTRAINT CK_APA_OPERACION CHECK (APA_OPERACION IN ('ALTA','MODIFICACION','BAJA'));
END
GO
-- El filtro "Operación" de los reportes de auditoría también recibía 10 letras
CREATE OR ALTER PROCEDURE SP_AUDITORIA_PRODUCTO_CONSULTAR
    @FechaDesde DATETIME2,
    @FechaHasta DATETIME2,
    @ProId INT = NULL,
    @NombreUsuario VARCHAR(100) = NULL,
    @Operacion VARCHAR(12) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.APR_ID, a.PRO_ID, ISNULL(a.APR_CODIGO_NUEVO, a.APR_CODIGO_ANTERIOR) AS CODIGO,
           a.APR_OPERACION, a.APR_FECHA_HORA, a.APR_NOMBRE_USUARIO, a.APR_EQUIPO,
           a.APR_NOMBRE_ANTERIOR, a.APR_NOMBRE_NUEVO, a.APR_DESCRIPCION_ANTERIOR, a.APR_DESCRIPCION_NUEVA,
           ca.CAT_NOMBRE AS CATEGORIA_ANTERIOR, cn.CAT_NOMBRE AS CATEGORIA_NUEVA,
           ea.EPR_NOMBRE AS ESTADO_ANTERIOR, en.EPR_NOMBRE AS ESTADO_NUEVO,
           a.APR_COSTO_ANTERIOR, a.APR_COSTO_NUEVO, a.APR_VENTA_ANTERIOR, a.APR_VENTA_NUEVO
    FROM T_AUDITORIA_PRODUCTO a
    LEFT JOIN T_CATEGORIA ca ON ca.CAT_ID = a.APR_CAT_ID_ANTERIOR
    LEFT JOIN T_CATEGORIA cn ON cn.CAT_ID = a.APR_CAT_ID_NUEVO
    LEFT JOIN T_ESTADO_PRODUCTO ea ON ea.EPR_ID = a.APR_EPR_ID_ANTERIOR
    LEFT JOIN T_ESTADO_PRODUCTO en ON en.EPR_ID = a.APR_EPR_ID_NUEVO
    WHERE a.APR_FECHA_HORA >= @FechaDesde
      AND a.APR_FECHA_HORA < DATEADD(DAY, 1, @FechaHasta)
      AND (@ProId IS NULL OR a.PRO_ID = @ProId)
      AND (@NombreUsuario IS NULL OR a.APR_NOMBRE_USUARIO = @NombreUsuario)
      AND (@Operacion IS NULL OR a.APR_OPERACION = @Operacion)
    ORDER BY a.PRO_ID, a.APR_FECHA_HORA;
END
GO
CREATE OR ALTER PROCEDURE SP_AUDITORIA_PAGO_CONSULTAR
    @FechaDesde DATETIME2,
    @FechaHasta DATETIME2,
    @NumeroVenta VARCHAR(30) = NULL,
    @NombreUsuario VARCHAR(100) = NULL,
    @Operacion VARCHAR(12) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.APA_ID, a.PAG_ID, v.VEN_NUMERO, a.APA_OPERACION, a.APA_FECHA_HORA,
           a.APA_NOMBRE_USUARIO, a.APA_EQUIPO,
           ma.MPA_NOMBRE AS MEDIO_ANTERIOR, mn.MPA_NOMBRE AS MEDIO_NUEVO,
           a.APA_FECHA_ANTERIOR, a.APA_FECHA_NUEVA,
           a.APA_IMPORTE_ANTERIOR, a.APA_IMPORTE_NUEVO
    FROM T_AUDITORIA_PAGO a
    LEFT JOIN T_VENTA v ON v.VEN_ID = ISNULL(a.APA_VEN_ID_NUEVO, a.APA_VEN_ID_ANTERIOR)
    LEFT JOIN T_MEDIO_PAGO ma ON ma.MPA_ID = a.APA_MPA_ID_ANTERIOR
    LEFT JOIN T_MEDIO_PAGO mn ON mn.MPA_ID = a.APA_MPA_ID_NUEVO
    WHERE a.APA_FECHA_HORA >= @FechaDesde
      AND a.APA_FECHA_HORA < DATEADD(DAY, 1, @FechaHasta)
      AND (@NumeroVenta IS NULL OR v.VEN_NUMERO = @NumeroVenta)
      AND (@NombreUsuario IS NULL OR a.APA_NOMBRE_USUARIO = @NombreUsuario)
      AND (@Operacion IS NULL OR a.APA_OPERACION = @Operacion)
    ORDER BY a.PAG_ID, a.APA_FECHA_HORA;
END
GO
