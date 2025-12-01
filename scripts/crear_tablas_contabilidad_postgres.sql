-- =====================================================
-- SCRIPT DE CREACION DE TABLAS DE CONTABILIDAD
-- Base de datos: PostgreSQL
-- Sistema: UMFIR - Sistema de Gestión Clínica
-- Fecha: 2025-12-01
-- =====================================================

-- =====================================================
-- PASO 1: CREAR TIPOS ENUMERADOS
-- =====================================================

-- Tipo de cuenta según clasificación contable NIIF
DO $$ BEGIN
    CREATE TYPE tipo_cuenta AS ENUM (
        'Activo',           -- 1
        'Pasivo',           -- 2
        'Patrimonio',       -- 3
        'Ingreso',          -- 4
        'Gasto',            -- 5
        'CostosVentas',     -- 6
        'Orden'             -- 7
    );
EXCEPTION
    WHEN duplicate_object THEN null;
END $$;

-- Naturaleza de la cuenta contable
DO $$ BEGIN
    CREATE TYPE naturaleza_cuenta AS ENUM (
        'Deudora',          -- 1: Aumenta por débito (Activos, Gastos, Costos)
        'Acreedora'         -- 2: Aumenta por crédito (Pasivos, Patrimonio, Ingresos)
    );
EXCEPTION
    WHEN duplicate_object THEN null;
END $$;

-- Estado del asiento contable
DO $$ BEGIN
    CREATE TYPE estado_asiento AS ENUM (
        'Borrador',         -- 1: En edición, no afecta saldos
        'Contabilizado',    -- 2: Registrado, afecta saldos
        'Aprobado',         -- 3: Aprobado por supervisor
        'Anulado'           -- 4: Anulado, requiere reversión
    );
EXCEPTION
    WHEN duplicate_object THEN null;
END $$;

-- Estado del período contable
DO $$ BEGIN
    CREATE TYPE estado_periodo AS ENUM (
        'Abierto',          -- 1: Acepta movimientos
        'EnCierre',         -- 2: En proceso de cierre
        'Cerrado',          -- 3: No permite movimientos
        'Reabierto'         -- 4: Reabierto temporalmente
    );
EXCEPTION
    WHEN duplicate_object THEN null;
END $$;

-- Tipo de cierre contable
DO $$ BEGIN
    CREATE TYPE tipo_cierre AS ENUM (
        'Mensual',          -- 1: Cierre mensual
        'Anual',            -- 2: Cierre anual
        'Especial'          -- 3: Cierre especial
    );
EXCEPTION
    WHEN duplicate_object THEN null;
END $$;

-- Estado del cierre contable
DO $$ BEGIN
    CREATE TYPE estado_cierre AS ENUM (
        'Pendiente',        -- 1: Pendiente de ejecutar
        'EnProceso',        -- 2: En proceso
        'Completado',       -- 3: Completado exitosamente
        'Error',            -- 4: Con errores
        'Revertido'         -- 5: Revertido
    );
EXCEPTION
    WHEN duplicate_object THEN null;
END $$;

-- Tipo de centro de costo
DO $$ BEGIN
    CREATE TYPE tipo_centro_costo AS ENUM (
        'Administrativo',   -- 1
        'Operativo',        -- 2
        'Ventas',           -- 3
        'Departamento',     -- 4
        'Proyecto'          -- 5
    );
EXCEPTION
    WHEN duplicate_object THEN null;
END $$;

-- =====================================================
-- PASO 2: CREAR TABLAS
-- =====================================================

-- -----------------------------------------------------
-- Tabla: CentrosCosto
-- Centros de costo para control de gastos
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS "CentrosCosto" (
    "Id" SERIAL PRIMARY KEY,
    "TenantId" INTEGER NULL,

    -- Datos del centro de costo
    "Codigo" VARCHAR(20) NOT NULL,
    "Nombre" VARCHAR(100) NOT NULL,
    "Descripcion" VARCHAR(300) NULL,
    "CentroCostoPadreId" INTEGER NULL,
    "Tipo" tipo_centro_costo NOT NULL DEFAULT 'Administrativo',
    "Responsable" VARCHAR(100) NULL,
    "PresupuestoAsignado" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,

    -- Campos de auditoría (ABP FullAuditedEntity)
    "CreationTime" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatorUserId" BIGINT NULL,
    "LastModificationTime" TIMESTAMP NULL,
    "LastModifierUserId" BIGINT NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeleterUserId" BIGINT NULL,
    "DeletionTime" TIMESTAMP NULL,

    -- Restricciones
    CONSTRAINT "FK_CentrosCosto_CentroPadre" FOREIGN KEY ("CentroCostoPadreId")
        REFERENCES "CentrosCosto" ("Id") ON DELETE SET NULL
);

