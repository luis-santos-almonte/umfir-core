-- =====================================================
-- CATALOGO DE CUENTAS CONTABLES PARA CLINICA MEDICA
-- Base de datos: PostgreSQL
-- Sistema: UMFIR - Sistema de Gestión Clínica
-- País: República Dominicana
-- Normativa: NIIF/IFRS + DGII
-- Fecha: 2025-12-01
-- =====================================================

-- =====================================================
-- INSTRUCCIONES DE USO:
-- 1. Primero ejecute el script: crear_tablas_contabilidad_postgres.sql
-- 2. Luego ejecute este script para cargar el catálogo
-- 3. Ajuste el TenantId según corresponda
-- =====================================================

-- Variable para el TenantId (NULL para catálogo global)
-- Cambie este valor si desea crear el catálogo para un tenant específico
DO $$
DECLARE
    v_tenant_id INTEGER := NULL; -- Cambiar por el TenantId específico si es necesario
    v_user_id BIGINT := 1; -- ID del usuario que crea las cuentas
BEGIN

-- =====================================================
-- 1. ACTIVOS
-- =====================================================

-- Nivel 1: ACTIVOS
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
VALUES (v_tenant_id, '1', 'ACTIVOS', 'Bienes y derechos de la empresa', NULL, 'Activo', 'Deudora', 1, FALSE, 100, v_user_id);

