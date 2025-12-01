-- =============================================
-- CATÁLOGO DE CUENTAS CONTABLES PARA CLÍNICA MÉDICA
-- República Dominicana - Basado en NIIF/DGII
-- =============================================

-- Limpiar tablas si existen datos
-- DELETE FROM DetallesAsiento;
-- DELETE FROM AsientosContables;
-- DELETE FROM SaldosCuenta;
-- DELETE FROM CuentasContables;

-- =============================================
-- 1. ACTIVOS
-- =============================================

-- Nivel 1: Mayor
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
VALUES ('1', 'ACTIVOS', 'Bienes y derechos de la empresa', 1, 1, 1, 0, 0, 1, 1, GETDATE());

-- Nivel 2: SubMayor
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1', 'ACTIVO CORRIENTE', 'Activos de corto plazo', Id, 1, 1, 2, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.2', 'ACTIVO NO CORRIENTE', 'Activos de largo plazo', Id, 1, 1, 2, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1';

-- Nivel 3: Auxiliar - Efectivo y Equivalentes
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.01', 'EFECTIVO Y EQUIVALENTES', 'Caja y bancos', Id, 1, 1, 3, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1';

-- Nivel 4: Detalle - Cuentas de movimiento
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, IsActive, TenantId, CreationTime)
SELECT '1.1.01.001', 'Caja General', 'Efectivo en caja principal', Id, 1, 1, 4, 1, 1, 'CITAS', 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.01.002', 'Caja Chica', 'Fondo para gastos menores', Id, 1, 1, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, IsActive, TenantId, CreationTime)
SELECT '1.1.01.003', 'Bancos', 'Cuentas bancarias', Id, 1, 1, 4, 1, 1, 'PAGOS_SEGURO', 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.01';

-- Cuentas por Cobrar
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.02', 'CUENTAS POR COBRAR', 'Derechos de cobro', Id, 1, 1, 3, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.02.001', 'CxC Pacientes', 'Cuentas por cobrar a pacientes', Id, 1, 1, 4, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, IsActive, TenantId, CreationTime)
SELECT '1.1.02.002', 'CxC Seguros Médicos', 'Cuentas por cobrar a aseguradoras', Id, 1, 1, 4, 1, 1, 'AUTORIZACIONES', 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.02.003', 'CxC ARS', 'Cuentas por cobrar a ARS', Id, 1, 1, 4, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.02.004', 'CxC Riesgos Laborales', 'Cuentas por cobrar ARL', Id, 1, 1, 4, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.02.005', 'Provisión Cuentas Incobrables', 'Provisión para incobrables', Id, 1, 2, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.02';

-- Inventarios
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.03', 'INVENTARIOS', 'Existencias', Id, 1, 1, 3, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, IsActive, TenantId, CreationTime)
SELECT '1.1.03.001', 'Suministros Médicos', 'Inventario de suministros', Id, 1, 1, 4, 1, 1, 'INVENTARIO', 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.03';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.03.002', 'Medicamentos', 'Inventario de medicamentos', Id, 1, 1, 4, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.03';

-- Pagos Anticipados
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.04', 'PAGOS ANTICIPADOS', 'Gastos pagados por anticipado', Id, 1, 1, 3, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.04.001', 'Seguros Pagados por Anticipado', 'Pólizas de seguro prepagadas', Id, 1, 1, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.04';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.1.04.002', 'Alquileres Pagados por Anticipado', 'Alquileres prepagados', Id, 1, 1, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.1.04';

-- Activo No Corriente - Propiedad, Planta y Equipo
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.2.01', 'PROPIEDAD, PLANTA Y EQUIPO', 'Activos fijos', Id, 1, 1, 3, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.2.01.001', 'Terrenos', 'Terrenos propiedad de la empresa', Id, 1, 1, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.2.01.002', 'Edificios', 'Edificaciones', Id, 1, 1, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, IsActive, TenantId, CreationTime)
SELECT '1.2.01.003', 'Equipos Médicos', 'Equipos para servicios médicos', Id, 1, 1, 4, 1, 1, 'ACTIVOS_FIJOS', 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.2.01.004', 'Mobiliario y Equipo de Oficina', 'Muebles y equipos de oficina', Id, 1, 1, 4, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.2.01.005', 'Equipos de Computación', 'Computadoras y equipos IT', Id, 1, 1, 4, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.2.01.006', 'Vehículos', 'Vehículos de la empresa', Id, 1, 1, 4, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2.01';