-- Índices para CentrosCosto
CREATE INDEX IF NOT EXISTS "IX_CentrosCosto_TenantId" ON "CentrosCosto" ("TenantId");
CREATE INDEX IF NOT EXISTS "IX_CentrosCosto_Codigo" ON "CentrosCosto" ("Codigo");
CREATE UNIQUE INDEX IF NOT EXISTS "UX_CentrosCosto_Tenant_Codigo" ON "CentrosCosto" ("TenantId", "Codigo") WHERE "IsDeleted" = FALSE;

-- -----------------------------------------------------
-- Tabla: CuentasContables
-- Catálogo de cuentas contables con estructura jerárquica
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS "CuentasContables" (
    "Id" SERIAL PRIMARY KEY,
    "TenantId" INTEGER NULL,

    -- Datos de la cuenta
    "Codigo" VARCHAR(20) NOT NULL,
    "Nombre" VARCHAR(200) NOT NULL,
    "Descripcion" VARCHAR(500) NULL,
    "CuentaPadreId" INTEGER NULL,
    "TipoCuenta" tipo_cuenta NOT NULL,
    "Naturaleza" naturaleza_cuenta NOT NULL,
    "Nivel" INTEGER NOT NULL DEFAULT 1,
    "PermiteMovimiento" BOOLEAN NOT NULL DEFAULT FALSE,
    "EsIntegracionAutomatica" BOOLEAN NOT NULL DEFAULT FALSE,
    "ModuloOrigen" VARCHAR(30) NULL,
    "SaldoInicial" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "RequiereCentroCosto" BOOLEAN NOT NULL DEFAULT FALSE,
    "EsCuentaCierre" BOOLEAN NOT NULL DEFAULT FALSE,
    "CuentaCierreDestino" VARCHAR(20) NULL,
    "Orden" INTEGER NOT NULL DEFAULT 0,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,

    -- Campos de auditoría (ABP FullAuditedEntity)
    "CreationTime" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatorUserId" BIGINT NULL,
    "LastModificationTime" TIMESTAMP NULL,
    "LastModifierUserId" BIGINT NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeleterUserId" BIGINT NULL,
    "DeletionTime" TIMESTAMP NULL,

    -- Restricciones
    CONSTRAINT "FK_CuentasContables_CuentaPadre" FOREIGN KEY ("CuentaPadreId")
        REFERENCES "CuentasContables" ("Id") ON DELETE SET NULL
);

-- Índices para CuentasContables
CREATE INDEX IF NOT EXISTS "IX_CuentasContables_TenantId" ON "CuentasContables" ("TenantId");
CREATE INDEX IF NOT EXISTS "IX_CuentasContables_Codigo" ON "CuentasContables" ("Codigo");
CREATE INDEX IF NOT EXISTS "IX_CuentasContables_CuentaPadreId" ON "CuentasContables" ("CuentaPadreId");
CREATE INDEX IF NOT EXISTS "IX_CuentasContables_TipoCuenta" ON "CuentasContables" ("TipoCuenta");
CREATE INDEX IF NOT EXISTS "IX_CuentasContables_Nivel" ON "CuentasContables" ("Nivel");
CREATE UNIQUE INDEX IF NOT EXISTS "UX_CuentasContables_Tenant_Codigo" ON "CuentasContables" ("TenantId", "Codigo") WHERE "IsDeleted" = FALSE;

-- -----------------------------------------------------
-- Tabla: PeriodosContables
-- Períodos contables (meses) para control de operaciones
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS "PeriodosContables" (
    "Id" SERIAL PRIMARY KEY,
    "TenantId" INTEGER NULL,

    -- Datos del período
    "Anio" INTEGER NOT NULL,
    "Mes" INTEGER NOT NULL CHECK ("Mes" >= 1 AND "Mes" <= 12),
    "Nombre" VARCHAR(50) NOT NULL,
    "FechaInicio" DATE NOT NULL,
    "FechaFin" DATE NOT NULL,
    "Estado" estado_periodo NOT NULL DEFAULT 'Abierto',
    "FechaCierre" TIMESTAMP NULL,
    "UsuarioCierre" VARCHAR(100) NULL,
    "FechaReapertura" TIMESTAMP NULL,
    "UsuarioReapertura" VARCHAR(100) NULL,
    "MotivoReapertura" VARCHAR(500) NULL,
    "EsPeriodoActual" BOOLEAN NOT NULL DEFAULT FALSE,
    "Observaciones" VARCHAR(1000) NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,

    -- Campos de auditoría (ABP FullAuditedEntity)
    "CreationTime" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatorUserId" BIGINT NULL,
    "LastModificationTime" TIMESTAMP NULL,
    "LastModifierUserId" BIGINT NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeleterUserId" BIGINT NULL,
    "DeletionTime" TIMESTAMP NULL
);