-- Nivel 2: Activo Corriente
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1', 'ACTIVO CORRIENTE', 'Activos líquidos y realizables a corto plazo', "Id", 'Activo', 'Deudora', 2, FALSE, 110, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Efectivo y Equivalentes
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.01', 'EFECTIVO Y EQUIVALENTES', 'Dinero en caja y bancos', "Id", 'Activo', 'Deudora', 3, FALSE, 111, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 4: Cuentas de Efectivo
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.01.001', 'Caja General', 'Efectivo en caja principal', "Id", 'Activo', 'Deudora', 4, TRUE, TRUE, 'CITAS', 1111, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.01.002', 'Caja Chica', 'Fondo para gastos menores', "Id", 'Activo', 'Deudora', 4, TRUE, 1112, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.01.003', 'Bancos', 'Cuentas bancarias', "Id", 'Activo', 'Deudora', 4, TRUE, TRUE, 'CITAS', 1113, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.01.004', 'Bancos - Cuenta Nómina', 'Cuenta bancaria para nómina', "Id", 'Activo', 'Deudora', 4, TRUE, 1114, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Cuentas por Cobrar
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.02', 'CUENTAS POR COBRAR', 'Derechos de cobro a terceros', "Id", 'Activo', 'Deudora', 3, FALSE, 112, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.02.001', 'CxC Pacientes', 'Cuentas por cobrar a pacientes', "Id", 'Activo', 'Deudora', 4, TRUE, 1121, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.02.002', 'CxC Seguros Privados', 'Cuentas por cobrar a seguros privados', "Id", 'Activo', 'Deudora', 4, TRUE, TRUE, 'AUTORIZACIONES', 1122, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.02.003', 'CxC ARS (Administradoras de Riesgos de Salud)', 'Cuentas por cobrar a ARS', "Id", 'Activo', 'Deudora', 4, TRUE, TRUE, 'AUTORIZACIONES', 1123, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.02.004', 'CxC Riesgo Laboral (ARL)', 'Cuentas por cobrar a ARL', "Id", 'Activo', 'Deudora', 4, TRUE, TRUE, 'AUTORIZACIONES', 1124, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.02.005', 'Provisión Cuentas Incobrables', 'Provisión para cuentas de difícil cobro', "Id", 'Activo', 'Acreedora', 4, TRUE, 1125, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Inventarios
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.03', 'INVENTARIOS', 'Existencias de materiales y suministros', "Id", 'Activo', 'Deudora', 3, FALSE, 113, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.03.001', 'Inventario Suministros Médicos', 'Material médico y de curación', "Id", 'Activo', 'Deudora', 4, TRUE, TRUE, 'INVENTARIO', 1131, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.03' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.03.002', 'Inventario Medicamentos', 'Medicamentos en existencia', "Id", 'Activo', 'Deudora', 4, TRUE, TRUE, 'INVENTARIO', 1132, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.03' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.03.003', 'Inventario Materiales de Oficina', 'Papelería y materiales de oficina', "Id", 'Activo', 'Deudora', 4, TRUE, 1133, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.03' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.03.004', 'Inventario Materiales de Limpieza', 'Productos de limpieza y aseo', "Id", 'Activo', 'Deudora', 4, TRUE, 1134, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.03' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Pagos Anticipados
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.04', 'PAGOS ANTICIPADOS', 'Gastos pagados por anticipado', "Id", 'Activo', 'Deudora', 3, FALSE, 114, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.04.001', 'Seguros Pagados por Anticipado', 'Primas de seguro pagadas anticipadamente', "Id", 'Activo', 'Deudora', 4, TRUE, 1141, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.04' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.04.002', 'Alquileres Pagados por Anticipado', 'Rentas pagadas anticipadamente', "Id", 'Activo', 'Deudora', 4, TRUE, 1142, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.04' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.1.04.003', 'Anticipos a Proveedores', 'Anticipos entregados a proveedores', "Id", 'Activo', 'Deudora', 4, TRUE, 1143, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.1.04' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 2: Activo No Corriente
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2', 'ACTIVO NO CORRIENTE', 'Activos de largo plazo', "Id", 'Activo', 'Deudora', 2, FALSE, 120, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Propiedad, Planta y Equipo
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.01', 'PROPIEDAD, PLANTA Y EQUIPO', 'Activos fijos de la empresa', "Id", 'Activo', 'Deudora', 3, FALSE, 121, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.01.001', 'Equipos Médicos', 'Equipos para diagnóstico y tratamiento', "Id", 'Activo', 'Deudora', 4, TRUE, TRUE, 'ACTIVOS_FIJOS', 1211, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.01.002', 'Mobiliario y Equipos de Oficina', 'Muebles y equipos de oficina', "Id", 'Activo', 'Deudora', 4, TRUE, TRUE, 'ACTIVOS_FIJOS', 1212, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.01.003', 'Equipos de Cómputo', 'Computadoras y equipos de tecnología', "Id", 'Activo', 'Deudora', 4, TRUE, TRUE, 'ACTIVOS_FIJOS', 1213, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.01.004', 'Vehículos', 'Vehículos de la empresa', "Id", 'Activo', 'Deudora', 4, TRUE, 1214, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.01.005', 'Edificios y Mejoras', 'Inmuebles y mejoras a propiedades', "Id", 'Activo', 'Deudora', 4, TRUE, 1215, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Depreciación Acumulada
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.02', 'DEPRECIACION ACUMULADA', 'Depreciación acumulada de activos fijos', "Id", 'Activo', 'Acreedora', 3, FALSE, 122, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.02.001', 'Dep. Acum. Equipos Médicos', 'Depreciación acumulada de equipos médicos', "Id", 'Activo', 'Acreedora', 4, TRUE, TRUE, 'ACTIVOS_FIJOS', 1221, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.02.002', 'Dep. Acum. Mobiliario y Equipos', 'Depreciación acumulada de mobiliario', "Id", 'Activo', 'Acreedora', 4, TRUE, TRUE, 'ACTIVOS_FIJOS', 1222, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.02.003', 'Dep. Acum. Equipos de Cómputo', 'Depreciación acumulada de equipos de cómputo', "Id", 'Activo', 'Acreedora', 4, TRUE, TRUE, 'ACTIVOS_FIJOS', 1223, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.02.004', 'Dep. Acum. Vehículos', 'Depreciación acumulada de vehículos', "Id", 'Activo', 'Acreedora', 4, TRUE, 1224, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '1.2.02.005', 'Dep. Acum. Edificios', 'Depreciación acumulada de edificios', "Id", 'Activo', 'Acreedora', 4, TRUE, 1225, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '1.2.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- =====================================================
-- 2. PASIVOS
-- =====================================================