-- Depreciación Acumulada
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.2.02', 'DEPRECIACIÓN ACUMULADA', 'Depreciación de activos fijos', Id, 1, 2, 3, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.2.02.001', 'Dep. Acum. Edificios', 'Depreciación acumulada edificios', Id, 1, 2, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, IsActive, TenantId, CreationTime)
SELECT '1.2.02.002', 'Dep. Acum. Equipos Médicos', 'Depreciación acumulada equipos médicos', Id, 1, 2, 4, 1, 1, 'ACTIVOS_FIJOS', 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.2.02.003', 'Dep. Acum. Mobiliario', 'Depreciación acumulada mobiliario', Id, 1, 2, 4, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '1.2.02.004', 'Dep. Acum. Equipos Computación', 'Depreciación acumulada computación', Id, 1, 2, 4, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '1.2.02';

-- =============================================
-- 2. PASIVOS
-- =============================================

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
VALUES ('2', 'PASIVOS', 'Obligaciones de la empresa', 2, 2, 1, 0, 0, 1, 1, GETDATE());

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '2.1', 'PASIVO CORRIENTE', 'Obligaciones de corto plazo', Id, 2, 2, 2, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2';

-- Cuentas por Pagar
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '2.1.01', 'CUENTAS POR PAGAR', 'Deudas con proveedores y acreedores', Id, 2, 2, 3, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '2.1.01.001', 'CxP Proveedores', 'Cuentas por pagar a proveedores', Id, 2, 2, 4, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '2.1.01.002', 'CxP Servicios', 'Cuentas por pagar por servicios', Id, 2, 2, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.01';

-- Obligaciones Laborales
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '2.1.02', 'OBLIGACIONES LABORALES', 'Deudas con empleados y seguridad social', Id, 2, 2, 3, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, IsActive, TenantId, CreationTime)
SELECT '2.1.02.001', 'Sueldos por Pagar', 'Sueldos pendientes de pago', Id, 2, 2, 4, 1, 1, 'NOMINA', 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, IsActive, TenantId, CreationTime)
SELECT '2.1.02.002', 'AFP por Pagar', 'Aportes AFP por pagar', Id, 2, 2, 4, 1, 1, 'NOMINA', 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, IsActive, TenantId, CreationTime)
SELECT '2.1.02.003', 'SFS por Pagar', 'Aportes SFS por pagar', Id, 2, 2, 4, 1, 1, 'NOMINA', 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, IsActive, TenantId, CreationTime)
SELECT '2.1.02.004', 'ARL por Pagar', 'Aportes ARL por pagar', Id, 2, 2, 4, 1, 1, 'NOMINA', 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, IsActive, TenantId, CreationTime)
SELECT '2.1.02.005', 'ISR Retenido por Pagar', 'ISR retenido a empleados', Id, 2, 2, 4, 1, 1, 'NOMINA', 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '2.1.02.006', 'Prestaciones Laborales por Pagar', 'Prestaciones pendientes', Id, 2, 2, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '2.1.02.007', 'Vacaciones por Pagar', 'Provisión de vacaciones', Id, 2, 2, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.02';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '2.1.02.008', 'Regalía Pascual por Pagar', 'Provisión regalía pascual', Id, 2, 2, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.02';

-- Impuestos por Pagar
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '2.1.03', 'IMPUESTOS POR PAGAR', 'Obligaciones tributarias', Id, 2, 2, 3, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '2.1.03.001', 'ITBIS por Pagar', 'Impuesto al valor agregado', Id, 2, 2, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.03';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '2.1.03.002', 'ISR Corporativo por Pagar', 'Impuesto sobre la renta empresa', Id, 2, 2, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '2.1.03';