-- Índices para PeriodosContables
CREATE INDEX IF NOT EXISTS "IX_PeriodosContables_TenantId" ON "PeriodosContables" ("TenantId");
CREATE INDEX IF NOT EXISTS "IX_PeriodosContables_Anio_Mes" ON "PeriodosContables" ("Anio", "Mes");
CREATE INDEX IF NOT EXISTS "IX_PeriodosContables_Estado" ON "PeriodosContables" ("Estado");
CREATE INDEX IF NOT EXISTS "IX_PeriodosContables_EsPeriodoActual" ON "PeriodosContables" ("EsPeriodoActual") WHERE "EsPeriodoActual" = TRUE;
CREATE UNIQUE INDEX IF NOT EXISTS "UX_PeriodosContables_Tenant_Anio_Mes" ON "PeriodosContables" ("TenantId", "Anio", "Mes") WHERE "IsDeleted" = FALSE;

-- -----------------------------------------------------
-- Tabla: AsientosContables
-- Cabecera de asientos contables
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS "AsientosContables" (
    "Id" SERIAL PRIMARY KEY,
    "TenantId" INTEGER NULL,

    -- Datos del asiento
    "NumeroAsiento" VARCHAR(50) NOT NULL,
    "FechaAsiento" DATE NOT NULL,
    "FechaContabilizacion" TIMESTAMP NULL,
    "TipoDocumento" VARCHAR(30) NOT NULL,
    "NumeroDocumento" VARCHAR(50) NULL,
    "Concepto" VARCHAR(500) NOT NULL,
    "OrigenModulo" VARCHAR(30) NULL,
    "OrigenId" INTEGER NULL,
    "OrigenReferencia" VARCHAR(100) NULL,
    "TotalDebito" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "TotalCredito" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "Estado" estado_asiento NOT NULL DEFAULT 'Borrador',
    "EsAutomatico" BOOLEAN NOT NULL DEFAULT FALSE,
    "PeriodoContableId" INTEGER NULL,
    "UsuarioAprobacion" VARCHAR(100) NULL,
    "FechaAprobacion" TIMESTAMP NULL,
    "UsuarioAnulacion" VARCHAR(100) NULL,
    "FechaAnulacion" TIMESTAMP NULL,
    "MotivoAnulacion" VARCHAR(500) NULL,
    "AsientoReversionId" INTEGER NULL,
    "Observaciones" VARCHAR(1000) NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,

    -- Campos de auditoría (ABP FullAuditedEntity)
    "CreationTime" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatorUserId" BIGINT NULL,
    "LastModificationTime" TIMESTAMP NULL,
    "LastModifierUserId" BIGINT NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeleterUserId" BIGINT NULL,
    "DeletionTime" TIMESTAMP NULL,

    -- Restricciones
    CONSTRAINT "FK_AsientosContables_PeriodoContable" FOREIGN KEY ("PeriodoContableId")
        REFERENCES "PeriodosContables" ("Id") ON DELETE SET NULL,
    CONSTRAINT "CHK_AsientosContables_Balance" CHECK ("TotalDebito" = "TotalCredito" OR "Estado" = 'Borrador')
);

-- Índices para AsientosContables
CREATE INDEX IF NOT EXISTS "IX_AsientosContables_TenantId" ON "AsientosContables" ("TenantId");
CREATE INDEX IF NOT EXISTS "IX_AsientosContables_NumeroAsiento" ON "AsientosContables" ("NumeroAsiento");
CREATE INDEX IF NOT EXISTS "IX_AsientosContables_FechaAsiento" ON "AsientosContables" ("FechaAsiento");
CREATE INDEX IF NOT EXISTS "IX_AsientosContables_Estado" ON "AsientosContables" ("Estado");
CREATE INDEX IF NOT EXISTS "IX_AsientosContables_PeriodoContableId" ON "AsientosContables" ("PeriodoContableId");
CREATE INDEX IF NOT EXISTS "IX_AsientosContables_OrigenModulo" ON "AsientosContables" ("OrigenModulo");
CREATE INDEX IF NOT EXISTS "IX_AsientosContables_TipoDocumento" ON "AsientosContables" ("TipoDocumento");
CREATE UNIQUE INDEX IF NOT EXISTS "UX_AsientosContables_Tenant_Numero" ON "AsientosContables" ("TenantId", "NumeroAsiento") WHERE "IsDeleted" = FALSE;

-- -----------------------------------------------------
-- Tabla: DetallesAsiento
-- Líneas de detalle de los asientos contables
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS "DetallesAsiento" (
    "Id" SERIAL PRIMARY KEY,
    "TenantId" INTEGER NULL,

    -- Datos del detalle
    "AsientoContableId" INTEGER NOT NULL,
    "CuentaContableId" INTEGER NOT NULL,
    "NumeroLinea" INTEGER NOT NULL DEFAULT 1,
    "Debito" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "Credito" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "Descripcion" VARCHAR(500) NULL,
    "CentroCostoId" INTEGER NULL,
    "ProyectoId" INTEGER NULL,
    "TerceroId" INTEGER NULL,
    "TipoTercero" VARCHAR(20) NULL,
    "NombreTercero" VARCHAR(200) NULL,
    "DocumentoReferencia" VARCHAR(50) NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,

    -- Campos de auditoría (ABP CreationAuditedEntity)
    "CreationTime" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatorUserId" BIGINT NULL,

    -- Restricciones
    CONSTRAINT "FK_DetallesAsiento_AsientoContable" FOREIGN KEY ("AsientoContableId")
        REFERENCES "AsientosContables" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_DetallesAsiento_CuentaContable" FOREIGN KEY ("CuentaContableId")
        REFERENCES "CuentasContables" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_DetallesAsiento_CentroCosto" FOREIGN KEY ("CentroCostoId")
        REFERENCES "CentrosCosto" ("Id") ON DELETE SET NULL,
    CONSTRAINT "CHK_DetallesAsiento_MontoPositivo" CHECK ("Debito" >= 0 AND "Credito" >= 0),
    CONSTRAINT "CHK_DetallesAsiento_SoloUno" CHECK (("Debito" > 0 AND "Credito" = 0) OR ("Debito" = 0 AND "Credito" > 0) OR ("Debito" = 0 AND "Credito" = 0))
);

