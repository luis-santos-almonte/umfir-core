# Manual Técnico - Módulo de Contabilidad UMFIR

## Índice

1. [Introducción](#1-introducción)
2. [Arquitectura del Sistema](#2-arquitectura-del-sistema)
3. [Entidades del Dominio](#3-entidades-del-dominio)
4. [Capa de Aplicación](#4-capa-de-aplicación)
5. [Integración con Módulos Existentes](#5-integración-con-módulos-existentes)
6. [Frontend Angular](#6-frontend-angular)
7. [Base de Datos](#7-base-de-datos)
8. [Configuración e Instalación](#8-configuración-e-instalación)
9. [Guía de Uso](#9-guía-de-uso)
10. [Consideraciones Legales](#10-consideraciones-legales)
11. [Mantenimiento y Extensibilidad](#11-mantenimiento-y-extensibilidad)

---

## 1. Introducción

### 1.1 Propósito

El módulo de contabilidad de UMFIR proporciona una solución integral para la gestión contable de clínicas médicas en República Dominicana. Implementa un sistema de partida doble conforme a las Normas Internacionales de Información Financiera (NIIF) y los requisitos de la Dirección General de Impuestos Internos (DGII).

### 1.2 Alcance

El módulo cubre:
- Gestión del catálogo de cuentas contables
- Registro automático de asientos contables desde otros módulos
- Generación de libros contables (Diario y Mayor)
- Estados financieros (Balance General, Estado de Resultados)
- Cierre de períodos contables (mensual y anual)
- Dashboard con indicadores financieros en tiempo real

### 1.3 Características Principales

- **Integración No Invasiva**: Los asientos contables se generan automáticamente sin interrumpir el flujo de los módulos existentes
- **Multi-tenancy**: Soporte completo para múltiples organizaciones/clínicas
- **Auditoría Completa**: Registro de todas las operaciones con timestamps y usuarios
- **Cumplimiento Legal**: Estructura de cuentas según normativa dominicana
- **Validación Automática**: Verificación de partida doble (Débito = Crédito)

---

## 2. Arquitectura del Sistema

### 2.1 Diagrama de Capas

```
┌─────────────────────────────────────────────────────────────┐
│                    FRONTEND (Angular 18)                     │
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────────────────┐│
│  │  Dashboard  │ │   Catálogo  │ │   Asientos & Reportes   ││
│  └─────────────┘ └─────────────┘ └─────────────────────────┘│
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                  WEB API (ASP.NET Core 8.0)                  │
│  ┌─────────────────────────────────────────────────────────┐│
│  │              Controllers (ABP Framework)                 ││
│  └─────────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                   APPLICATION LAYER                          │
│  ┌───────────────┐ ┌───────────────┐ ┌───────────────────┐  │
│  │CuentaContable │ │AsientoContable│ │  Integración      │  │
│  │  AppService   │ │  AppService   │ │  Service          │  │
│  └───────────────┘ └───────────────┘ └───────────────────┘  │
│  ┌───────────────┐ ┌───────────────┐ ┌───────────────────┐  │
│  │   Período     │ │    Cierre     │ │     Reporte       │  │
│  │  AppService   │ │  AppService   │ │   AppService      │  │
│  └───────────────┘ └───────────────┘ └───────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                      DOMAIN LAYER                            │
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────────────────┐│
│  │CuentaContable│ │AsientoContable│ │    DetalleAsiento    ││
│  └─────────────┘ └─────────────┘ └─────────────────────────┘│
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────────────────┐│
│  │  Período    │ │   Cierre    │ │    SaldoCuenta         ││
│  │  Contable   │ │  Contable   │ │                        ││
│  └─────────────┘ └─────────────┘ └─────────────────────────┘│
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│               INFRASTRUCTURE LAYER                           │
│  ┌─────────────────────────────────────────────────────────┐│
│  │           Entity Framework Core + SQL Server             ││
│  └─────────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────────┘
```

### 2.2 Patrones de Diseño Utilizados

| Patrón | Uso |
|--------|-----|
| Repository Pattern | Acceso a datos a través de IRepository<T> |
| Unit of Work | Transacciones manejadas por ABP |
| DTO Pattern | Transferencia de datos entre capas |
| Service Layer | Lógica de negocio en AppServices |
| Factory Pattern | Creación de asientos contables |
| Observer Pattern | Integración con módulos (eventos) |

### 2.3 Flujo de Datos para Asientos Automáticos

```
┌──────────────┐    ┌──────────────────────┐    ┌─────────────────┐
│   Módulo     │───▶│ IContabilidad        │───▶│ AsientoContable │
│  (Cita,      │    │ IntegracionService   │    │   AppService    │
│  Nómina...)  │    └──────────────────────┘    └─────────────────┘
└──────────────┘              │                         │
                              │                         ▼
                              │                 ┌───────────────┐
                              │                 │   Validar     │
                              │                 │ Débito=Crédito│
                              │                 └───────────────┘
                              │                         │
                              ▼                         ▼
                    ┌──────────────────┐        ┌───────────────┐
                    │  try-catch       │        │   Guardar     │
                    │  (no interrumpe) │        │   Asiento     │
                    └──────────────────┘        └───────────────┘
```

---

## 3. Entidades del Dominio

### 3.1 CuentaContable

Representa una cuenta del catálogo contable.

**Ubicación**: `src/UMFIR.Core/Entidades/ContabilidadNs/CuentaContable.cs`

```csharp
public class CuentaContable : FullAuditedEntity<int>, IMayHaveTenant
{
    public int? TenantId { get; set; }

    [Required]
    [StringLength(20)]
    public string Codigo { get; set; }

    [Required]
    [StringLength(200)]
    public string Nombre { get; set; }

    [StringLength(500)]
    public string Descripcion { get; set; }

    public TipoCuenta TipoCuenta { get; set; }
    public NaturalezaCuenta Naturaleza { get; set; }
    public int Nivel { get; set; }
    public int? CuentaPadreId { get; set; }
    public bool PermiteMovimiento { get; set; }
    public bool IsActive { get; set; }
    public int? CentroCostoId { get; set; }

    // Navegación
    public virtual CuentaContable CuentaPadre { get; set; }
    public virtual ICollection<CuentaContable> CuentasHijas { get; set; }
    public virtual ICollection<DetalleAsiento> DetallesAsiento { get; set; }
    public virtual CentroCosto CentroCosto { get; set; }
}
```

**Enumeraciones**:

```csharp
public enum TipoCuenta
{
    Activo = 0,
    Pasivo = 1,
    Patrimonio = 2,
    Ingreso = 3,
    Gasto = 4,
    Costo = 5
}

public enum NaturalezaCuenta
{
    Deudora = 0,
    Acreedora = 1
}
```

### 3.2 AsientoContable

Representa un asiento contable (cabecera).

**Ubicación**: `src/UMFIR.Core/Entidades/ContabilidadNs/AsientoContable.cs`

```csharp
public class AsientoContable : FullAuditedEntity<int>, IMayHaveTenant
{
    public int? TenantId { get; set; }

    [Required]
    [StringLength(20)]
    public string NumeroAsiento { get; set; }

    public DateTime Fecha { get; set; }

    [Required]
    [StringLength(500)]
    public string Descripcion { get; set; }

    public TipoAsiento TipoAsiento { get; set; }
    public OrigenAsiento Origen { get; set; }

    [StringLength(100)]
    public string ReferenciaOrigen { get; set; }

    public int? DocumentoOrigenId { get; set; }
    public decimal TotalDebito { get; set; }
    public decimal TotalCredito { get; set; }
    public EstadoAsiento Estado { get; set; }
    public int? PeriodoContableId { get; set; }
    public bool EsAutomatico { get; set; }

    // Navegación
    public virtual ICollection<DetalleAsiento> Detalles { get; set; }
    public virtual PeriodoContable PeriodoContable { get; set; }
}
```

**Enumeraciones**:

```csharp
public enum TipoAsiento
{
    Normal = 0,
    Apertura = 1,
    Cierre = 2,
    Ajuste = 3,
    Reclasificacion = 4
}

public enum OrigenAsiento
{
    Manual = 0,
    Cita = 1,
    AutorizacionMedica = 2,
    Nomina = 3,
    Inventario = 4,
    ActivoFijo = 5,
    CuentaPorCobrar = 6,
    CuentaPorPagar = 7,
    Cierre = 8,
    Apertura = 9
}

public enum EstadoAsiento
{
    Borrador = 0,
    Contabilizado = 1,
    Anulado = 2
}
```

### 3.3 DetalleAsiento

Representa una línea del asiento contable.

**Ubicación**: `src/UMFIR.Core/Entidades/ContabilidadNs/DetalleAsiento.cs`

```csharp
public class DetalleAsiento : FullAuditedEntity<int>, IMayHaveTenant
{
    public int? TenantId { get; set; }
    public int AsientoContableId { get; set; }
    public int CuentaContableId { get; set; }

    [StringLength(500)]
    public string Descripcion { get; set; }

    public decimal Debito { get; set; }
    public decimal Credito { get; set; }
    public int? CentroCostoId { get; set; }

    [StringLength(100)]
    public string Referencia { get; set; }

    // Navegación
    public virtual AsientoContable AsientoContable { get; set; }
    public virtual CuentaContable CuentaContable { get; set; }
    public virtual CentroCosto CentroCosto { get; set; }
}
```

### 3.4 PeriodoContable

Representa un período contable (mes).

**Ubicación**: `src/UMFIR.Core/Entidades/ContabilidadNs/PeriodoContable.cs`

```csharp
public class PeriodoContable : FullAuditedEntity<int>, IMayHaveTenant
{
    public int? TenantId { get; set; }

    [Required]
    [StringLength(50)]
    public string Nombre { get; set; }

    public int Anio { get; set; }
    public int Mes { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public EstadoPeriodo Estado { get; set; }
    public bool EsPeriodoActual { get; set; }
    public DateTime? FechaCierre { get; set; }
    public string UsuarioCierre { get; set; }
    public DateTime? FechaReapertura { get; set; }
    public string UsuarioReapertura { get; set; }
    public string MotivoReapertura { get; set; }
    public string Observaciones { get; set; }
    public bool IsActive { get; set; } = true;

    // Navegación
    public virtual ICollection<AsientoContable> Asientos { get; set; }
    public virtual ICollection<CierreContable> Cierres { get; set; }
}
```

### 3.5 CierreContable

Representa un cierre contable.

**Ubicación**: `src/UMFIR.Core/Entidades/ContabilidadNs/CierreContable.cs`

```csharp
public class CierreContable : FullAuditedEntity<int>, IMayHaveTenant
{
    public int? TenantId { get; set; }
    public int PeriodoContableId { get; set; }
    public TipoCierre TipoCierre { get; set; }
    public DateTime FechaCierre { get; set; }
    public string UsuarioCierre { get; set; }
    public EstadoCierre Estado { get; set; }

    // Totales del período
    public decimal TotalDebitos { get; set; }
    public decimal TotalCreditos { get; set; }
    public decimal TotalIngresos { get; set; }
    public decimal TotalGastos { get; set; }
    public decimal ResultadoPeriodo { get; set; }

    public int? AsientoCierreId { get; set; }
    public string Observaciones { get; set; }

    // Navegación
    public virtual PeriodoContable PeriodoContable { get; set; }
    public virtual AsientoContable AsientoCierre { get; set; }
}
```

### 3.6 SaldoCuenta

Almacena saldos por período para reportes rápidos.

**Ubicación**: `src/UMFIR.Core/Entidades/ContabilidadNs/SaldoCuenta.cs`

```csharp
public class SaldoCuenta : Entity<int>, IMayHaveTenant
{
    public int? TenantId { get; set; }
    public int CuentaContableId { get; set; }
    public int PeriodoContableId { get; set; }
    public decimal SaldoInicial { get; set; }
    public decimal TotalDebitos { get; set; }
    public decimal TotalCreditos { get; set; }
    public decimal SaldoFinal { get; set; }

    // Navegación
    public virtual CuentaContable CuentaContable { get; set; }
    public virtual PeriodoContable PeriodoContable { get; set; }
}
```

### 3.7 CentroCosto

Permite clasificar movimientos por centro de costo.

**Ubicación**: `src/UMFIR.Core/Entidades/ContabilidadNs/CentroCosto.cs`

```csharp
public class CentroCosto : FullAuditedEntity<int>, IMayHaveTenant
{
    public int? TenantId { get; set; }

    [Required]
    [StringLength(20)]
    public string Codigo { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; }

    public string Descripcion { get; set; }
    public int? CentroPadreId { get; set; }
    public bool IsActive { get; set; }

    // Navegación
    public virtual CentroCosto CentroPadre { get; set; }
    public virtual ICollection<CentroCosto> CentrosHijos { get; set; }
}
```

### 3.8 ConfiguracionContable

Almacena configuraciones del módulo.

**Ubicación**: `src/UMFIR.Core/Entidades/ContabilidadNs/ConfiguracionContable.cs`

```csharp
public class ConfiguracionContable : Entity<int>, IMayHaveTenant
{
    public int? TenantId { get; set; }

    [Required]
    [StringLength(100)]
    public string Clave { get; set; }

    [StringLength(500)]
    public string Valor { get; set; }

    [StringLength(200)]
    public string Descripcion { get; set; }

    public string TipoDato { get; set; }
    public bool IsActive { get; set; }
}
```

---

## 4. Capa de Aplicación

### 4.1 Servicios de Aplicación

#### 4.1.1 CuentaContableAppService

**Ubicación**: `src/UMFIR.Application/Entidades/ContabilidadNs/CuentaContableAppService.cs`

| Método | Descripción |
|--------|-------------|
| `GetAsync(int id)` | Obtiene una cuenta por ID |
| `GetAllAsync(PagedCuentaContableRequestDto)` | Lista paginada de cuentas |
| `GetArbolCuentasAsync()` | Obtiene el catálogo en estructura de árbol |
| `CreateAsync(CreateCuentaContableDto)` | Crea una nueva cuenta |
| `UpdateAsync(UpdateCuentaContableDto)` | Actualiza una cuenta |
| `DeleteAsync(int id)` | Elimina una cuenta (si no tiene movimientos) |
| `GetCuentasPorTipoAsync(TipoCuenta)` | Filtra cuentas por tipo |
| `GetCuentasMovimientoAsync()` | Obtiene solo cuentas de detalle |

#### 4.1.2 AsientoContableAppService

**Ubicación**: `src/UMFIR.Application/Entidades/ContabilidadNs/AsientoContableAppService.cs`

| Método | Descripción |
|--------|-------------|
| `GetAsync(int id)` | Obtiene un asiento con sus detalles |
| `GetAllAsync(PagedAsientoContableRequestDto)` | Lista paginada de asientos |
| `CreateAsync(CreateAsientoContableDto)` | Crea un asiento manual |
| `ContabilizarAsync(int id)` | Cambia estado a Contabilizado |
| `AnularAsync(int id, string motivo)` | Anula un asiento |
| `GenerarNumeroAsientoAsync()` | Genera número secuencial |
| `ValidarAsientoAsync(CreateAsientoContableDto)` | Valida partida doble |

**Validación de Partida Doble**:

```csharp
private void ValidarPartidaDoble(List<DetalleAsientoDto> detalles)
{
    var totalDebito = detalles.Sum(d => d.Debito);
    var totalCredito = detalles.Sum(d => d.Credito);

    if (Math.Abs(totalDebito - totalCredito) > 0.01m)
    {
        throw new UserFriendlyException(
            $"El asiento no está balanceado. Débito: {totalDebito:N2}, Crédito: {totalCredito:N2}");
    }
}
```

#### 4.1.3 PeriodoContableAppService

**Ubicación**: `src/UMFIR.Application/Entidades/ContabilidadNs/PeriodoContableAppService.cs`

| Método | Descripción |
|--------|-------------|
| `GetAsync(int id)` | Obtiene un período |
| `GetPeriodoActualAsync()` | Obtiene el período vigente |
| `GetAllAsync(PagedPeriodoContableRequestDto)` | Lista de períodos |
| `CreateAsync(CreatePeriodoContableDto)` | Crea un período |
| `CrearPeriodosAnioAsync(int anio)` | Crea los 12 períodos del año |
| `SetPeriodoActualAsync(int id)` | Establece período como actual |
| `ReabrirPeriodoAsync(ReabrirPeriodoDto)` | Reabre un período cerrado |
| `PermiteMovimientosAsync(int id)` | Verifica si acepta asientos |

#### 4.1.4 CierreContableAppService

**Ubicación**: `src/UMFIR.Application/Entidades/ContabilidadNs/CierreContableAppService.cs`

| Método | Descripción |
|--------|-------------|
| `ValidarCierreMensualAsync(int periodoId)` | Valida requisitos de cierre |
| `EjecutarCierreMensualAsync(EjecutarCierreMensualDto)` | Ejecuta cierre mensual |
| `ValidarCierreAnualAsync(int anio)` | Valida cierre anual |
| `EjecutarCierreAnualAsync(EjecutarCierreAnualDto)` | Ejecuta cierre anual |
| `RevertirCierreAsync(int cierreId)` | Revierte un cierre |
| `CalcularSaldosPeriodoAsync(int periodoId)` | Calcula saldos del período |
| `GenerarAsientoAperturaAsync(int anio)` | Genera asiento de apertura |

**Flujo de Cierre Mensual**:

```
1. ValidarCierreMensualAsync
   ├── Verificar período existe y está abierto
   ├── Verificar no hay asientos en borrador
   └── Verificar mes anterior cerrado (excepto enero)

2. EjecutarCierreMensualAsync
   ├── CalcularSaldosPeriodoAsync
   │   ├── Calcular saldos por cuenta
   │   └── Guardar en SaldoCuenta
   ├── Crear registro CierreContable
   ├── Cambiar estado período a Cerrado
   └── Establecer siguiente período como actual
```

#### 4.1.5 ReporteContableAppService

**Ubicación**: `src/UMFIR.Application/Entidades/ContabilidadNs/ReporteContableAppService.cs`

| Método | Descripción |
|--------|-------------|
| `GetLibroDiarioAsync(LibroDiarioRequestDto)` | Libro Diario |
| `GetLibroMayorAsync(LibroMayorRequestDto)` | Libro Mayor por cuenta |
| `GetBalanceComprobacionAsync(BalanceComprobacionRequestDto)` | Balance de Comprobación |
| `GetEstadoResultadosAsync(EstadoResultadosRequestDto)` | Estado de Resultados |
| `GetBalanceGeneralAsync(BalanceGeneralRequestDto)` | Balance General |
| `GetDashboardAsync()` | Dashboard contable |

**Cálculo del Estado de Resultados**:

```csharp
// Ingresos (Tipo 3) - Naturaleza Acreedora
var ingresos = await GetMovimientosPorTipo(TipoCuenta.Ingreso, fechaInicio, fechaFin);
var totalIngresos = ingresos.Sum(m => m.Credito - m.Debito);

// Costos (Tipo 5) - Naturaleza Deudora
var costos = await GetMovimientosPorTipo(TipoCuenta.Costo, fechaInicio, fechaFin);
var totalCostos = costos.Sum(m => m.Debito - m.Credito);

// Utilidad Bruta
var utilidadBruta = totalIngresos - totalCostos;

// Gastos (Tipo 4) - Naturaleza Deudora
var gastos = await GetMovimientosPorTipo(TipoCuenta.Gasto, fechaInicio, fechaFin);
var totalGastos = gastos.Sum(m => m.Debito - m.Credito);

// Utilidad Operacional
var utilidadOperacional = utilidadBruta - totalGastos;

// Impuesto (27% para RD)
var impuestoRenta = utilidadOperacional > 0 ? utilidadOperacional * 0.27m : 0;

// Utilidad Neta
var utilidadNeta = utilidadOperacional - impuestoRenta;
```

### 4.2 Servicio de Integración

#### ContabilidadIntegracionService

**Ubicación**: `src/UMFIR.Application/Entidades/ContabilidadNs/ContabilidadIntegracionService.cs`

Este servicio es el punto central de integración. Proporciona métodos especializados para cada tipo de operación.

| Método | Origen | Descripción |
|--------|--------|-------------|
| `ContabilizarPagoCitaAsync` | Citas | Pago en efectivo de consultas |
| `ContabilizarAutorizacionSeguroAsync` | Citas | Registro de cuenta por cobrar seguro |
| `ContabilizarCobroSeguroAsync` | CxC | Cobro de seguro médico |
| `ContabilizarNominaAsync` | Nómina | Registro de nómina completa |
| `ContabilizarCompraInventarioAsync` | Inventario | Compra de materiales |
| `ContabilizarConsumoInventarioAsync` | Inventario | Uso de materiales |
| `ContabilizarAltaActivoFijoAsync` | Activos | Alta de activo fijo |
| `ContabilizarDepreciacionAsync` | Activos | Depreciación mensual |

**Ejemplo de Implementación**:

```csharp
public async Task<int> ContabilizarPagoCitaAsync(
    int citaId,
    decimal monto,
    string formaPago,
    string tipoCita,
    string nombrePaciente)
{
    var periodo = await _periodoAppService.GetPeriodoActualAsync();

    // Determinar cuentas según tipo de servicio
    var cuentaIngreso = tipoCita switch
    {
        "Consulta" => "4.1.01.001", // Ingresos por Consultas
        "Terapia" => "4.1.01.002",  // Ingresos por Terapias
        _ => "4.1.01.099"           // Otros Ingresos
    };

    var detalles = new List<CreateDetalleAsientoDto>
    {
        new CreateDetalleAsientoDto
        {
            CodigoCuenta = "1.1.01.001", // Caja General
            Descripcion = $"Pago {formaPago} - {nombrePaciente}",
            Debito = monto,
            Credito = 0
        },
        new CreateDetalleAsientoDto
        {
            CodigoCuenta = cuentaIngreso,
            Descripcion = $"Ingreso por {tipoCita} - {nombrePaciente}",
            Debito = 0,
            Credito = monto
        }
    };

    var asiento = new CreateAsientoContableDto
    {
        Fecha = DateTime.Now,
        Descripcion = $"Pago de cita #{citaId} - {nombrePaciente}",
        TipoAsiento = TipoAsiento.Normal,
        Origen = OrigenAsiento.Cita,
        DocumentoOrigenId = citaId,
        ReferenciaOrigen = $"CITA-{citaId}",
        PeriodoContableId = periodo.Id,
        EsAutomatico = true,
        Detalles = detalles
    };

    var resultado = await _asientoAppService.CreateAsync(asiento);
    return resultado.Id;
}
```

---

## 5. Integración con Módulos Existentes

### 5.1 Patrón de Integración No Invasiva

Todas las integraciones siguen el mismo patrón para garantizar que un fallo en contabilidad no afecte la operación principal:

```csharp
// En el servicio del módulo origen
try
{
    await _contabilidadService.ContabilizarXxxAsync(...);
}
catch (Exception ex)
{
    Logger.Warn($"No se pudo generar asiento contable: {ex.Message}");
    // La operación principal continúa normalmente
}
```

### 5.2 Módulo de Citas (CitaAppService)

**Ubicación**: `src/UMFIR.Application/Entidades/CitaNs/CitaAppService.cs`

**Eventos Contabilizados**:

1. **Pago en Efectivo**: Cuando `cita.Pagado = true` y forma de pago es efectivo
2. **Autorización de Seguro**: Cuando se registra autorización médica

**Modificaciones Realizadas**:

```csharp
// Inyección de dependencia
private readonly IContabilidadIntegracionService _contabilidadService;

// En método PagadoAsync
if (input.FormaPago?.ToUpper() == "EFECTIVO")
{
    try
    {
        await _contabilidadService.ContabilizarPagoCitaAsync(
            cita.Id,
            input.monto,
            "EFECTIVO",
            input.TipoCita,
            input.NombreApellido
        );
    }
    catch (Exception ex)
    {
        Logger.Warn($"Contabilidad - Cita {cita.Id}: {ex.Message}");
    }
}
```

### 5.3 Módulo de Cuentas por Cobrar

**Ubicación**: `src/UMFIR.Application/Entidades/CuentasPorCobrarNs/CuentasPorCobrarAppService.cs`

**Eventos Contabilizados**:

1. **Cobro de Seguro**: Cuando se registra un pago de aseguradora

```csharp
// En método RegistrarPago
try
{
    await _contabilidadService.ContabilizarCobroSeguroAsync(
        pagoId,
        autorizacion.Id,
        seguro.Id,
        seguro.Descripcion ?? seguro.Nombre,
        input.MontoPagado,
        input.ReferenciaPago
    );
}
catch (Exception ex)
{
    Logger.Warn($"Contabilidad - Cobro seguro: {ex.Message}");
}
```

### 5.4 Módulo de Inventario

**Ubicación**: `src/UMFIR.Application/Entidades/MovimientoMaterial/MovimientoMaterialAppService.cs`

**Eventos Contabilizados**:

1. **Compra de Inventario** (Entrada): Método `SumarInventario`
2. **Consumo de Inventario** (Salida): Método `RestarInventario`

```csharp
// Compra (Entrada)
await _contabilidadService.ContabilizarCompraInventarioAsync(
    movimientoId,
    material.Nombre,
    movimiento.Total,
    null, // proveedorId
    null, // facturaProveedor
    false // esCreditoProveedor
);

// Consumo (Salida)
await _contabilidadService.ContabilizarConsumoInventarioAsync(
    movimientoId,
    material.Nombre,
    movimiento.Total
);
```

### 5.5 Módulo de Activos Fijos

**Ubicación**: `src/UMFIR.Application/Entidades/ActivoFijo/ActivoFijoAppService.cs`

**Eventos Contabilizados**:

1. **Alta de Activo Fijo**: Método `CreateAsync`

```csharp
await _contabilidadService.ContabilizarAltaActivoFijoAsync(
    activoId,
    activoFijo.Descripcion,
    activoFijo.IDGrupo,
    activoFijo.Total,
    false // esCredito
);
```

### 5.6 Diagrama de Flujo de Integración

```
┌─────────────────────────────────────────────────────────────────┐
│                    OPERACIONES DE NEGOCIO                        │
└─────────────────────────────────────────────────────────────────┘
          │                │                │              │
          ▼                ▼                ▼              ▼
    ┌──────────┐    ┌──────────┐    ┌──────────┐    ┌──────────┐
    │   CITAS  │    │ INVENTARIO│    │  ACTIVOS │    │  NÓMINA  │
    │          │    │           │    │  FIJOS   │    │          │
    └────┬─────┘    └─────┬─────┘    └────┬─────┘    └────┬─────┘
         │                │               │               │
         └────────────────┴───────┬───────┴───────────────┘
                                  │
                                  ▼
                    ┌─────────────────────────┐
                    │  IContabilidadIntegracion│
                    │       Service            │
                    └───────────┬─────────────┘
                                │
                    ┌───────────┴───────────┐
                    │                       │
                    ▼                       ▼
          ┌─────────────────┐    ┌─────────────────┐
          │    Determinar   │    │    Validar      │
          │    Cuentas      │    │    Período      │
          └────────┬────────┘    └────────┬────────┘
                   │                      │
                   └──────────┬───────────┘
                              │
                              ▼
                    ┌─────────────────────┐
                    │  AsientoContable    │
                    │    AppService       │
                    └─────────┬───────────┘
                              │
                              ▼
                    ┌─────────────────────┐
                    │   Base de Datos     │
                    │   (Asiento +        │
                    │    Detalles)        │
                    └─────────────────────┘
```

---

## 6. Frontend Angular

### 6.1 Estructura del Módulo

```
src/app/contabilidad/
├── contabilidad.module.ts
├── contabilidad-routing.module.ts
├── contabilidad-dashboard/
│   ├── contabilidad-dashboard.component.ts
│   ├── contabilidad-dashboard.component.html
│   └── contabilidad-dashboard.component.css
├── catalogo-cuentas/
│   ├── catalogo-cuentas.component.ts
│   ├── catalogo-cuentas.component.html
│   ├── catalogo-cuentas.component.css
│   ├── create-cuenta-dialog.component.ts
│   └── edit-cuenta-dialog.component.ts
├── asientos/
│   ├── asientos-contables.component.ts
│   ├── asientos-contables.component.html
│   ├── asientos-contables.component.css
│   ├── create-asiento-dialog.component.ts
│   └── view-asiento-dialog.component.ts
├── reportes/
│   ├── libro-diario.component.ts/html/css
│   ├── libro-mayor.component.ts/html/css
│   ├── balance-comprobacion.component.ts/html/css
│   ├── estado-resultados.component.ts/html/css
│   └── balance-general.component.ts/html/css
└── cierre/
    ├── cierre-contable.component.ts/html/css
    └── periodos-contables.component.ts/html/css
```

### 6.2 Rutas del Módulo

**Ubicación**: `contabilidad-routing.module.ts`

```typescript
const routes: Routes = [
  {
    path: '',
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: ContabilidadDashboardComponent },
      { path: 'catalogo-cuentas', component: CatalogoCuentasComponent },
      { path: 'asientos', component: AsientosContablesComponent },
      { path: 'libro-diario', component: LibroDiarioComponent },
      { path: 'libro-mayor', component: LibroMayorComponent },
      { path: 'balance-comprobacion', component: BalanceComprobacionComponent },
      { path: 'estado-resultados', component: EstadoResultadosComponent },
      { path: 'balance-general', component: BalanceGeneralComponent },
      { path: 'cierre', component: CierreContableComponent },
      { path: 'periodos', component: PeriodosContablesComponent }
    ]
  }
];
```

### 6.3 Componentes Principales

#### 6.3.1 Dashboard Contable

Muestra indicadores financieros clave:
- Total Ingresos del Mes
- Total Gastos del Mes
- Resultado del Período
- Saldo de Caja
- Gráficos de evolución

#### 6.3.2 Catálogo de Cuentas

Vista de árbol jerárquico con:
- Búsqueda y filtros
- Crear cuenta (modal)
- Editar cuenta (modal)
- Expandir/contraer niveles
- Indicador de cuentas de movimiento

#### 6.3.3 Asientos Contables

Lista de asientos con:
- Filtros por fecha, estado, origen
- Crear asiento manual
- Ver detalle de asiento
- Contabilizar/Anular

#### 6.3.4 Reportes

Todos los reportes incluyen:
- Filtros de fecha (desde/hasta)
- Selección de período
- Exportar a PDF y Excel
- Vista previa de impresión

### 6.4 Servicios Proxy

Los servicios proxy se generan automáticamente con NSwag desde los endpoints del backend:

```typescript
// Servicios generados en service-proxies.ts
export class CuentaContableServiceProxy { ... }
export class AsientoContableServiceProxy { ... }
export class PeriodoContableServiceProxy { ... }
export class CierreContableServiceProxy { ... }
export class ReporteContableServiceProxy { ... }
```

---

## 7. Base de Datos

### 7.1 DbContext

**Ubicación**: `src/UMFIR.EntityFrameworkCore/EntityFrameworkCore/UMFIRDbContext.cs`

```csharp
// DbSets de Contabilidad
public DbSet<CuentaContable> CuentasContables { get; set; }
public DbSet<AsientoContable> AsientosContables { get; set; }
public DbSet<DetalleAsiento> DetallesAsiento { get; set; }
public DbSet<PeriodoContable> PeriodosContables { get; set; }
public DbSet<CierreContable> CierresContables { get; set; }
public DbSet<SaldoCuenta> SaldosCuenta { get; set; }
public DbSet<CentroCosto> CentrosCosto { get; set; }
public DbSet<ConfiguracionContable> ConfiguracionesContables { get; set; }
```

### 7.2 Diagrama Entidad-Relación

```
┌─────────────────┐       ┌─────────────────┐
│ PeriodoContable │───────│ CierreContable  │
│                 │       │                 │
│ Id              │       │ Id              │
│ Nombre          │       │ PeriodoContableId│
│ Anio            │       │ TipoCierre      │
│ Mes             │       │ FechaCierre     │
│ Estado          │       │ TotalDebitos    │
│ EsPeriodoActual │       │ TotalCreditos   │
└────────┬────────┘       │ ResultadoPeriodo│
         │                └─────────────────┘
         │
         ▼
┌─────────────────┐       ┌─────────────────┐
│ AsientoContable │───────│ DetalleAsiento  │
│                 │ 1   N │                 │
│ Id              │       │ Id              │
│ NumeroAsiento   │       │ AsientoContableId│
│ Fecha           │       │ CuentaContableId│
│ Descripcion     │       │ Debito          │
│ TipoAsiento     │       │ Credito         │
│ Origen          │       │ Descripcion     │
│ Estado          │       └────────┬────────┘
│ PeriodoContableId│               │
│ TotalDebito     │                │
│ TotalCredito    │                │
└─────────────────┘                │
                                   │
                                   ▼
┌─────────────────┐       ┌─────────────────┐
│ CuentaContable  │───────│  SaldoCuenta    │
│                 │ 1   N │                 │
│ Id              │       │ Id              │
│ Codigo          │       │ CuentaContableId│
│ Nombre          │       │ PeriodoContableId│
│ TipoCuenta      │       │ SaldoInicial    │
│ Naturaleza      │       │ TotalDebitos    │
│ Nivel           │       │ TotalCreditos   │
│ CuentaPadreId   │───┐   │ SaldoFinal      │
│ PermiteMovimiento│   │   └─────────────────┘
└─────────────────┘   │
         ▲            │
         └────────────┘
       (Auto-referencia)
```

### 7.3 Script de Catálogo de Cuentas

**Ubicación**: `scripts/catalogo_cuentas_clinica.sql`

El script crea la estructura de cuentas para una clínica médica en RD:

```
1 - ACTIVOS
  1.1 - Activo Corriente
    1.1.01 - Efectivo y Equivalentes
      1.1.01.001 - Caja General
      1.1.01.002 - Caja Chica
      1.1.01.003 - Bancos
    1.1.02 - Cuentas por Cobrar
      1.1.02.001 - CxC Seguros Médicos
      1.1.02.002 - CxC Pacientes
    1.1.03 - Inventarios
      1.1.03.001 - Medicamentos
      1.1.03.002 - Materiales Médicos
  1.2 - Activo No Corriente
    1.2.01 - Propiedad, Planta y Equipo
    1.2.02 - Depreciación Acumulada

2 - PASIVOS
  2.1 - Pasivo Corriente
    2.1.01 - Cuentas por Pagar
    2.1.02 - Retenciones por Pagar (TSS, ISR)
    2.1.03 - Impuestos por Pagar

3 - PATRIMONIO
  3.1 - Capital
  3.2 - Resultados Acumulados
  3.3 - Resultado del Ejercicio

4 - INGRESOS
  4.1 - Ingresos Operacionales
    4.1.01 - Servicios Médicos
      4.1.01.001 - Consultas
      4.1.01.002 - Terapias
      4.1.01.003 - Procedimientos
    4.1.02 - Ingresos por Seguros

5 - GASTOS
  5.1 - Gastos Operacionales
    5.1.01 - Gastos de Personal
    5.1.02 - Gastos Administrativos
    5.1.03 - Servicios Básicos

6 - COSTOS
  6.1 - Costo de Servicios
    6.1.01 - Materiales Médicos Utilizados
```

---

## 8. Configuración e Instalación

### 8.1 Requisitos Previos

- .NET 8.0 SDK
- SQL Server 2019 o superior
- Node.js 18+ y npm
- Angular CLI 18+

### 8.2 Configuración del Backend

1. **Agregar permisos en `PermissionNames.cs`**:

```csharp
// Ya agregados en UMFIR.Core/Authorization/PermissionNames.cs
public const string Pages_Contabilidad = "Pages.Contabilidad";
public const string Pages_Contabilidad_Cuentas = "Pages.Contabilidad.Cuentas";
public const string Pages_Contabilidad_Asientos = "Pages.Contabilidad.Asientos";
public const string Pages_Contabilidad_Periodos = "Pages.Contabilidad.Periodos";
public const string Pages_Contabilidad_Cierres = "Pages.Contabilidad.Cierres";
public const string Pages_Contabilidad_Reportes = "Pages.Contabilidad.Reportes";
```

2. **Registrar servicios en el módulo**:

Los servicios se registran automáticamente por convención de ABP.

3. **Ejecutar migraciones**:

```bash
dotnet ef migrations add AddContabilidadEntities
dotnet ef database update
```

4. **Cargar catálogo de cuentas**:

```bash
sqlcmd -S servidor -d UMFIR -i scripts/catalogo_cuentas_clinica.sql
```

### 8.3 Configuración del Frontend

1. **Agregar módulo al routing principal**:

```typescript
// En app-routing.module.ts
{
  path: 'contabilidad',
  loadChildren: () => import('./contabilidad/contabilidad.module')
    .then(m => m.ContabilidadModule),
  canActivate: [AppRouteGuard],
  data: { permission: 'Pages.Contabilidad' }
}
```

2. **Agregar entrada al menú**:

```typescript
// En sidebar-nav.component.ts
{
  name: 'Contabilidad',
  icon: 'fa-calculator',
  permissionName: 'Pages.Contabilidad',
  items: [
    { name: 'Dashboard', route: '/contabilidad/dashboard' },
    { name: 'Catálogo de Cuentas', route: '/contabilidad/catalogo-cuentas' },
    { name: 'Asientos Contables', route: '/contabilidad/asientos' },
    { name: 'Libro Diario', route: '/contabilidad/libro-diario' },
    { name: 'Libro Mayor', route: '/contabilidad/libro-mayor' },
    { name: 'Balance de Comprobación', route: '/contabilidad/balance-comprobacion' },
    { name: 'Estado de Resultados', route: '/contabilidad/estado-resultados' },
    { name: 'Balance General', route: '/contabilidad/balance-general' },
    { name: 'Cierre Contable', route: '/contabilidad/cierre' },
    { name: 'Períodos', route: '/contabilidad/periodos' }
  ]
}
```

3. **Regenerar proxies**:

```bash
npm run nswag
```

### 8.4 Verificación de Instalación

1. Verificar que las tablas de contabilidad existen en la base de datos
2. Verificar que el catálogo de cuentas está cargado
3. Crear los períodos del año actual
4. Realizar una operación de prueba (ej: pago de cita)
5. Verificar que se generó el asiento contable automático

---

## 9. Guía de Uso

### 9.1 Configuración Inicial

1. **Crear Períodos del Año**:
   - Ir a Contabilidad > Períodos
   - Click en "Crear Períodos del Año"
   - Seleccionar el año
   - Se crearán los 12 períodos automáticamente

2. **Establecer Período Actual**:
   - En la lista de períodos, hacer click en "Establecer como Actual"
   - Solo puede haber un período actual

3. **Revisar Catálogo de Cuentas**:
   - Ir a Contabilidad > Catálogo de Cuentas
   - Verificar que las cuentas necesarias existen
   - Crear cuentas adicionales si es necesario

### 9.2 Operaciones Diarias

#### Asientos Automáticos

Los asientos se generan automáticamente al:
- Registrar pago de cita en efectivo
- Registrar autorización de seguro
- Cobrar a seguro médico
- Realizar movimientos de inventario
- Dar de alta activos fijos

#### Asientos Manuales

1. Ir a Contabilidad > Asientos Contables
2. Click en "Nuevo Asiento"
3. Completar cabecera (fecha, descripción)
4. Agregar líneas de detalle (cuenta, débito/crédito)
5. El sistema valida que Débito = Crédito
6. Guardar y Contabilizar

### 9.3 Reportes

#### Libro Diario
- Muestra todos los asientos en orden cronológico
- Filtrar por rango de fechas
- Exportar a PDF/Excel

#### Libro Mayor
- Muestra movimientos por cuenta
- Incluye saldo inicial, movimientos y saldo final
- Filtrar por cuenta y período

#### Balance de Comprobación
- Muestra saldos de todas las cuentas
- Verifica que Total Débitos = Total Créditos
- Base para los estados financieros

#### Estado de Resultados
- Ingresos - Costos = Utilidad Bruta
- Utilidad Bruta - Gastos = Utilidad Operacional
- Incluye cálculo de ISR (27%)

#### Balance General
- Activos = Pasivos + Patrimonio
- Ecuación contable fundamental

### 9.4 Cierre Contable

#### Cierre Mensual

1. Ir a Contabilidad > Cierre Contable
2. Seleccionar el período a cerrar
3. Click en "Validar Cierre"
4. Si la validación es exitosa, click en "Ejecutar Cierre"
5. El sistema:
   - Calcula saldos del período
   - Registra el cierre
   - Cambia estado del período a "Cerrado"
   - Establece el siguiente período como actual

#### Cierre Anual

1. Cerrar todos los períodos del año (enero a diciembre)
2. Click en "Cierre Anual"
3. El sistema genera:
   - Asiento de cierre de ingresos y gastos
   - Traslado de resultado a utilidades retenidas
   - Asiento de apertura del nuevo año

---

## 10. Consideraciones Legales

### 10.1 Cumplimiento DGII

El módulo cumple con los requisitos de la DGII para:
- Estructura de catálogo de cuentas estándar
- Libro Diario y Mayor
- Retención de registros por 10 años
- Formato de estados financieros

### 10.2 NIIF/IFRS

La estructura de cuentas sigue las NIIF:
- Clasificación de activos corrientes y no corrientes
- Reconocimiento de ingresos según NIIF 15
- Provisiones según NIC 37

### 10.3 Seguridad Social (TSS)

Estructura de cuentas preparada para:
- Retenciones AFP (empleado 2.87%, empleador 7.10%)
- Retenciones SFS (empleado 3.04%, empleador 7.09%)
- ARL (empleador 1.10% - 1.40%)

### 10.4 Impuesto sobre la Renta

- Tasa corporativa: 27%
- Anticipos mensuales calculables
- Estructura para ITBIS

---

## 11. Mantenimiento y Extensibilidad

### 11.1 Agregar Nuevas Integraciones

Para integrar un nuevo módulo:

1. Inyectar `IContabilidadIntegracionService` en el AppService
2. Identificar el evento de negocio a contabilizar
3. Llamar al método de integración dentro de try-catch
4. Si se necesita un nuevo tipo de asiento, agregar método en `ContabilidadIntegracionService`

**Ejemplo**:

```csharp
// En el nuevo módulo
private readonly IContabilidadIntegracionService _contabilidadService;

// En el método de negocio
try
{
    await _contabilidadService.ContabilizarNuevoEventoAsync(
        parametros...
    );
}
catch (Exception ex)
{
    Logger.Warn($"Error contabilidad: {ex.Message}");
}
```

### 11.2 Agregar Nuevas Cuentas

1. Via SQL:
```sql
INSERT INTO CuentasContables (Codigo, Nombre, TipoCuenta, Naturaleza, ...)
VALUES ('1.1.04.001', 'Nueva Cuenta', 0, 0, ...);
```

2. Via Interfaz:
   - Ir a Catálogo de Cuentas
   - Click en "Nueva Cuenta"
   - Completar formulario

### 11.3 Agregar Nuevos Reportes

1. Crear DTO de solicitud y respuesta
2. Agregar método en `IReporteContableAppService`
3. Implementar en `ReporteContableAppService`
4. Crear componente Angular
5. Agregar ruta

### 11.4 Personalizar Cuentas por Tipo de Operación

Las cuentas usadas en cada integración están definidas en `ContabilidadIntegracionService`. Para personalizar:

1. Mover códigos de cuenta a `ConfiguracionContable`
2. Crear método para obtener configuración
3. Usar configuración en lugar de códigos hardcodeados

### 11.5 Monitoreo y Logs

Los errores de contabilidad se registran con nivel `Warn`:

```csharp
Logger.Warn($"No se pudo generar asiento: {ex.Message}");
```

Para monitorear:
- Revisar logs de la aplicación
- Buscar asientos con `EsAutomatico = true` y `Estado = Borrador`
- Verificar que los totales cuadren periódicamente

---

## Apéndices

### A. Códigos de Cuenta Estándar

| Código | Cuenta | Uso |
|--------|--------|-----|
| 1.1.01.001 | Caja General | Pagos en efectivo |
| 1.1.01.003 | Bancos | Transferencias |
| 1.1.02.001 | CxC Seguros | Autorizaciones médicas |
| 1.1.03.001 | Inventario Medicamentos | Compras/consumos |
| 1.2.01.001 | Equipo Médico | Alta de activos |
| 2.1.01.001 | CxP Proveedores | Compras a crédito |
| 2.1.02.001 | Retenciones TSS | Nómina |
| 4.1.01.001 | Ingresos Consultas | Pago citas |
| 5.1.01.001 | Gastos Salarios | Nómina |
| 6.1.01.001 | Costo Materiales | Consumo inventario |

### B. Tipos de Asiento

| Tipo | Valor | Uso |
|------|-------|-----|
| Normal | 0 | Operaciones diarias |
| Apertura | 1 | Inicio de período |
| Cierre | 2 | Fin de período |
| Ajuste | 3 | Correcciones |
| Reclasificación | 4 | Cambio de cuenta |

### C. Estados de Asiento

| Estado | Valor | Descripción |
|--------|-------|-------------|
| Borrador | 0 | Pendiente de contabilizar |
| Contabilizado | 1 | Registrado oficialmente |
| Anulado | 2 | Invalidado |

### D. Orígenes de Asiento

| Origen | Valor | Módulo |
|--------|-------|--------|
| Manual | 0 | Usuario |
| Cita | 1 | Citas |
| AutorizacionMedica | 2 | Citas |
| Nomina | 3 | Nómina |
| Inventario | 4 | Inventario |
| ActivoFijo | 5 | Activos |
| CuentaPorCobrar | 6 | CxC |
| CuentaPorPagar | 7 | CxP |
| Cierre | 8 | Contabilidad |
| Apertura | 9 | Contabilidad |

---

**Documento generado**: Diciembre 2025
**Versión**: 1.0
**Autor**: Sistema UMFIR
**Última actualización**: 2025-12-01