-- Nivel 1: PASIVOS
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
VALUES (v_tenant_id, '2', 'PASIVOS', 'Obligaciones de la empresa', NULL, 'Pasivo', 'Acreedora', 1, FALSE, 200, v_user_id);

-- Nivel 2: Pasivo Corriente
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1', 'PASIVO CORRIENTE', 'Obligaciones a corto plazo', "Id", 'Pasivo', 'Acreedora', 2, FALSE, 210, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Cuentas por Pagar
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.01', 'CUENTAS POR PAGAR', 'Obligaciones con terceros', "Id", 'Pasivo', 'Acreedora', 3, FALSE, 211, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.01.001', 'Sueldos por Pagar', 'Sueldos pendientes de pago', "Id", 'Pasivo', 'Acreedora', 4, TRUE, TRUE, 'NOMINA', 2111, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.01.002', 'CxP Proveedores', 'Deudas con proveedores', "Id", 'Pasivo', 'Acreedora', 4, TRUE, TRUE, 'INVENTARIO', 2112, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.01.003', 'CxP Servicios Profesionales', 'Deudas por servicios profesionales', "Id", 'Pasivo', 'Acreedora', 4, TRUE, 2113, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Retenciones por Pagar (TSS)
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.02', 'RETENCIONES POR PAGAR (TSS)', 'Retenciones de Seguridad Social', "Id", 'Pasivo', 'Acreedora', 3, FALSE, 212, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.02.001', 'AFP por Pagar', 'Aportes AFP por pagar (Empleado 2.87% + Patronal 7.10%)', "Id", 'Pasivo', 'Acreedora', 4, TRUE, TRUE, 'NOMINA', 2121, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.02.002', 'SFS por Pagar', 'Aportes SFS por pagar (Empleado 3.04% + Patronal 7.09%)', "Id", 'Pasivo', 'Acreedora', 4, TRUE, TRUE, 'NOMINA', 2122, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.02.003', 'ARL por Pagar', 'Aportes ARL por pagar (Patronal 1.10%-1.40%)', "Id", 'Pasivo', 'Acreedora', 4, TRUE, TRUE, 'NOMINA', 2123, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Impuestos por Pagar
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.03', 'IMPUESTOS POR PAGAR', 'Impuestos pendientes de pago', "Id", 'Pasivo', 'Acreedora', 3, FALSE, 213, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.03.001', 'ISR Retenido Empleados', 'Impuesto sobre la renta retenido', "Id", 'Pasivo', 'Acreedora', 4, TRUE, TRUE, 'NOMINA', 2131, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1.03' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.03.002', 'ITBIS por Pagar', 'Impuesto a transferencia de bienes', "Id", 'Pasivo', 'Acreedora', 4, TRUE, 2132, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1.03' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.03.003', 'ISR Corporativo por Pagar', 'Impuesto sobre la renta de la empresa', "Id", 'Pasivo', 'Acreedora', 4, TRUE, 2133, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1.03' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '2.1.03.004', 'Anticipos ISR por Pagar', 'Anticipos mensuales del ISR', "Id", 'Pasivo', 'Acreedora', 4, TRUE, 2134, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '2.1.03' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- =====================================================
-- 3. PATRIMONIO
-- =====================================================

-- Nivel 1: PATRIMONIO
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
VALUES (v_tenant_id, '3', 'PATRIMONIO', 'Capital y reservas de la empresa', NULL, 'Patrimonio', 'Acreedora', 1, FALSE, 300, v_user_id);

