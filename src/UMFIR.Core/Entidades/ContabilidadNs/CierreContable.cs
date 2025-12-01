using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Entidad que registra los cierres contables (mensuales y anuales)
    /// </summary>
    [Table("CierresContables")]
    public class CierreContable : FullAuditedEntity<int>, IMayHaveTenant
    {
        /// <summary>
        /// Tenant Id para soporte multi-tenancy
        /// </summary>
        public int? TenantId { get; set; }

        /// <summary>
        /// ID del período contable al que pertenece el cierre
        /// </summary>
        [Required]
        public int PeriodoContableId { get; set; }

        /// <summary>
        /// Tipo de cierre realizado
        /// </summary>
        public TipoCierre TipoCierre { get; set; }

        /// <summary>
        /// Fecha en que se ejecutó el cierre
        /// </summary>
        [Required]
        public DateTime FechaCierre { get; set; }

        /// <summary>
        /// Usuario que ejecutó el cierre
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string UsuarioCierre { get; set; }

        /// <summary>
        /// Estado del cierre
        /// </summary>
        public EstadoCierre Estado { get; set; }

        /// <summary>
        /// Total de asientos procesados en el cierre
        /// </summary>
        public int TotalAsientosProcesados { get; set; }

        /// <summary>
        /// Total de cuentas procesadas en el cierre
        /// </summary>
        public int TotalCuentasProcesadas { get; set; }

        /// <summary>
        /// ID del asiento de cierre generado (para cierre anual)
        /// </summary>
        public int? AsientoCierreId { get; set; }

        /// <summary>
        /// ID del asiento de apertura generado (para cierre anual)
        /// </summary>
        public int? AsientoAperturaId { get; set; }

        /// <summary>
        /// Utilidad o pérdida del ejercicio (para cierre anual)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ResultadoEjercicio { get; set; }

        /// <summary>
        /// Total de ingresos del período
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalIngresos { get; set; }

        /// <summary>
        /// Total de gastos del período
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalGastos { get; set; }

        /// <summary>
        /// Total de costos del período
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCostos { get; set; }

        /// <summary>
        /// Observaciones del cierre
        /// </summary>
        [MaxLength(1000)]
        public string Observaciones { get; set; }

        /// <summary>
        /// Indica si el cierre fue revertido
        /// </summary>
        public bool FueRevertido { get; set; }

        /// <summary>
        /// Fecha de reversión (si aplica)
        /// </summary>
        public DateTime? FechaReversion { get; set; }

        /// <summary>
        /// Usuario que revirtió el cierre
        /// </summary>
        [MaxLength(100)]
        public string UsuarioReversion { get; set; }

        /// <summary>
        /// Motivo de la reversión
        /// </summary>
        [MaxLength(500)]
        public string MotivoReversion { get; set; }

        /// <summary>
        /// Indica si el registro está activo
        /// </summary>
        public bool IsActive { get; set; } = true;

        // Navegación
        [ForeignKey("PeriodoContableId")]
        public virtual PeriodoContable PeriodoContable { get; set; }

        [ForeignKey("AsientoCierreId")]
        public virtual AsientoContable AsientoCierre { get; set; }

        [ForeignKey("AsientoAperturaId")]
        public virtual AsientoContable AsientoApertura { get; set; }

        public CierreContable()
        {
            Estado = EstadoCierre.Pendiente;
            IsActive = true;
        }
    }

    /// <summary>
    /// Tipos de cierre contable
    /// </summary>
    public enum TipoCierre
    {
        /// <summary>
        /// Cierre mensual (cálculo de saldos)
        /// </summary>
        Mensual = 1,

        /// <summary>
        /// Cierre anual (traslado de resultados)
        /// </summary>
        Anual = 2,

        /// <summary>
        /// Cierre de período especial
        /// </summary>
        Especial = 3
    }

    /// <summary>
    /// Estados del proceso de cierre
    /// </summary>
    public enum EstadoCierre
    {
        /// <summary>
        /// Cierre pendiente de ejecutar
        /// </summary>
        Pendiente = 1,

        /// <summary>
        /// Cierre en proceso
        /// </summary>
        EnProceso = 2,

        /// <summary>
        /// Cierre completado exitosamente
        /// </summary>
        Completado = 3,

        /// <summary>
        /// Cierre con errores
        /// </summary>
        Error = 4,

        /// <summary>
        /// Cierre revertido
        /// </summary>
        Revertido = 5
    }
}
