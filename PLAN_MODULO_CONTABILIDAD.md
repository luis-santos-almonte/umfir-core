# Plan de Implementación - Módulo de Contabilidad Integral

## 1. Resumen Ejecutivo

Este documento presenta el plan de implementación para un módulo de contabilidad completo para UMFIR, un sistema de gestión de clínica médica (centro de rehabilitación física). El módulo permitirá:

- Catálogo de cuentas contables adaptado a clínicas médicas (República Dominicana)
- Generación automática de asientos contables desde otros módulos
- Libro diario, mayor y balance de comprobación
- Cierre contable mensual y anual
- Reportes financieros (Estado de Resultados, Balance General)
- Cumplimiento con normativas fiscales dominicanas (DGII)

---

## 2. Análisis del Estado Actual

### 2.1 Entidades Existentes (Parcialmente Implementadas)

| Archivo | Estado | Observaciones |
|---------|--------|---------------|
| `AsientoContable.cs` | ✅ Básico | Falta: IsActive, auditoría completa |
| `CuentaContable.cs` | ✅ Básico | Falta: SaldoInicial, campos de cierre |
| `DetalleAsiento.cs` | ✅ Básico | Falta: using, namespace, TenantId |
| `ContabilidadAppService.cs` | ⚠️ Incompleto | Solo 2 métodos, falta constructor, inyección |

### 2.2 Módulos que Generarán Movimientos Contables

| Módulo | Entidad Principal | Evento Contable |
|--------|------------------|-----------------|
| **Citas** | `Cita.cs` | Pago en efectivo → Caja/Banco + Ingreso |
| **Autorizaciones** | `AutorizacionMedica.cs` | Autorización → CxC Seguros + Ingreso |
| **Pagos Seguros** | `PagoSeguro.cs` | Cobro seguro → Banco + CxC Seguros |
| **Nómina** | `ResumenesNomina.cs` | Cierre nómina → Gastos + Pasivos |
| **Inventario** | `MovimientosMateriales.cs` | Compra → Inventario + CxP/Banco |
| **Activos Fijos** | `ActivosFijos.cs` | Alta → Activo + CxP/Banco |
| **Depreciación** | `ActivosFijos.cs` | Mensual → Gasto + Depreciación Acum |

---

## 3. Catálogo de Cuentas Propuesto

Basado en las Normas Internacionales de Contabilidad (NIIF) y adaptado para clínicas médicas en RD:

```
1. ACTIVOS
├── 1.1 ACTIVO CORRIENTE
│   ├── 1.1.01 EFECTIVO Y EQUIVALENTES
│   │   ├── 1.1.01.001 Caja General
│   │   ├── 1.1.01.002 Caja Chica
│   │   └── 1.1.01.003 Bancos
│   ├── 1.1.02 CUENTAS POR COBRAR
│   │   ├── 1.1.02.001 CxC Pacientes
│   │   ├── 1.1.02.002 CxC Seguros Médicos
│   │   ├── 1.1.02.003 CxC ARS (Administradoras Riesgos Salud)
│   │   └── 1.1.02.004 CxC Riesgos Laborales (ARL)
│   ├── 1.1.03 INVENTARIOS
│   │   ├── 1.1.03.001 Suministros Médicos
│   │   └── 1.1.03.002 Medicamentos
│   └── 1.1.04 PAGOS ANTICIPADOS
│       └── 1.1.04.001 Seguros Pagados por Anticipado
│
├── 1.2 ACTIVO NO CORRIENTE
│   ├── 1.2.01 PROPIEDAD, PLANTA Y EQUIPO
│   │   ├── 1.2.01.001 Terrenos
│   │   ├── 1.2.01.002 Edificios
│   │   ├── 1.2.01.003 Equipos Médicos
│   │   ├── 1.2.01.004 Mobiliario y Equipo de Oficina
│   │   └── 1.2.01.005 Equipos de Computación
│   └── 1.2.02 DEPRECIACIÓN ACUMULADA
│       ├── 1.2.02.001 Dep. Acum. Edificios
│       ├── 1.2.02.002 Dep. Acum. Equipos Médicos
│       ├── 1.2.02.003 Dep. Acum. Mobiliario
│       └── 1.2.02.004 Dep. Acum. Equipos Computación

2. PASIVOS
├── 2.1 PASIVO CORRIENTE
│   ├── 2.1.01 CUENTAS POR PAGAR
│   │   ├── 2.1.01.001 CxP Proveedores
│   │   └── 2.1.01.002 CxP Servicios
│   ├── 2.1.02 OBLIGACIONES LABORALES
│   │   ├── 2.1.02.001 Sueldos por Pagar
│   │   ├── 2.1.02.002 AFP por Pagar
│   │   ├── 2.1.02.003 SFS por Pagar
│   │   ├── 2.1.02.004 ARL por Pagar
│   │   ├── 2.1.02.005 ISR Retenido por Pagar
│   │   └── 2.1.02.006 Prestaciones Laborales por Pagar
│   └── 2.1.03 IMPUESTOS POR PAGAR
│       ├── 2.1.03.001 ITBIS por Pagar
│       └── 2.1.03.002 ISR Corporativo por Pagar

3. PATRIMONIO
├── 3.1 CAPITAL
│   ├── 3.1.01.001 Capital Social
│   └── 3.1.01.002 Reserva Legal
└── 3.2 RESULTADOS
    ├── 3.2.01.001 Utilidades Retenidas
    └── 3.2.01.002 Resultado del Ejercicio

4. INGRESOS
├── 4.1 INGRESOS OPERACIONALES
│   ├── 4.1.01 SERVICIOS MÉDICOS
│   │   ├── 4.1.01.001 Ingresos por Consultas
│   │   ├── 4.1.01.002 Ingresos por Terapias
│   │   ├── 4.1.01.003 Ingresos por Evaluaciones
│   │   └── 4.1.01.004 Ingresos por Riesgo Laboral
│   └── 4.1.02 OTROS INGRESOS
│       └── 4.1.02.001 Otros Ingresos Operacionales

5. GASTOS
├── 5.1 GASTOS DE PERSONAL
│   ├── 5.1.01.001 Sueldos y Salarios
│   ├── 5.1.01.002 Horas Extras
│   ├── 5.1.01.003 Bonificaciones
│   ├── 5.1.01.004 Vacaciones
│   ├── 5.1.01.005 Regalía Pascual
│   ├── 5.1.01.006 Aporte Patronal AFP
│   ├── 5.1.01.007 Aporte Patronal SFS
│   └── 5.1.01.008 Aporte Patronal ARL
├── 5.2 GASTOS OPERACIONALES
│   ├── 5.2.01.001 Suministros Médicos Consumidos
│   ├── 5.2.01.002 Depreciación Equipo Médico
│   ├── 5.2.01.003 Depreciación Mobiliario
│   ├── 5.2.01.004 Servicios Públicos
│   └── 5.2.01.005 Alquileres
└── 5.3 GASTOS FINANCIEROS
    └── 5.3.01.001 Intereses y Comisiones Bancarias

6. COSTOS
└── 6.1 COSTO DE SERVICIOS
    └── 6.1.01.001 Costo Servicios Prestados
```

---

## 4. Arquitectura de la Solución

### 4.1 Capa Core (UMFIR.Core)

**Nuevas Entidades:**
```
Entidades/ContabilidadNs/
├── AsientoContable.cs          (Actualizar)
├── DetalleAsiento.cs           (Actualizar)
├── CuentaContable.cs           (Actualizar)
├── PeriodoContable.cs          (Nuevo)
├── CierreContable.cs           (Nuevo)
├── ConfiguracionContable.cs    (Nuevo)
├── CentroCosto.cs              (Nuevo)
├── SaldoCuenta.cs              (Nuevo)
└── TipoAsiento.cs              (Nuevo - Enum extendido)
```

**Nuevos Domain Managers:**
```
├── IContabilidadManager.cs
└── ContabilidadManager.cs
```

### 4.2 Capa Application (UMFIR.Application)

**Estructura:**
```
Entidades/ContabilidadNs/
├── ContabilidadAppService.cs           (Actualizar - CRUD completo)
├── AsientoContableAppService.cs        (Nuevo)
├── CuentaContableAppService.cs         (Nuevo)
├── CierreContableAppService.cs         (Nuevo)
├── ReporteContableAppService.cs        (Nuevo)
├── IContabilidadAppService.cs          (Nuevo)
├── IAsientoContableAppService.cs       (Nuevo)
├── ICuentaContableAppService.cs        (Nuevo)
├── ICierreContableAppService.cs        (Nuevo)
├── IReporteContableAppService.cs       (Nuevo)
└── Dto/
    ├── AsientoContableDto.cs
    ├── CreateAsientoContableDto.cs
    ├── DetalleAsientoDto.cs
    ├── CuentaContableDto.cs
    ├── CreateCuentaContableDto.cs
    ├── PeriodoContableDto.cs
    ├── CierreContableDto.cs
    ├── LibroDiarioDto.cs
    ├── LibroMayorDto.cs
    ├── BalanceComprobacionDto.cs
    ├── EstadoResultadosDto.cs
    ├── BalanceGeneralDto.cs
    ├── ContabilidadMapProfile.cs
    └── PagedContabilidadRequestDto.cs
```