-- Nivel 2: Capital
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '3.1', 'CAPITAL SOCIAL', 'Capital aportado por los socios', "Id", 'Patrimonio', 'Acreedora', 2, FALSE, 310, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '3' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '3.1.01', 'CAPITAL SUSCRITO Y PAGADO', 'Capital aportado por los accionistas', "Id", 'Patrimonio', 'Acreedora', 3, FALSE, 311, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '3.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '3.1.01.001', 'Capital Social', 'Capital social pagado', "Id", 'Patrimonio', 'Acreedora', 4, TRUE, 3111, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '3.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 2: Resultados Acumulados
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '3.2', 'RESULTADOS ACUMULADOS', 'Utilidades retenidas de ejercicios anteriores', "Id", 'Patrimonio', 'Acreedora', 2, FALSE, 320, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '3' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '3.2.01', 'UTILIDADES RETENIDAS', 'Utilidades acumuladas de períodos anteriores', "Id", 'Patrimonio', 'Acreedora', 3, FALSE, 321, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '3.2' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '3.2.01.001', 'Utilidades Retenidas', 'Utilidades de ejercicios anteriores', "Id", 'Patrimonio', 'Acreedora', 4, TRUE, TRUE, '3.3.01.001', 3211, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '3.2.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '3.2.01.002', 'Pérdidas Acumuladas', 'Pérdidas de ejercicios anteriores', "Id", 'Patrimonio', 'Deudora', 4, TRUE, 3212, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '3.2.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 2: Resultado del Ejercicio
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '3.3', 'RESULTADO DEL EJERCICIO', 'Utilidad o pérdida del período actual', "Id", 'Patrimonio', 'Acreedora', 2, FALSE, 330, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '3' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "Orden", "CreatorUserId")
SELECT v_tenant_id, '3.3.01', 'RESULTADO DEL PERIODO', 'Resultado del ejercicio actual', "Id", 'Patrimonio', 'Acreedora', 3, FALSE, 331, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '3.3' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "Orden", "CreatorUserId")
SELECT v_tenant_id, '3.3.01.001', 'Resultado del Ejercicio', 'Utilidad o pérdida del ejercicio actual', "Id", 'Patrimonio', 'Acreedora', 4, TRUE, TRUE, 'CIERRE', 3311, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '3.3.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- =====================================================
-- 4. INGRESOS
-- =====================================================

-- Nivel 1: INGRESOS
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
VALUES (v_tenant_id, '4', 'INGRESOS', 'Ingresos operacionales y no operacionales', NULL, 'Ingreso', 'Acreedora', 1, FALSE, TRUE, '3.3.01.001', 400, v_user_id);

-- Nivel 2: Ingresos Operacionales
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '4.1', 'INGRESOS OPERACIONALES', 'Ingresos por servicios médicos', "Id", 'Ingreso', 'Acreedora', 2, FALSE, TRUE, '3.3.01.001', 410, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '4' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Servicios Médicos
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '4.1.01', 'SERVICIOS MEDICOS', 'Ingresos por servicios médicos prestados', "Id", 'Ingreso', 'Acreedora', 3, FALSE, TRUE, '3.3.01.001', 411, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '4.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '4.1.01.001', 'Ingresos por Consultas', 'Ingresos por consultas médicas', "Id", 'Ingreso', 'Acreedora', 4, TRUE, TRUE, 'CITAS', TRUE, '3.3.01.001', 4111, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '4.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '4.1.01.002', 'Ingresos por Terapias', 'Ingresos por terapias y rehabilitación', "Id", 'Ingreso', 'Acreedora', 4, TRUE, TRUE, 'CITAS', TRUE, '3.3.01.001', 4112, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '4.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '4.1.01.003', 'Ingresos por Riesgo Laboral', 'Ingresos por servicios de riesgo laboral (ARL)', "Id", 'Ingreso', 'Acreedora', 4, TRUE, TRUE, 'CITAS', TRUE, '3.3.01.001', 4113, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '4.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '4.1.01.004', 'Ingresos por Procedimientos', 'Ingresos por procedimientos especiales', "Id", 'Ingreso', 'Acreedora', 4, TRUE, TRUE, '3.3.01.001', 4114, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '4.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '4.1.01.005', 'Ingresos por Estudios Diagnósticos', 'Ingresos por laboratorio e imagenología', "Id", 'Ingreso', 'Acreedora', 4, TRUE, TRUE, '3.3.01.001', 4115, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '4.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '4.1.01.099', 'Otros Ingresos por Servicios', 'Otros ingresos operacionales', "Id", 'Ingreso', 'Acreedora', 4, TRUE, TRUE, '3.3.01.001', 4199, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '4.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 2: Ingresos No Operacionales
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '4.2', 'OTROS INGRESOS', 'Ingresos no operacionales', "Id", 'Ingreso', 'Acreedora', 2, FALSE, TRUE, '3.3.01.001', 420, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '4' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '4.2.01', 'INGRESOS FINANCIEROS', 'Ingresos por intereses y rendimientos', "Id", 'Ingreso', 'Acreedora', 3, FALSE, TRUE, '3.3.01.001', 421, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '4.2' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '4.2.01.001', 'Intereses Ganados', 'Intereses bancarios y financieros', "Id", 'Ingreso', 'Acreedora', 4, TRUE, TRUE, '3.3.01.001', 4211, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '4.2.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- =====================================================
-- 5. GASTOS
-- =====================================================

