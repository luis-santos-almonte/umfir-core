using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Entidad que almacena la configuración del módulo contable
    /// </summary>
    [Table("ConfiguracionContable")]
    public class ConfiguracionContable : FullAuditedEntity<int>, IMayHaveTenant
    {
        /// <summary>
        /// Tenant Id para soporte multi-tenancy
        /// </summary>
        public int? TenantId { get; set; }

        /// <summary>
        /// Clave de configuración
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Clave { get; set; }

        /// <summary>
        /// Valor de la configuración
        /// </summary>
        [MaxLength(500)]
        public string Valor { get; set; }

        /// <summary>
        /// Descripción de la configuración
        /// </summary>
        [MaxLength(300)]
        public string Descripcion { get; set; }

        /// <summary>
        /// Tipo de dato del valor
        /// </summary>
        [MaxLength(20)]
        public string TipoDato { get; set; }

        /// <summary>
        /// Categoría de la configuración
        /// </summary>
        [MaxLength(50)]
        public string Categoria { get; set; }

        /// <summary>
        /// Indica si la configuración es editable por el usuario
        /// </summary>
        public bool EsEditable { get; set; } = true;

        /// <summary>
        /// Indica si el registro está activo
        /// </summary>
        public bool IsActive { get; set; } = true;

        public ConfiguracionContable()
        {
            IsActive = true;
            EsEditable = true;
        }
    }

    /// <summary>
    /// Claves de configuración contable predefinidas
    /// </summary>
    public static class ClaveConfiguracionContable
    {
        // Configuración General
        public const string FormatoNumeroAsiento = "FORMATO_NUMERO_ASIENTO";
        public const string UltimoNumeroAsiento = "ULTIMO_NUMERO_ASIENTO";
        public const string AnioFiscalActual = "ANIO_FISCAL_ACTUAL";
        public const string MesContableActual = "MES_CONTABLE_ACTUAL";

        // Cuentas de Integración - Citas
        public const string CuentaCajaGeneral = "CUENTA_CAJA_GENERAL";
        public const string CuentaBancos = "CUENTA_BANCOS";
        public const string CuentaIngresosConsultas = "CUENTA_INGRESOS_CONSULTAS";
        public const string CuentaIngresosTerapias = "CUENTA_INGRESOS_TERAPIAS";
        public const string CuentaIngresosRiesgoLaboral = "CUENTA_INGRESOS_RIESGO_LABORAL";

        // Cuentas de Integración - Seguros
        public const string CuentaCxCPacientes = "CUENTA_CXC_PACIENTES";
        public const string CuentaCxCSeguros = "CUENTA_CXC_SEGUROS";
        public const string CuentaCxCARS = "CUENTA_CXC_ARS";
        public const string CuentaCxCRiesgoLaboral = "CUENTA_CXC_RIESGO_LABORAL";

        // Cuentas de Integración - Nómina
        public const string CuentaGastoSueldos = "CUENTA_GASTO_SUELDOS";
        public const string CuentaGastoHorasExtras = "CUENTA_GASTO_HORAS_EXTRAS";
        public const string CuentaGastoAportePatronalAFP = "CUENTA_GASTO_APORTE_AFP";
        public const string CuentaGastoAportePatronalSFS = "CUENTA_GASTO_APORTE_SFS";
        public const string CuentaGastoAportePatronalARL = "CUENTA_GASTO_APORTE_ARL";
        public const string CuentaPasivoSueldosPorPagar = "CUENTA_SUELDOS_POR_PAGAR";
        public const string CuentaPasivoAFPPorPagar = "CUENTA_AFP_POR_PAGAR";
        public const string CuentaPasivoSFSPorPagar = "CUENTA_SFS_POR_PAGAR";
        public const string CuentaPasivoARLPorPagar = "CUENTA_ARL_POR_PAGAR";
        public const string CuentaPasivoISRRetenido = "CUENTA_ISR_RETENIDO";

        // Cuentas de Integración - Inventario
        public const string CuentaInventarioSuministros = "CUENTA_INVENTARIO_SUMINISTROS";
        public const string CuentaInventarioMedicamentos = "CUENTA_INVENTARIO_MEDICAMENTOS";
        public const string CuentaGastoSuministrosConsumidos = "CUENTA_GASTO_SUMINISTROS";
        public const string CuentaCxPProveedores = "CUENTA_CXP_PROVEEDORES";

        // Cuentas de Integración - Activos Fijos
        public const string CuentaActivosEquiposMedicos = "CUENTA_ACTIVOS_EQUIPOS_MEDICOS";
        public const string CuentaActivosMobiliario = "CUENTA_ACTIVOS_MOBILIARIO";
        public const string CuentaActivosComputo = "CUENTA_ACTIVOS_COMPUTO";
        public const string CuentaDepAcumEquiposMedicos = "CUENTA_DEP_EQUIPOS_MEDICOS";
        public const string CuentaDepAcumMobiliario = "CUENTA_DEP_MOBILIARIO";
        public const string CuentaDepAcumComputo = "CUENTA_DEP_COMPUTO";
        public const string CuentaGastoDepreciacion = "CUENTA_GASTO_DEPRECIACION";

        // Cuentas de Cierre
        public const string CuentaResultadoEjercicio = "CUENTA_RESULTADO_EJERCICIO";
        public const string CuentaUtilidadesRetenidas = "CUENTA_UTILIDADES_RETENIDAS";

        // Configuración de Cierre
        public const string PermitirCierreAutomatico = "PERMITIR_CIERRE_AUTOMATICO";
        public const string DiaCierreMensual = "DIA_CIERRE_MENSUAL";
        public const string RequiereAprobacionAsientos = "REQUIERE_APROBACION_ASIENTOS";
    }

    /// <summary>
    /// Categorías de configuración
    /// </summary>
    public static class CategoriaConfiguracion
    {
        public const string General = "GENERAL";
        public const string IntegracionCitas = "INTEGRACION_CITAS";
        public const string IntegracionSeguros = "INTEGRACION_SEGUROS";
        public const string IntegracionNomina = "INTEGRACION_NOMINA";
        public const string IntegracionInventario = "INTEGRACION_INVENTARIO";
        public const string IntegracionActivos = "INTEGRACION_ACTIVOS";
        public const string Cierre = "CIERRE";
    }
}