-- Índices para DetallesAsiento
CREATE INDEX IF NOT EXISTS "IX_DetallesAsiento_TenantId" ON "DetallesAsiento" ("TenantId");
CREATE INDEX IF NOT EXISTS "IX_DetallesAsiento_AsientoContableId" ON "DetallesAsiento" ("AsientoContableId");
CREATE INDEX IF NOT EXISTS "IX_DetallesAsiento_CuentaContableId" ON "DetallesAsiento" ("CuentaContableId");
CREATE INDEX IF NOT EXISTS "IX_DetallesAsiento_CentroCostoId" ON "DetallesAsiento" ("CentroCostoId");
CREATE INDEX IF NOT EXISTS "IX_DetallesAsiento_TerceroId" ON "DetallesAsiento" ("TerceroId", "TipoTercero");

-- -----------------------------------------------------
-- Tabla: CierresContables
-- Registro de cierres contables mensuales y anuales
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS "CierresContables" (
    "Id" SERIAL PRIMARY KEY,
    "TenantId" INTEGER NULL,

    -- Datos del cierre
    "PeriodoContableId" INTEGER NOT NULL,
    "TipoCierre" tipo_cierre NOT NULL,
    "FechaCierre" TIMESTAMP NOT NULL,
    "UsuarioCierre" VARCHAR(100) NOT NULL,
    "Estado" estado_cierre NOT NULL DEFAULT 'Pendiente',
    "TotalAsientosProcesados" INTEGER NOT NULL DEFAULT 0,
    "TotalCuentasProcesadas" INTEGER NOT NULL DEFAULT 0,
    "AsientoCierreId" INTEGER NULL,
    "AsientoAperturaId" INTEGER NULL,
    "ResultadoEjercicio" DECIMAL(18,2) NULL,
    "TotalIngresos" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "TotalGastos" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "TotalCostos" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "Observaciones" VARCHAR(1000) NULL,
    "FueRevertido" BOOLEAN NOT NULL DEFAULT FALSE,
    "FechaReversion" TIMESTAMP NULL,
    "UsuarioReversion" VARCHAR(100) NULL,
    "MotivoReversion" VARCHAR(500) NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,

    -- Campos de auditoría (ABP FullAuditedEntity)
    "CreationTime" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatorUserId" BIGINT NULL,
    "LastModificationTime" TIMESTAMP NULL,
    "LastModifierUserId" BIGINT NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeleterUserId" BIGINT NULL,
    "DeletionTime" TIMESTAMP NULL,

    -- Restricciones
    CONSTRAINT "FK_CierresContables_PeriodoContable" FOREIGN KEY ("PeriodoContableId")
        REFERENCES "PeriodosContables" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_CierresContables_AsientoCierre" FOREIGN KEY ("AsientoCierreId")
        REFERENCES "AsientosContables" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_CierresContables_AsientoApertura" FOREIGN KEY ("AsientoAperturaId")
        REFERENCES "AsientosContables" ("Id") ON DELETE SET NULL
);

-- Índices para CierresContables
CREATE INDEX IF NOT EXISTS "IX_CierresContables_TenantId" ON "CierresContables" ("TenantId");
CREATE INDEX IF NOT EXISTS "IX_CierresContables_PeriodoContableId" ON "CierresContables" ("PeriodoContableId");
CREATE INDEX IF NOT EXISTS "IX_CierresContables_TipoCierre" ON "CierresContables" ("TipoCierre");
CREATE INDEX IF NOT EXISTS "IX_CierresContables_Estado" ON "CierresContables" ("Estado");
CREATE INDEX IF NOT EXISTS "IX_CierresContables_FechaCierre" ON "CierresContables" ("FechaCierre");