**Servicios de Integración (Nuevos archivos):**
```
Services/
├── IContabilidadIntegracionService.cs
└── ContabilidadIntegracionService.cs
```

### 4.3 Capa EntityFrameworkCore

**Actualizaciones:**
- `UMFIRDbContext.cs` - Agregar DbSets de contabilidad
- Nueva migración para tablas contables

### 4.4 Capa Web.Core

**Controladores adicionales (si se requiere REST puro):**
```
Controllers/
└── ContabilidadController.cs
```

---

## 5. Flujos de Integración Contable

### 5.1 Citas - Pago en Efectivo

```mermaid
sequenceDiagram
    participant C as CitaAppService
    participant CI as ContabilidadIntegracion
    participant A as AsientoContable

    C->>C: CerrarCita(citaId, metodoPago)
    C->>CI: ContabilizarPagoCita(citaId, monto, metodoPago)
    CI->>A: Crear Asiento
    Note over A: D: Caja/Banco<br/>C: Ingreso Consultas
    A-->>CI: AsientoId
    CI->>C: Actualizar NumMovContab en Cita
```

**Asiento Generado:**
| Cuenta | Descripción | Débito | Crédito |
|--------|-------------|--------|---------|
| 1.1.01.001 | Caja General | $X | - |
| 4.1.01.001 | Ingresos por Consultas | - | $X |

### 5.2 Autorizaciones Médicas (Seguros)

```mermaid
sequenceDiagram
    participant AM as AutorizacionMedicaAppService
    participant CI as ContabilidadIntegracion
    participant A as AsientoContable

    AM->>AM: AutorizarServicio(autorizacionId)
    AM->>CI: ContabilizarAutorizacionSeguro(id, seguroId, monto)
    CI->>A: Crear Asiento
    Note over A: D: CxC Seguros<br/>C: Ingreso Terapias
```

**Asiento Generado:**
| Cuenta | Descripción | Débito | Crédito |
|--------|-------------|--------|---------|
| 1.1.02.002 | CxC Seguros Médicos | $X | - |
| 4.1.01.002 | Ingresos por Terapias | - | $X |

### 5.3 Cobro de Seguros (PagoSeguro)

```mermaid
sequenceDiagram
    participant PS as PagoSeguroAppService
    participant CI as ContabilidadIntegracion
    participant A as AsientoContable

    PS->>PS: RegistrarPago(pagoId)
    PS->>CI: ContabilizarCobroSeguro(pagoId, monto)
    CI->>A: Crear Asiento
    Note over A: D: Banco<br/>C: CxC Seguros
```

**Asiento Generado:**
| Cuenta | Descripción | Débito | Crédito |
|--------|-------------|--------|---------|
| 1.1.01.003 | Bancos | $X | - |
| 1.1.02.002 | CxC Seguros Médicos | - | $X |

### 5.4 Nómina (Cierre de Período)

```mermaid
sequenceDiagram
    participant N as ResumenNominaAppService
    participant CI as ContabilidadIntegracion
    participant A as AsientoContable

    N->>N: CerrarNomina(periodo)
    N->>CI: ContabilizarNomina(resumenId, totales)
    CI->>A: Crear Asiento Compuesto
```

**Asiento Generado:**
| Cuenta | Descripción | Débito | Crédito |
|--------|-------------|--------|---------|
| 5.1.01.001 | Sueldos y Salarios | $XXX | - |
| 5.1.01.006 | Aporte Patronal AFP | $XX | - |
| 5.1.01.007 | Aporte Patronal SFS | $XX | - |
| 5.1.01.008 | Aporte Patronal ARL | $XX | - |
| 2.1.02.001 | Sueldos por Pagar | - | $XXX |
| 2.1.02.002 | AFP por Pagar | - | $XX |
| 2.1.02.003 | SFS por Pagar | - | $XX |
| 2.1.02.004 | ARL por Pagar | - | $XX |
| 2.1.02.005 | ISR Retenido por Pagar | - | $XX |

### 5.5 Inventario (Compras)

**Asiento Generado:**
| Cuenta | Descripción | Débito | Crédito |
|--------|-------------|--------|---------|
| 1.1.03.001 | Suministros Médicos | $X | - |
| 2.1.01.001 | CxP Proveedores | - | $X |