-- =============================================
-- 3. PATRIMONIO
-- =============================================

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
VALUES ('3', 'PATRIMONIO', 'Capital y resultados', 3, 2, 1, 0, 0, 1, 1, GETDATE());

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '3.1', 'CAPITAL', 'Aportes de socios', Id, 3, 2, 2, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '3';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '3.1.01', 'CAPITAL SOCIAL', 'Capital suscrito y pagado', Id, 3, 2, 3, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '3.1';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '3.1.01.001', 'Capital Social', 'Capital social autorizado', Id, 3, 2, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '3.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '3.1.01.002', 'Reserva Legal', 'Reserva legal obligatoria', Id, 3, 2, 4, 1, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '3.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, IsActive, TenantId, CreationTime)
SELECT '3.2', 'RESULTADOS', 'Resultados acumulados', Id, 3, 2, 2, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '3';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '3.2.01.001', 'Utilidades Retenidas', 'Utilidades de ejercicios anteriores', Id, 3, 2, 4, 1, 0, 0, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '3.2';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '3.2.01.002', 'Resultado del Ejercicio', 'Utilidad o pérdida del período', Id, 3, 2, 4, 1, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '3.2';

-- =============================================
-- 4. INGRESOS
-- =============================================

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, CuentaCierreDestino, IsActive, TenantId, CreationTime)
VALUES ('4', 'INGRESOS', 'Ingresos operacionales y no operacionales', 4, 2, 1, 0, 0, 1, '3.2.01.002', 1, 1, GETDATE());

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '4.1', 'INGRESOS OPERACIONALES', 'Ingresos por actividad principal', Id, 4, 2, 2, 0, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '4';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '4.1.01', 'SERVICIOS MÉDICOS', 'Ingresos por servicios de salud', Id, 4, 2, 3, 0, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '4.1';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '4.1.01.001', 'Ingresos por Consultas', 'Ingresos por consultas médicas', Id, 4, 2, 4, 1, 1, 'CITAS', 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '4.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '4.1.01.002', 'Ingresos por Terapias', 'Ingresos por terapias físicas', Id, 4, 2, 4, 1, 1, 'AUTORIZACIONES', 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '4.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '4.1.01.003', 'Ingresos por Evaluaciones', 'Ingresos por evaluaciones médicas', Id, 4, 2, 4, 1, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '4.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '4.1.01.004', 'Ingresos por Riesgo Laboral', 'Ingresos por servicios ARL', Id, 4, 2, 4, 1, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '4.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '4.1.02', 'OTROS INGRESOS', 'Otros ingresos operacionales', Id, 4, 2, 3, 0, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '4.1';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '4.1.02.001', 'Otros Ingresos Operacionales', 'Otros ingresos de la operación', Id, 4, 2, 4, 1, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '4.1.02';

-- =============================================
-- 5. GASTOS
-- =============================================

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, CuentaCierreDestino, IsActive, TenantId, CreationTime)
VALUES ('5', 'GASTOS', 'Gastos operacionales y no operacionales', 5, 1, 1, 0, 0, 1, '3.2.01.002', 1, 1, GETDATE());

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.1', 'GASTOS DE PERSONAL', 'Gastos relacionados con empleados', Id, 5, 1, 2, 0, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.1.01', 'SUELDOS Y BENEFICIOS', 'Sueldos y beneficios laborales', Id, 5, 1, 3, 0, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.1';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.1.01.001', 'Sueldos y Salarios', 'Sueldos de empleados', Id, 5, 1, 4, 1, 1, 'NOMINA', 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.1.01.002', 'Horas Extras', 'Pago de horas extras', Id, 5, 1, 4, 1, 1, 'NOMINA', 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.1.01.003', 'Bonificaciones', 'Bonificaciones a empleados', Id, 5, 1, 4, 1, 1, 'NOMINA', 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.1.01.004', 'Vacaciones', 'Gasto de vacaciones', Id, 5, 1, 4, 1, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.1.01.005', 'Regalía Pascual', 'Gasto de regalía pascual', Id, 5, 1, 4, 1, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.1.01.006', 'Aporte Patronal AFP', 'Aporte patronal a AFP', Id, 5, 1, 4, 1, 1, 'NOMINA', 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.1.01.007', 'Aporte Patronal SFS', 'Aporte patronal a SFS', Id, 5, 1, 4, 1, 1, 'NOMINA', 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.1.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.1.01.008', 'Aporte Patronal ARL', 'Aporte patronal a ARL', Id, 5, 1, 4, 1, 1, 'NOMINA', 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.1.01';

