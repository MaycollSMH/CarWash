-- ============================================================
--  CarWash Middleware Database
--  Plataforma: SQL Server
--  Generado: 2026-03-23
-- ============================================================

-- 1. Crear base de datos
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CW_DB')
BEGIN
    CREATE DATABASE CW_DB;
END
GO

USE CW_DB;
GO

-- ============================================================
--  2. EventosWebhook
--     Almacena cada evento recibido desde AWOARA
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'EventosWebhook')
BEGIN
    CREATE TABLE EventosWebhook (
        Id               INT            NOT NULL IDENTITY(1,1),
        CargaBruta       NVARCHAR(MAX)  NOT NULL DEFAULT '',
        TipoEvento       NVARCHAR(100)  NOT NULL DEFAULT '',
        IdTransaccion    NVARCHAR(100)  NOT NULL DEFAULT '',
        IdMaquina        NVARCHAR(100)  NOT NULL DEFAULT '',
        Firma            NVARCHAR(500)  NOT NULL DEFAULT '',
        FirmaValida      BIT            NOT NULL DEFAULT 0,
        -- Recibido | Procesado | Fallido | Descartado
        Estado           NVARCHAR(50)   NOT NULL DEFAULT 'Recibido',
        MensajeError     NVARCHAR(500)  NULL,
        RecibidoEn       DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        ProcesadoEn      DATETIME2      NULL,

        CONSTRAINT PK_EventosWebhook PRIMARY KEY (Id)
    );

    -- Índice para búsqueda rápida por IdTransaccion
    CREATE INDEX IX_EventosWebhook_IdTransaccion
        ON EventosWebhook (IdTransaccion);
END
GO

-- ============================================================
--  3. Facturas
--     Facturas generadas en Yalo Cobro
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Facturas')
BEGIN
    CREATE TABLE Facturas (
        Id                    INT             NOT NULL IDENTITY(1,1),
        IdFacturaYaloCobro    NVARCHAR(200)   NOT NULL DEFAULT '',
        NumeroOrden           NVARCHAR(100)   NOT NULL DEFAULT '',
        IdTransaccionAwoara   NVARCHAR(100)   NOT NULL DEFAULT '',
        NombreCliente         NVARCHAR(200)   NOT NULL DEFAULT 'Cliente General',
        CorreoCliente         NVARCHAR(200)   NULL,
        TelefonoCliente       NVARCHAR(50)    NULL,
        Subtotal              DECIMAL(18, 2)  NOT NULL DEFAULT 0,
        MontoImpuesto         DECIMAL(18, 2)  NOT NULL DEFAULT 0,
        Total                 DECIMAL(18, 2)  NOT NULL DEFAULT 0,
        Moneda                NVARCHAR(10)    NOT NULL DEFAULT 'HNL',
        -- Pendiente | Generada | Enviada | Fallida
        Estado                NVARCHAR(50)    NOT NULL DEFAULT 'Pendiente',
        -- Correo | WhatsApp | Impresion
        CanalEntrega          NVARCHAR(50)    NOT NULL DEFAULT 'Impresion',
        DireccionEntrega      NVARCHAR(200)   NULL,
        ContadorReintentos    INT             NOT NULL DEFAULT 0,
        MensajeError          NVARCHAR(1000)  NULL,
        CreadoEn              DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
        GeneradoEn            DATETIME2       NULL,
        EnviadoEn             DATETIME2       NULL,

        CONSTRAINT PK_Facturas PRIMARY KEY (Id)
    );

    -- NumeroOrden debe ser único
    CREATE UNIQUE INDEX UX_Facturas_NumeroOrden
        ON Facturas (NumeroOrden);
END
GO

-- ============================================================
--  4. ProgramasLavado
--     Catálogo de programas de lavado disponibles
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProgramasLavado')
BEGIN
    CREATE TABLE ProgramasLavado (
        Id           INT             NOT NULL IDENTITY(1,1),
        -- ID interno de AWOARA
        IdPrograma   NVARCHAR(100)   NOT NULL DEFAULT '',
        Nombre       NVARCHAR(200)   NOT NULL DEFAULT '',
        Descripcion  NVARCHAR(500)   NULL,
        Precio       DECIMAL(18, 2)  NOT NULL DEFAULT 0,
        Moneda       NVARCHAR(10)    NOT NULL DEFAULT 'HNL',
        Activo       BIT             NOT NULL DEFAULT 1,
        CreadoEn     DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
        ActualizadoEn DATETIME2      NULL,

        CONSTRAINT PK_ProgramasLavado PRIMARY KEY (Id)
    );

    CREATE UNIQUE INDEX UX_ProgramasLavado_IdPrograma
        ON ProgramasLavado (IdPrograma);
END
GO