-- -----------------------------------------------------
-- Tabla: SaldosCuenta
-- Saldos calculados de cuentas por período
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS "SaldosCuenta" (
    "Id" SERIAL PRIMARY KEY,
    "TenantId" INTEGER NULL,

    -- Datos del saldo
    "CuentaContableId" INTEGER NOT NULL,
    "PeriodoContableId" INTEGER NOT NULL,
    "SaldoInicial" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "TotalDebitos" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "TotalCreditos" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "SaldoFinal" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "SaldoDeudor" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "SaldoAcreedor" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "NumeroMovimientos" INTEGER NOT NULL DEFAULT 0,
    "FechaCalculo" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "EsSaldoCierre" BOOLEAN NOT NULL DEFAULT FALSE,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,

    -- Campos de auditoría (ABP FullAuditedEntity)
    "CreationTime" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatorUserId" BIGINT NULL,
    "LastModificationTime" TIMESTAMP NULL,
    "LastModifierUserId" BIGINT NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeleterUserId" BIGINT NULL,
    "DeletionTime" TIMESTAMP NULL,

    -- Restricciones
    CONSTRAINT "FK_SaldosCuenta_CuentaContable" FOREIGN KEY ("CuentaContableId")
        REFERENCES "CuentasContables" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_SaldosCuenta_PeriodoContable" FOREIGN KEY ("PeriodoContableId")
        REFERENCES "PeriodosContables" ("Id") ON DELETE RESTRICT
);

-- Índices para SaldosCuenta
CREATE INDEX IF NOT EXISTS "IX_SaldosCuenta_TenantId" ON "SaldosCuenta" ("TenantId");
CREATE INDEX IF NOT EXISTS "IX_SaldosCuenta_CuentaContableId" ON "SaldosCuenta" ("CuentaContableId");
CREATE INDEX IF NOT EXISTS "IX_SaldosCuenta_PeriodoContableId" ON "SaldosCuenta" ("PeriodoContableId");
CREATE INDEX IF NOT EXISTS "IX_SaldosCuenta_EsSaldoCierre" ON "SaldosCuenta" ("EsSaldoCierre");
CREATE UNIQUE INDEX IF NOT EXISTS "UX_SaldosCuenta_Cuenta_Periodo" ON "SaldosCuenta" ("TenantId", "CuentaContableId", "PeriodoContableId") WHERE "IsDeleted" = FALSE;

-- -----------------------------------------------------
-- Tabla: ConfiguracionContable
-- Configuración del módulo contable
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS "ConfiguracionContable" (
    "Id" SERIAL PRIMARY KEY,
    "TenantId" INTEGER NULL,

    -- Datos de configuración
    "Clave" VARCHAR(100) NOT NULL,
    "Valor" VARCHAR(500) NULL,
    "Descripcion" VARCHAR(300) NULL,
    "TipoDato" VARCHAR(20) NULL,
    "Categoria" VARCHAR(50) NULL,
    "EsEditable" BOOLEAN NOT NULL DEFAULT TRUE,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,

    -- Campos de auditoría (ABP FullAuditedEntity)
    "CreationTime" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatorUserId" BIGINT NULL,
    "LastModificationTime" TIMESTAMP NULL,
    "LastModifierUserId" BIGINT NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeleterUserId" BIGINT NULL,
    "DeletionTime" TIMESTAMP NULL
);

-- Índices para ConfiguracionContable
CREATE INDEX IF NOT EXISTS "IX_ConfiguracionContable_TenantId" ON "ConfiguracionContable" ("TenantId");
CREATE INDEX IF NOT EXISTS "IX_ConfiguracionContable_Clave" ON "ConfiguracionContable" ("Clave");
CREATE INDEX IF NOT EXISTS "IX_ConfiguracionContable_Categoria" ON "ConfiguracionContable" ("Categoria");
CREATE UNIQUE INDEX IF NOT EXISTS "UX_ConfiguracionContable_Tenant_Clave" ON "ConfiguracionContable" ("TenantId", "Clave") WHERE "IsDeleted" = FALSE;

-- =====================================================
-- PASO 3: CREAR FUNCIONES Y TRIGGERS
-- =====================================================

-- Función para actualizar totales del asiento
CREATE OR REPLACE FUNCTION fn_actualizar_totales_asiento()
RETURNS TRIGGER AS $$
BEGIN
    UPDATE "AsientosContables"
    SET
        "TotalDebito" = (SELECT COALESCE(SUM("Debito"), 0) FROM "DetallesAsiento" WHERE "AsientoContableId" = COALESCE(NEW."AsientoContableId", OLD."AsientoContableId")),
        "TotalCredito" = (SELECT COALESCE(SUM("Credito"), 0) FROM "DetallesAsiento" WHERE "AsientoContableId" = COALESCE(NEW."AsientoContableId", OLD."AsientoContableId")),
        "LastModificationTime" = CURRENT_TIMESTAMP
    WHERE "Id" = COALESCE(NEW."AsientoContableId", OLD."AsientoContableId");

    RETURN COALESCE(NEW, OLD);
END;
$$ LANGUAGE plpgsql;

-- Trigger para actualizar totales al insertar/modificar/eliminar detalles
DROP TRIGGER IF EXISTS trg_actualizar_totales_asiento ON "DetallesAsiento";
CREATE TRIGGER trg_actualizar_totales_asiento
    AFTER INSERT OR UPDATE OR DELETE ON "DetallesAsiento"
    FOR EACH ROW
    EXECUTE FUNCTION fn_actualizar_totales_asiento();