-- Gastos Operacionales
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.2', 'GASTOS OPERACIONALES', 'Gastos de operación', Id, 5, 1, 2, 0, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.2.01', 'GASTOS GENERALES', 'Gastos generales de operación', Id, 5, 1, 3, 0, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.2';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.2.01.001', 'Suministros Médicos Consumidos', 'Gasto de suministros médicos', Id, 5, 1, 4, 1, 1, 'INVENTARIO', 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, ModuloOrigen, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.2.01.002', 'Depreciación Equipo Médico', 'Gasto depreciación equipos médicos', Id, 5, 1, 4, 1, 1, 'ACTIVOS_FIJOS', 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.2.01.003', 'Depreciación Mobiliario', 'Gasto depreciación mobiliario', Id, 5, 1, 4, 1, 1, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.2.01.004', 'Servicios Públicos', 'Agua, luz, teléfono, internet', Id, 5, 1, 4, 1, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.2.01.005', 'Alquileres', 'Gasto de alquiler de local', Id, 5, 1, 4, 1, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.2.01.006', 'Mantenimiento y Reparaciones', 'Gastos de mantenimiento', Id, 5, 1, 4, 1, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.2.01.007', 'Seguros', 'Gasto de seguros', Id, 5, 1, 4, 1, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.2.01';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.2.01.008', 'Gastos de Oficina', 'Materiales y útiles de oficina', Id, 5, 1, 4, 1, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.2.01';

-- Gastos Financieros
INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.3', 'GASTOS FINANCIEROS', 'Gastos por intereses y comisiones', Id, 5, 1, 2, 0, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '5.3.01.001', 'Intereses y Comisiones Bancarias', 'Gastos financieros bancarios', Id, 5, 1, 4, 1, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '5.3';

-- =============================================
-- 6. COSTOS
-- =============================================

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, CuentaCierreDestino, IsActive, TenantId, CreationTime)
VALUES ('6', 'COSTOS', 'Costos de servicios prestados', 6, 1, 1, 0, 0, 1, '3.2.01.002', 1, 1, GETDATE());

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '6.1', 'COSTO DE SERVICIOS', 'Costos directos de servicios', Id, 6, 1, 2, 0, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '6';

INSERT INTO CuentasContables (Codigo, Nombre, Descripcion, CuentaPadreId, TipoCuenta, Naturaleza, Nivel, PermiteMovimiento, EsIntegracionAutomatica, EsCuentaCierre, IsActive, TenantId, CreationTime)
SELECT '6.1.01.001', 'Costo Servicios Prestados', 'Costo directo de servicios médicos', Id, 6, 1, 4, 1, 0, 1, 1, 1, GETDATE()
FROM CuentasContables WHERE Codigo = '6.1';

-- =============================================
-- ACTUALIZAR CuentaPadreId usando subqueries
-- =============================================

-- Actualizar referencias de cuenta padre
UPDATE cc SET cc.CuentaPadreId = padre.Id
FROM CuentasContables cc
INNER JOIN CuentasContables padre ON
    (cc.Codigo LIKE padre.Codigo + '.%' AND LEN(cc.Codigo) = LEN(padre.Codigo) + 3)
WHERE cc.CuentaPadreId IS NULL AND cc.Nivel > 1;

PRINT 'Catálogo de cuentas contables insertado exitosamente';
PRINT 'Total de cuentas creadas: ' + CAST((SELECT COUNT(*) FROM CuentasContables) AS VARCHAR(10));