-- Nivel 1: GASTOS
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
VALUES (v_tenant_id, '5', 'GASTOS', 'Gastos operacionales y administrativos', NULL, 'Gasto', 'Deudora', 1, FALSE, TRUE, '3.3.01.001', 500, v_user_id);

-- Nivel 2: Gastos Operacionales
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1', 'GASTOS OPERACIONALES', 'Gastos de operación del negocio', "Id", 'Gasto', 'Deudora', 2, FALSE, TRUE, '3.3.01.001', 510, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Gastos de Personal
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.01', 'GASTOS DE PERSONAL', 'Gastos relacionados con el personal', "Id", 'Gasto', 'Deudora', 3, FALSE, TRUE, '3.3.01.001', 511, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.01.001', 'Sueldos y Salarios', 'Sueldos del personal', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, 'NOMINA', TRUE, '3.3.01.001', 5111, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.01.002', 'Horas Extras', 'Pago de horas extras', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, 'NOMINA', TRUE, '3.3.01.001', 5112, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.01.003', 'Aporte Patronal AFP', 'Aporte patronal a AFP (7.10%)', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, 'NOMINA', TRUE, '3.3.01.001', 5113, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.01.004', 'Aporte Patronal SFS', 'Aporte patronal a SFS (7.09%)', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, 'NOMINA', TRUE, '3.3.01.001', 5114, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.01.005', 'Aporte Patronal ARL', 'Aporte patronal a ARL (1.10%-1.40%)', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, 'NOMINA', TRUE, '3.3.01.001', 5115, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.01.006', 'Vacaciones', 'Provisión de vacaciones', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, '3.3.01.001', 5116, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.01.007', 'Regalía Pascual', 'Provisión de regalía pascual', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, '3.3.01.001', 5117, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.01.008', 'Bonificaciones', 'Bonificaciones al personal', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, '3.3.01.001', 5118, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Gastos Administrativos
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.02', 'GASTOS ADMINISTRATIVOS', 'Gastos de administración', "Id", 'Gasto', 'Deudora', 3, FALSE, TRUE, '3.3.01.001', 512, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.02.001', 'Depreciación', 'Gasto por depreciación de activos fijos', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, 'ACTIVOS_FIJOS', TRUE, '3.3.01.001', 5121, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.02.002', 'Alquiler', 'Gasto por alquiler de local', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, '3.3.01.001', 5122, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.02.003', 'Servicios Profesionales', 'Honorarios profesionales', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, '3.3.01.001', 5123, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.02.004', 'Mantenimiento y Reparaciones', 'Gasto por mantenimiento', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, '3.3.01.001', 5124, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.02.005', 'Seguros', 'Gasto por primas de seguro', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, '3.3.01.001', 5125, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.02.006', 'Publicidad y Mercadeo', 'Gasto por publicidad', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, '3.3.01.001', 5126, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.02' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- Nivel 3: Servicios Básicos
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.03', 'SERVICIOS BASICOS', 'Gastos por servicios públicos', "Id", 'Gasto', 'Deudora', 3, FALSE, TRUE, '3.3.01.001', 513, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.03.001', 'Energía Eléctrica', 'Gasto de electricidad', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, '3.3.01.001', 5131, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.03' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.03.002', 'Agua', 'Gasto de agua', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, '3.3.01.001', 5132, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.03' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '5.1.03.003', 'Teléfono e Internet', 'Gasto de telecomunicaciones', "Id", 'Gasto', 'Deudora', 4, TRUE, TRUE, '3.3.01.001', 5133, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '5.1.03' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- =====================================================
-- 6. COSTOS
-- =====================================================