### 5.6 Activos Fijos (Alta)

**Asiento Generado:**
| Cuenta | Descripción | Débito | Crédito |
|--------|-------------|--------|---------|
| 1.2.01.003 | Equipos Médicos | $X | - |
| 2.1.01.001 | CxP Proveedores | - | $X |

### 5.7 Depreciación (Mensual)

**Asiento Generado:**
| Cuenta | Descripción | Débito | Crédito |
|--------|-------------|--------|---------|
| 5.2.01.002 | Depreciación Equipo Médico | $X | - |
| 1.2.02.002 | Dep. Acum. Equipos Médicos | - | $X |

---

## 6. Proceso de Cierre Contable

### 6.1 Cierre Mensual
1. Validar que todos los asientos estén cuadrados
2. Verificar que no hay asientos en borrador
3. Calcular saldos de todas las cuentas
4. Generar Balance de Comprobación
5. Marcar período como cerrado

### 6.2 Cierre Anual
1. Ejecutar todos los cierres mensuales pendientes
2. Calcular depreciación anual
3. Calcular resultado del ejercicio
4. Trasladar resultado a Utilidades Retenidas
5. Cerrar cuentas de resultados (Ingresos y Gastos)
6. Generar Estados Financieros finales
7. Crear asiento de apertura del nuevo año

---

## 7. Reportes a Implementar

### 7.1 Reportes Operativos
- **Libro Diario**: Listado cronológico de asientos
- **Libro Mayor**: Movimientos por cuenta
- **Balance de Comprobación**: Sumas y saldos

### 7.2 Estados Financieros
- **Estado de Resultados**: Ingresos - Gastos = Utilidad
- **Balance General**: Activos = Pasivos + Patrimonio

### 7.3 Reportes de Gestión
- **Análisis de Ingresos por Tipo de Servicio**
- **Análisis de CxC por Seguro**
- **Comparativo Mensual/Anual**

---

## 8. Estructura Frontend (Angular)

```
src/app/contabilidad/
├── contabilidad.module.ts
├── contabilidad-routing.module.ts
├── cuenta-contable/
│   ├── cuenta-contable.component.ts
│   ├── cuenta-contable.component.html
│   ├── create-cuenta-dialog/
│   └── edit-cuenta-dialog/
├── asiento-contable/
│   ├── asiento-contable.component.ts
│   ├── asiento-contable.component.html
│   ├── create-asiento/
│   │   ├── create-asiento.component.ts
│   │   └── create-asiento.component.html
│   └── view-asiento/
├── libro-diario/
├── libro-mayor/
├── balance-comprobacion/
├── cierre-contable/
│   ├── cierre-mensual/
│   └── cierre-anual/
├── reportes/
│   ├── estado-resultados/
│   └── balance-general/
└── shared/
    └── contabilidad.service.ts
```

---

## 9. Permisos y Seguridad

**Nuevos permisos en `PermissionNames.cs`:**
```csharp
public const string Pages_Contabilidad = "Pages.Contabilidad";
public const string Pages_Contabilidad_CuentasContables = "Pages.Contabilidad.CuentasContables";
public const string Pages_Contabilidad_Asientos = "Pages.Contabilidad.Asientos";
public const string Pages_Contabilidad_Asientos_Crear = "Pages.Contabilidad.Asientos.Crear";
public const string Pages_Contabilidad_Asientos_Aprobar = "Pages.Contabilidad.Asientos.Aprobar";
public const string Pages_Contabilidad_Asientos_Anular = "Pages.Contabilidad.Asientos.Anular";
public const string Pages_Contabilidad_Cierre = "Pages.Contabilidad.Cierre";
public const string Pages_Contabilidad_Cierre_Mensual = "Pages.Contabilidad.Cierre.Mensual";
public const string Pages_Contabilidad_Cierre_Anual = "Pages.Contabilidad.Cierre.Anual";
public const string Pages_Contabilidad_Reportes = "Pages.Contabilidad.Reportes";
```

---

## 10. Plan de Ejecución por Fases

### FASE 1: Core Backend (Entidades y Repositorios)
1. Actualizar `AsientoContable.cs` con campos faltantes
2. Actualizar `DetalleAsiento.cs` con namespace y usings
3. Actualizar `CuentaContable.cs` con campos adicionales
4. Crear `PeriodoContable.cs`
5. Crear `CierreContable.cs`
6. Crear `ConfiguracionContable.cs`
7. Crear `CentroCosto.cs`
8. Crear `SaldoCuenta.cs`
9. Actualizar `UMFIRDbContext.cs` con DbSets
10. Crear migración de base de datos

