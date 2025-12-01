using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Entidad que representa un asiento contable en el sistema
    /// </summary>
    [Table("AsientosContables")]
    public class AsientoContable : FullAuditedEntity<int>, IMayHaveTenant
    {
        /// <summary>
        /// Tenant Id para soporte multi-tenancy
        /// </summary>
        public int? TenantId { get; set; }

        /// <summary>
        /// Número único del asiento (formato: AS-YYYY-NNNNN)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string NumeroAsiento { get; set; }

        /// <summary>
        /// Fecha del asiento contable
        /// </summary>
        [Required]
        public DateTime FechaAsiento { get; set; }

        /// <summary>
        /// Fecha en que se contabiliza el asiento
        /// </summary>
        public DateTime? FechaContabilizacion { get; set; }

        /// <summary>
        /// Tipo de documento origen (FACTURA, RECIBO, PAGO, AJUSTE, CIERRE, APERTURA)
        /// </summary>
        [Required]
        [MaxLength(30)]
        public string TipoDocumento { get; set; }

        /// <summary>
        /// Número del documento origen
        /// </summary>
        [MaxLength(50)]
        public string NumeroDocumento { get; set; }

        /// <summary>
        /// Concepto o descripción del asiento
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string Concepto { get; set; }

        /// <summary>
        /// Módulo que originó el asiento (CITAS, AUTORIZACIONES, NOMINA, INVENTARIO, ACTIVOS, MANUAL, CIERRE)
        /// </summary>
        [MaxLength(30)]
        public string OrigenModulo { get; set; }

        /// <summary>
        /// ID del registro origen en el módulo correspondiente
        /// </summary>
        public int? OrigenId { get; set; }

        /// <summary>
        /// Referencia adicional del origen (ej: número de factura, lote)
        /// </summary>
        [MaxLength(100)]
        public string OrigenReferencia { get; set; }

        /// <summary>
        /// Total de débitos del asiento
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDebito { get; set; }

        /// <summary>
        /// Total de créditos del asiento
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCredito { get; set; }

        /// <summary>
        /// Indica si el asiento está cuadrado (Débito = Crédito)
        /// </summary>
        [NotMapped]
        public bool EstaCuadrado => TotalDebito == TotalCredito;

        /// <summary>
        /// Estado del asiento
        /// </summary>
        public EstadoAsiento Estado { get; set; }

        /// <summary>
        /// Indica si el asiento fue generado automáticamente por el sistema
        /// </summary>
        public bool EsAutomatico { get; set; }

        /// <summary>
        /// ID del período contable al que pertenece
        /// </summary>
        public int? PeriodoContableId { get; set; }

        /// <summary>
        /// Usuario que aprobó el asiento
        /// </summary>
        [MaxLength(100)]
        public string UsuarioAprobacion { get; set; }

        /// <summary>
        /// Fecha de aprobación del asiento
        /// </summary>
        public DateTime? FechaAprobacion { get; set; }

        /// <summary>
        /// Usuario que anuló el asiento
        /// </summary>
        [MaxLength(100)]
        public string UsuarioAnulacion { get; set; }

        /// <summary>
        /// Fecha de anulación del asiento
        /// </summary>
        public DateTime? FechaAnulacion { get; set; }

        /// <summary>
        /// Motivo de anulación
        /// </summary>
        [MaxLength(500)]
        public string MotivoAnulacion { get; set; }

        /// <summary>
        /// ID del asiento de reversión (si fue anulado)
        /// </summary>
        public int? AsientoReversionId { get; set; }

        /// <summary>
        /// Observaciones adicionales
        /// </summary>
        [MaxLength(1000)]
        public string Observaciones { get; set; }

        /// <summary>
        /// Indica si el registro está activo
        /// </summary>
        public bool IsActive { get; set; } = true;

        // Navegación
        [ForeignKey("PeriodoContableId")]
        public virtual PeriodoContable PeriodoContable { get; set; }

        public virtual ICollection<DetalleAsiento> Detalles { get; set; }

        public AsientoContable()
        {
            Detalles = new List<DetalleAsiento>();
            Estado = EstadoAsiento.Borrador;
            IsActive = true;
        }
    }

    /// <summary>
    /// Estados posibles de un asiento contable
    /// </summary>
    public enum EstadoAsiento
    {
        /// <summary>
        /// Asiento en edición, no afecta saldos
        /// </summary>
        Borrador = 1,

        /// <summary>
        /// Asiento contabilizado, afecta saldos
        /// </summary>
        Contabilizado = 2,

        /// <summary>
        /// Asiento aprobado por supervisor
        /// </summary>
        Aprobado = 3,

        /// <summary>
        /// Asiento anulado, se debe crear reversión
        /// </summary>
        Anulado = 4
    }

    /// <summary>
    /// Tipos de documento para asientos contables
    /// </summary>
    public static class TipoDocumentoContable
    {
        public const string Factura = "FACTURA";
        public const string Recibo = "RECIBO";
        public const string Pago = "PAGO";
        public const string Ajuste = "AJUSTE";
        public const string Cierre = "CIERRE";
        public const string Apertura = "APERTURA";
        public const string Nomina = "NOMINA";
        public const string Depreciacion = "DEPRECIACION";
        public const string Autorizacion = "AUTORIZACION";
        public const string NotaCredito = "NOTA_CREDITO";
        public const string NotaDebito = "NOTA_DEBITO";
        public const string AsientoApertura = "ASIENTO_APERTURA";
        public const string AsientoCierre = "ASIENTO_CIERRE";
    }

    /// <summary>
    /// Módulos que pueden generar asientos contables
    /// </summary>
    public static class OrigenModuloContable
    {
        public const string Citas = "CITAS";
        public const string Autorizaciones = "AUTORIZACIONES";
        public const string PagosSeguro = "PAGOS_SEGURO";
        public const string Nomina = "NOMINA";
        public const string Inventario = "INVENTARIO";
        public const string ActivosFijos = "ACTIVOS_FIJOS";
        public const string CuentasPorPagar = "CUENTAS_POR_PAGAR";
        public const string CuentasPorCobrar = "CUENTAS_POR_COBRAR";
        public const string Manual = "MANUAL";
        public const string Cierre = "CIERRE";
    }
}