-- ============================================================
--  5. Transacciones
--     Pagos procesados por la máquina AWOARA
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Transacciones')
BEGIN
    CREATE TABLE Transacciones (
        Id                    INT             NOT NULL IDENTITY(1,1),
        IdTransaccionAwoara   NVARCHAR(100)   NOT NULL DEFAULT '',
        IdMaquina             NVARCHAR(100)   NOT NULL DEFAULT '',
        IdProgramaLavado      NVARCHAR(100)   NOT NULL DEFAULT '',
        NombreProgramaLavado  NVARCHAR(200)   NOT NULL DEFAULT '',
        Monto                 DECIMAL(18, 2)  NOT NULL DEFAULT 0,
        MontoImpuesto         DECIMAL(18, 2)  NOT NULL DEFAULT 0,
        MontoTotal            DECIMAL(18, 2)  NOT NULL DEFAULT 0,
        Moneda                NVARCHAR(10)    NOT NULL DEFAULT 'HNL',
        MetodoPago            NVARCHAR(50)    NOT NULL DEFAULT 'NFC',
        -- Pendiente | Facturado | Fallido
        Estado                NVARCHAR(50)    NOT NULL DEFAULT 'Pendiente',
        CorreoCliente         NVARCHAR(200)   NULL,
        TelefonoCliente       NVARCHAR(50)    NULL,
        NombreCliente         NVARCHAR(200)   NULL,
        -- Correo | WhatsApp | Impresion
        CanalEntrega          NVARCHAR(50)    NOT NULL DEFAULT 'Impresion',
        FechaTransaccion      DATETIME2       NOT NULL,
        CreadoEn              DATETIME2       NOT NULL DEFAULT GETUTCDATE(),

        -- FK a Facturas (nullable: la factura se genera después)
        IdFactura             INT             NULL,
        -- FK a EventosWebhook
        IdEventoWebhook       INT             NOT NULL,

        CONSTRAINT PK_Transacciones PRIMARY KEY (Id),

        CONSTRAINT FK_Transacciones_Facturas
            FOREIGN KEY (IdFactura)
            REFERENCES Facturas (Id)
            ON DELETE SET NULL,

        CONSTRAINT FK_Transacciones_EventosWebhook
            FOREIGN KEY (IdEventoWebhook)
            REFERENCES EventosWebhook (Id)
            ON DELETE NO ACTION
    );

    -- IdTransaccionAwoara debe ser único (no duplicar pagos)
    CREATE UNIQUE INDEX UX_Transacciones_IdTransaccionAwoara
        ON Transacciones (IdTransaccionAwoara);

    CREATE INDEX IX_Transacciones_Estado
        ON Transacciones (Estado);

    CREATE INDEX IX_Transacciones_FechaTransaccion
        ON Transacciones (FechaTransaccion DESC);
END
GO

-- ============================================================
--  6. RegistrosReintentos
--     Historial de reintentos de generación de factura
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RegistrosReintentos')
BEGIN
    CREATE TABLE RegistrosReintentos (
        Id                INT             NOT NULL IDENTITY(1,1),
        IdFactura         INT             NOT NULL,
        NumeroIntento     INT             NOT NULL,
        CargaSolicitud    NVARCHAR(MAX)   NULL,
        CuerpoRespuesta   NVARCHAR(MAX)   NULL,
        CodigoEstadoHttp  INT             NULL,
        Exitoso           BIT             NOT NULL DEFAULT 0,
        MensajeError      NVARCHAR(1000)  NULL,
        IntentadoEn       DATETIME2       NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT PK_RegistrosReintentos PRIMARY KEY (Id),

        CONSTRAINT FK_RegistrosReintentos_Facturas
            FOREIGN KEY (IdFactura)
            REFERENCES Facturas (Id)
            ON DELETE CASCADE
    );

    CREATE INDEX IX_RegistrosReintentos_IdFactura
        ON RegistrosReintentos (IdFactura);
END
GO

-- ============================================================
--  7. RegistrosAuditoria
--     Trazabilidad completa de todos los eventos del sistema
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RegistrosAuditoria')
BEGIN
    CREATE TABLE RegistrosAuditoria (
        Id            INT             NOT NULL IDENTITY(1,1),
        -- WebhookRecibido | FacturaGenerada | FacturaFallida | PagoFallido | FirmaInvalida
        TipoEvento    NVARCHAR(100)   NOT NULL DEFAULT '',
        IdTransaccion NVARCHAR(100)   NULL,
        IdFactura     NVARCHAR(100)   NULL,
        Detalles      NVARCHAR(2000)  NULL,
        -- Informacion | Advertencia | Error
        Nivel         NVARCHAR(20)    NOT NULL DEFAULT 'Informacion',
        OcurridoEn    DATETIME2       NOT NULL DEFAULT GETUTCDATE(),

        CONSTRAINT PK_RegistrosAuditoria PRIMARY KEY (Id)
    );

    CREATE INDEX IX_RegistrosAuditoria_IdTransaccion
        ON RegistrosAuditoria (IdTransaccion);

    CREATE INDEX IX_RegistrosAuditoria_Nivel
        ON RegistrosAuditoria (Nivel);

    CREATE INDEX IX_RegistrosAuditoria_OcurridoEn
        ON RegistrosAuditoria (OcurridoEn DESC);
END
GO

-- ============================================================
--  8. Datos iniciales — Programas de lavado
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM ProgramasLavado)
BEGIN
    INSERT INTO ProgramasLavado (IdPrograma, Nombre, Descripcion, Precio, Moneda, Activo)
    VALUES
        ('PRG-01', 'Lavado Básico',    'Lavado exterior básico con agua y jabón',              150.00, 'HNL', 1),
        ('PRG-02', 'Lavado Completo',  'Lavado exterior completo con encerado',                250.00, 'HNL', 1),
        ('PRG-03', 'Lavado Premium',   'Lavado exterior + interior + aspirado',                350.00, 'HNL', 1),
        ('PRG-04', 'Lavado Express',   'Lavado rápido exterior',                               100.00, 'HNL', 1),
        ('PRG-05', 'Lavado VIP',       'Lavado completo + tratamiento de pintura + detailing', 500.00, 'HNL', 1);
END
GO

-- ============================================================
--  Verificación final
-- ============================================================
SELECT
    t.name          AS Tabla,
    p.rows          AS Registros
FROM sys.tables t
JOIN sys.partitions p
    ON t.object_id = p.object_id
    AND p.index_id IN (0, 1)
WHERE t.name IN ('EventosWebhook','Facturas','ProgramasLavado','Transacciones','RegistrosReintentos','RegistrosAuditoria')
ORDER BY t.name;
GO