-- Función para validar que solo haya un período actual por tenant
CREATE OR REPLACE FUNCTION fn_validar_periodo_actual()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW."EsPeriodoActual" = TRUE THEN
        UPDATE "PeriodosContables"
        SET "EsPeriodoActual" = FALSE
        WHERE "TenantId" IS NOT DISTINCT FROM NEW."TenantId"
          AND "Id" != NEW."Id"
          AND "EsPeriodoActual" = TRUE;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Trigger para mantener solo un período actual
DROP TRIGGER IF EXISTS trg_validar_periodo_actual ON "PeriodosContables";
CREATE TRIGGER trg_validar_periodo_actual
    BEFORE INSERT OR UPDATE ON "PeriodosContables"
    FOR EACH ROW
    EXECUTE FUNCTION fn_validar_periodo_actual();

-- Función para generar número de asiento automático
CREATE OR REPLACE FUNCTION fn_generar_numero_asiento(p_tenant_id INTEGER, p_anio INTEGER)
RETURNS VARCHAR(50) AS $$
DECLARE
    v_ultimo INTEGER;
    v_numero VARCHAR(50);
BEGIN
    SELECT COALESCE(MAX(CAST(SUBSTRING("NumeroAsiento" FROM 'AS-\d{4}-(\d+)') AS INTEGER)), 0) + 1
    INTO v_ultimo
    FROM "AsientosContables"
    WHERE ("TenantId" IS NOT DISTINCT FROM p_tenant_id)
      AND "NumeroAsiento" LIKE 'AS-' || p_anio || '-%';

    v_numero := 'AS-' || p_anio || '-' || LPAD(v_ultimo::TEXT, 6, '0');

    RETURN v_numero;
END;
$$ LANGUAGE plpgsql;

-- =====================================================
-- PASO 4: INSERTAR CONFIGURACION INICIAL
-- =====================================================