-- Nivel 1: COSTOS
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
VALUES (v_tenant_id, '6', 'COSTOS', 'Costos de servicios prestados', NULL, 'CostosVentas', 'Deudora', 1, FALSE, TRUE, '3.3.01.001', 600, v_user_id);

-- Nivel 2: Costo de Servicios
INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '6.1', 'COSTO DE SERVICIOS', 'Costos directos de servicios médicos', "Id", 'CostosVentas', 'Deudora', 2, FALSE, TRUE, '3.3.01.001', 610, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '6' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '6.1.01', 'MATERIALES Y SUMINISTROS', 'Costo de materiales utilizados', "Id", 'CostosVentas', 'Deudora', 3, FALSE, TRUE, '3.3.01.001', 611, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '6.1' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '6.1.01.001', 'Suministros Médicos Utilizados', 'Costo de suministros médicos consumidos', "Id", 'CostosVentas', 'Deudora', 4, TRUE, TRUE, 'INVENTARIO', TRUE, '3.3.01.001', 6111, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '6.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

INSERT INTO "CuentasContables" ("TenantId", "Codigo", "Nombre", "Descripcion", "CuentaPadreId", "TipoCuenta", "Naturaleza", "Nivel", "PermiteMovimiento", "EsIntegracionAutomatica", "ModuloOrigen", "EsCuentaCierre", "CuentaCierreDestino", "Orden", "CreatorUserId")
SELECT v_tenant_id, '6.1.01.002', 'Medicamentos Utilizados', 'Costo de medicamentos consumidos', "Id", 'CostosVentas', 'Deudora', 4, TRUE, TRUE, 'INVENTARIO', TRUE, '3.3.01.001', 6112, v_user_id
FROM "CuentasContables" WHERE "Codigo" = '6.1.01' AND "TenantId" IS NOT DISTINCT FROM v_tenant_id;

-- =====================================================
-- MENSAJE FINAL
-- =====================================================

RAISE NOTICE '=====================================================';
RAISE NOTICE 'CATALOGO DE CUENTAS CREADO EXITOSAMENTE';
RAISE NOTICE '=====================================================';
RAISE NOTICE 'Cuentas creadas para TenantId: %', COALESCE(v_tenant_id::TEXT, 'NULL (global)');
RAISE NOTICE '';
RAISE NOTICE 'Estructura del catálogo:';
RAISE NOTICE '  1 - ACTIVOS';
RAISE NOTICE '    1.1 - Activo Corriente';
RAISE NOTICE '    1.2 - Activo No Corriente';
RAISE NOTICE '  2 - PASIVOS';
RAISE NOTICE '    2.1 - Pasivo Corriente';
RAISE NOTICE '  3 - PATRIMONIO';
RAISE NOTICE '    3.1 - Capital Social';
RAISE NOTICE '    3.2 - Resultados Acumulados';
RAISE NOTICE '    3.3 - Resultado del Ejercicio';
RAISE NOTICE '  4 - INGRESOS';
RAISE NOTICE '    4.1 - Ingresos Operacionales';
RAISE NOTICE '    4.2 - Otros Ingresos';
RAISE NOTICE '  5 - GASTOS';
RAISE NOTICE '    5.1 - Gastos Operacionales';
RAISE NOTICE '  6 - COSTOS';
RAISE NOTICE '    6.1 - Costo de Servicios';
RAISE NOTICE '=====================================================';

END $$;

-- Verificar cuentas creadas
SELECT
    "Codigo",
    "Nombre",
    "TipoCuenta"::TEXT,
    "Naturaleza"::TEXT,
    "Nivel",
    CASE WHEN "PermiteMovimiento" THEN 'Sí' ELSE 'No' END AS "Movimiento"
FROM "CuentasContables"
WHERE "IsDeleted" = FALSE
ORDER BY "Codigo";