### FASE 2: Application Services Backend
1. Crear DTOs de contabilidad
2. Crear `ContabilidadMapProfile.cs`
3. Crear interfaces de servicios
4. Implementar `CuentaContableAppService.cs`
5. Implementar `AsientoContableAppService.cs`
6. Implementar `CierreContableAppService.cs`
7. Implementar `ReporteContableAppService.cs`
8. Crear `ContabilidadIntegracionService.cs`

### FASE 3: Integración con Módulos Existentes
1. Modificar `CitaAppService.cs` para integrar contabilidad
2. Modificar `AutorizacionMedicaAppService.cs` para integrar contabilidad
3. Modificar `PagoSeguroAppService.cs` (si existe) para integrar contabilidad
4. Modificar `ResumenNominaAppService.cs` para integrar contabilidad
5. Modificar `MovimientoMaterialAppService.cs` para integrar contabilidad
6. Modificar `ActivoFijoAppService.cs` para integrar contabilidad

### FASE 4: Catálogo de Cuentas y Seed Data
1. Crear script SQL de catálogo de cuentas
2. Crear seed de configuración contable
3. Ejecutar migración con datos iniciales

### FASE 5: Frontend Angular
1. Crear módulo `contabilidad.module.ts`
2. Crear componentes de Catálogo de Cuentas
3. Crear componentes de Asientos Contables
4. Crear componentes de Libros (Diario, Mayor)
5. Crear componentes de Cierre Contable
6. Crear componentes de Reportes

### FASE 6: Testing y Documentación
1. Crear pruebas unitarias
2. Crear manual técnico completo

---

## 11. Consideraciones Técnicas

### 11.1 Validaciones Críticas
- Un asiento SIEMPRE debe estar cuadrado (Débito = Crédito)
- No se pueden modificar asientos aprobados/contabilizados
- No se pueden crear asientos en períodos cerrados
- Las cuentas que no permiten movimiento no pueden usarse en asientos

### 11.2 Performance
- Índices en `AsientoContable`: FechaAsiento, OrigenModulo, Estado
- Índices en `CuentaContable`: Codigo, TipoCuenta
- Índices en `DetalleAsiento`: AsientoContableId, CuentaContableId

### 11.3 Auditoría
- Todas las entidades usan `FullAuditedEntity` de ABP
- Log de cambios en asientos contables
- Trazabilidad completa de modificaciones

---

## 12. Archivos a Crear/Modificar

### Backend (38 archivos)
**Crear nuevos:**
- 8 archivos de entidades en Core
- 15 archivos de DTOs en Application
- 5 archivos de interfaces de servicios
- 5 archivos de implementación de servicios
- 1 archivo de MapProfile
- 1 archivo de migración
- 1 archivo de seed data
- 2 archivos de permisos

**Modificar existentes:**
- `UMFIRDbContext.cs`
- `CitaAppService.cs`
- `AutorizacionMedicaAppService.cs`
- `ResumenNominaAppService.cs`
- `MovimientoMaterialAppService.cs`
- `ActivoFijoAppService.cs`
- `PermissionNames.cs`
- `UMFIRAuthorizationProvider.cs`

### Frontend (25+ archivos)
- 1 módulo principal
- 1 módulo de routing
- ~20 componentes (con templates HTML)
- 2 servicios
- 1 archivo de modelos/interfaces

---

## 13. Riesgos y Mitigaciones

| Riesgo | Probabilidad | Impacto | Mitigación |
|--------|-------------|---------|------------|
| Asientos descuadrados | Media | Alto | Validación antes de guardar |
| Integración rompe flujos existentes | Media | Alto | Uso de eventos, no modificar lógica actual |
| Performance en reportes | Media | Medio | Índices, cache, paginación |
| Migración de datos existentes | Baja | Medio | Script de ajuste inicial |

---

## 14. Dependencias Externas

- **FastReport**: Para generación de reportes PDF
- **NPOI**: Para exportación a Excel
- **AutoMapper**: Para mapeo de DTOs (ya incluido)

---

## 15. Cumplimiento Legal (República Dominicana)

- Catálogo de cuentas compatible con DGII
- Soporte para ITBIS (18%)
- Retención ISR según tabla vigente
- Estructura para 606, 607, 608 (reportes fiscales)
- Formato de NCF (Número de Comprobante Fiscal)

---

## Aprobación

**¿Desea proceder con la implementación según este plan?**

Al aprobar, se comenzará con la Fase 1 (Core Backend) y se avanzará secuencialmente hasta completar todas las fases.