-- Insertar configuraciones por defecto (sin tenant específico, se copia al crear tenant)
INSERT INTO "ConfiguracionContable" ("Clave", "Valor", "Descripcion", "TipoDato", "Categoria", "EsEditable")
VALUES
    -- General
    ('FORMATO_NUMERO_ASIENTO', 'AS-{ANIO}-{SECUENCIA}', 'Formato para número de asiento', 'STRING', 'GENERAL', FALSE),
    ('ULTIMO_NUMERO_ASIENTO', '0', 'Último número de asiento generado', 'INTEGER', 'GENERAL', FALSE),
    ('ANIO_FISCAL_ACTUAL', '2025', 'Año fiscal actual', 'INTEGER', 'GENERAL', TRUE),
    ('MES_CONTABLE_ACTUAL', '1', 'Mes contable actual', 'INTEGER', 'GENERAL', TRUE),

    -- Cuentas de integración - Citas
    ('CUENTA_CAJA_GENERAL', '1.1.01.001', 'Cuenta de Caja General', 'STRING', 'INTEGRACION_CITAS', TRUE),
    ('CUENTA_BANCOS', '1.1.01.003', 'Cuenta de Bancos', 'STRING', 'INTEGRACION_CITAS', TRUE),
    ('CUENTA_INGRESOS_CONSULTAS', '4.1.01.001', 'Cuenta de Ingresos por Consultas', 'STRING', 'INTEGRACION_CITAS', TRUE),
    ('CUENTA_INGRESOS_TERAPIAS', '4.1.01.002', 'Cuenta de Ingresos por Terapias', 'STRING', 'INTEGRACION_CITAS', TRUE),
    ('CUENTA_INGRESOS_RIESGO_LABORAL', '4.1.01.003', 'Cuenta de Ingresos por Riesgo Laboral', 'STRING', 'INTEGRACION_CITAS', TRUE),

    -- Cuentas de integración - Seguros
    ('CUENTA_CXC_PACIENTES', '1.1.02.001', 'Cuenta de CxC Pacientes', 'STRING', 'INTEGRACION_SEGUROS', TRUE),
    ('CUENTA_CXC_SEGUROS', '1.1.02.002', 'Cuenta de CxC Seguros Privados', 'STRING', 'INTEGRACION_SEGUROS', TRUE),
    ('CUENTA_CXC_ARS', '1.1.02.003', 'Cuenta de CxC ARS', 'STRING', 'INTEGRACION_SEGUROS', TRUE),
    ('CUENTA_CXC_RIESGO_LABORAL', '1.1.02.004', 'Cuenta de CxC Riesgo Laboral', 'STRING', 'INTEGRACION_SEGUROS', TRUE),

    -- Cuentas de integración - Nómina
    ('CUENTA_GASTO_SUELDOS', '5.1.01.001', 'Cuenta de Gasto Sueldos', 'STRING', 'INTEGRACION_NOMINA', TRUE),
    ('CUENTA_GASTO_HORAS_EXTRAS', '5.1.01.002', 'Cuenta de Gasto Horas Extras', 'STRING', 'INTEGRACION_NOMINA', TRUE),
    ('CUENTA_GASTO_APORTE_AFP', '5.1.01.003', 'Cuenta de Gasto Aporte Patronal AFP', 'STRING', 'INTEGRACION_NOMINA', TRUE),
    ('CUENTA_GASTO_APORTE_SFS', '5.1.01.004', 'Cuenta de Gasto Aporte Patronal SFS', 'STRING', 'INTEGRACION_NOMINA', TRUE),
    ('CUENTA_GASTO_APORTE_ARL', '5.1.01.005', 'Cuenta de Gasto Aporte Patronal ARL', 'STRING', 'INTEGRACION_NOMINA', TRUE),
    ('CUENTA_SUELDOS_POR_PAGAR', '2.1.01.001', 'Cuenta de Sueldos por Pagar', 'STRING', 'INTEGRACION_NOMINA', TRUE),
    ('CUENTA_AFP_POR_PAGAR', '2.1.02.001', 'Cuenta de AFP por Pagar', 'STRING', 'INTEGRACION_NOMINA', TRUE),
    ('CUENTA_SFS_POR_PAGAR', '2.1.02.002', 'Cuenta de SFS por Pagar', 'STRING', 'INTEGRACION_NOMINA', TRUE),
    ('CUENTA_ARL_POR_PAGAR', '2.1.02.003', 'Cuenta de ARL por Pagar', 'STRING', 'INTEGRACION_NOMINA', TRUE),
    ('CUENTA_ISR_RETENIDO', '2.1.03.001', 'Cuenta de ISR Retenido', 'STRING', 'INTEGRACION_NOMINA', TRUE),

    -- Cuentas de integración - Inventario
    ('CUENTA_INVENTARIO_SUMINISTROS', '1.1.03.001', 'Cuenta de Inventario Suministros Médicos', 'STRING', 'INTEGRACION_INVENTARIO', TRUE),
    ('CUENTA_INVENTARIO_MEDICAMENTOS', '1.1.03.002', 'Cuenta de Inventario Medicamentos', 'STRING', 'INTEGRACION_INVENTARIO', TRUE),
    ('CUENTA_GASTO_SUMINISTROS', '6.1.01.001', 'Cuenta de Gasto Suministros Consumidos', 'STRING', 'INTEGRACION_INVENTARIO', TRUE),
    ('CUENTA_CXP_PROVEEDORES', '2.1.01.002', 'Cuenta de CxP Proveedores', 'STRING', 'INTEGRACION_INVENTARIO', TRUE),

    -- Cuentas de integración - Activos Fijos
    ('CUENTA_ACTIVOS_EQUIPOS_MEDICOS', '1.2.01.001', 'Cuenta de Equipos Médicos', 'STRING', 'INTEGRACION_ACTIVOS', TRUE),
    ('CUENTA_ACTIVOS_MOBILIARIO', '1.2.01.002', 'Cuenta de Mobiliario y Equipos de Oficina', 'STRING', 'INTEGRACION_ACTIVOS', TRUE),
    ('CUENTA_ACTIVOS_COMPUTO', '1.2.01.003', 'Cuenta de Equipos de Cómputo', 'STRING', 'INTEGRACION_ACTIVOS', TRUE),
    ('CUENTA_DEP_EQUIPOS_MEDICOS', '1.2.02.001', 'Cuenta Depreciación Acum. Equipos Médicos', 'STRING', 'INTEGRACION_ACTIVOS', TRUE),
    ('CUENTA_DEP_MOBILIARIO', '1.2.02.002', 'Cuenta Depreciación Acum. Mobiliario', 'STRING', 'INTEGRACION_ACTIVOS', TRUE),
    ('CUENTA_DEP_COMPUTO', '1.2.02.003', 'Cuenta Depreciación Acum. Equipos Cómputo', 'STRING', 'INTEGRACION_ACTIVOS', TRUE),
    ('CUENTA_GASTO_DEPRECIACION', '5.1.02.001', 'Cuenta de Gasto Depreciación', 'STRING', 'INTEGRACION_ACTIVOS', TRUE),

    -- Cuentas de Cierre
    ('CUENTA_RESULTADO_EJERCICIO', '3.3.01.001', 'Cuenta de Resultado del Ejercicio', 'STRING', 'CIERRE', TRUE),
    ('CUENTA_UTILIDADES_RETENIDAS', '3.2.01.001', 'Cuenta de Utilidades Retenidas', 'STRING', 'CIERRE', TRUE),

    -- Configuración de Cierre
    ('PERMITIR_CIERRE_AUTOMATICO', 'FALSE', 'Permitir cierre automático mensual', 'BOOLEAN', 'CIERRE', TRUE),
    ('DIA_CIERRE_MENSUAL', '5', 'Día del mes para cierre automático', 'INTEGER', 'CIERRE', TRUE),
    ('REQUIERE_APROBACION_ASIENTOS', 'FALSE', 'Requiere aprobación de asientos', 'BOOLEAN', 'CIERRE', TRUE)
ON CONFLICT DO NOTHING;

-- =====================================================
-- PASO 5: CREAR VISTAS PARA REPORTES
-- =====================================================

-- Vista: Balance de Comprobación
CREATE OR REPLACE VIEW vw_balance_comprobacion AS
SELECT
    cc."TenantId",
    pc."Anio",
    pc."Mes",
    cc."Id" AS "CuentaId",
    cc."Codigo",
    cc."Nombre",
    cc."TipoCuenta",
    cc."Naturaleza",
    cc."Nivel",
    COALESCE(sc."SaldoInicial", 0) AS "SaldoInicial",
    COALESCE(sc."TotalDebitos", 0) AS "Debitos",
    COALESCE(sc."TotalCreditos", 0) AS "Creditos",
    COALESCE(sc."SaldoFinal", 0) AS "SaldoFinal",
    COALESCE(sc."SaldoDeudor", 0) AS "SaldoDeudor",
    COALESCE(sc."SaldoAcreedor", 0) AS "SaldoAcreedor"
FROM "CuentasContables" cc
CROSS JOIN "PeriodosContables" pc
LEFT JOIN "SaldosCuenta" sc ON sc."CuentaContableId" = cc."Id"
    AND sc."PeriodoContableId" = pc."Id"
    AND sc."IsDeleted" = FALSE
WHERE cc."IsDeleted" = FALSE
  AND cc."IsActive" = TRUE
  AND pc."IsDeleted" = FALSE;

-- Vista: Libro Mayor
CREATE OR REPLACE VIEW vw_libro_mayor AS
SELECT
    da."TenantId",
    ac."FechaAsiento",
    ac."NumeroAsiento",
    ac."Concepto",
    cc."Id" AS "CuentaId",
    cc."Codigo" AS "CodigoCuenta",
    cc."Nombre" AS "NombreCuenta",
    da."Descripcion" AS "DescripcionMovimiento",
    da."Debito",
    da."Credito",
    da."DocumentoReferencia",
    ac."OrigenModulo",
    pc."Anio",
    pc."Mes"
FROM "DetallesAsiento" da
INNER JOIN "AsientosContables" ac ON ac."Id" = da."AsientoContableId"
INNER JOIN "CuentasContables" cc ON cc."Id" = da."CuentaContableId"
LEFT JOIN "PeriodosContables" pc ON pc."Id" = ac."PeriodoContableId"
WHERE da."IsActive" = TRUE
  AND ac."IsDeleted" = FALSE
  AND ac."Estado" IN ('Contabilizado', 'Aprobado')
  AND cc."IsDeleted" = FALSE;

-- Vista: Resumen por Módulo de Origen
CREATE OR REPLACE VIEW vw_resumen_por_modulo AS
SELECT
    ac."TenantId",
    ac."OrigenModulo",
    DATE_TRUNC('month', ac."FechaAsiento") AS "Mes",
    COUNT(*) AS "CantidadAsientos",
    SUM(ac."TotalDebito") AS "TotalDebitos",
    SUM(ac."TotalCredito") AS "TotalCreditos"
FROM "AsientosContables" ac
WHERE ac."IsDeleted" = FALSE
  AND ac."Estado" IN ('Contabilizado', 'Aprobado')
GROUP BY ac."TenantId", ac."OrigenModulo", DATE_TRUNC('month', ac."FechaAsiento");

-- =====================================================
-- PASO 6: MENSAJES DE VERIFICACION
-- =====================================================

DO $$
BEGIN
    RAISE NOTICE '=====================================================';
    RAISE NOTICE 'TABLAS DE CONTABILIDAD CREADAS EXITOSAMENTE';
    RAISE NOTICE '=====================================================';
    RAISE NOTICE 'Tablas creadas:';
    RAISE NOTICE '  - CentrosCosto';
    RAISE NOTICE '  - CuentasContables';
    RAISE NOTICE '  - PeriodosContables';
    RAISE NOTICE '  - AsientosContables';
    RAISE NOTICE '  - DetallesAsiento';
    RAISE NOTICE '  - CierresContables';
    RAISE NOTICE '  - SaldosCuenta';
    RAISE NOTICE '  - ConfiguracionContable';
    RAISE NOTICE '';
    RAISE NOTICE 'Vistas creadas:';
    RAISE NOTICE '  - vw_balance_comprobacion';
    RAISE NOTICE '  - vw_libro_mayor';
    RAISE NOTICE '  - vw_resumen_por_modulo';
    RAISE NOTICE '';
    RAISE NOTICE 'Funciones creadas:';
    RAISE NOTICE '  - fn_actualizar_totales_asiento()';
    RAISE NOTICE '  - fn_validar_periodo_actual()';
    RAISE NOTICE '  - fn_generar_numero_asiento()';
    RAISE NOTICE '';
    RAISE NOTICE 'IMPORTANTE: Ejecute el script de catálogo de cuentas';
    RAISE NOTICE 'para cargar las cuentas contables iniciales.';
    RAISE NOTICE '=====================================================';
END $$;
