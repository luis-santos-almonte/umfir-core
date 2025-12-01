using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Entidad que representa un período contable (mes/año)
    /// </summary>
    [Table("PeriodosContables")]
    public class PeriodoContable : FullAuditedEntity<int>, IMayHaveTenant
    {
        /// <summary>
        /// Tenant Id para soporte multi-tenancy
        /// </summary>
        public int? TenantId { get; set; }

        /// <summary>
        /// Año del período contable
        /// </summary>
        [Required]
        public int Anio { get; set; }

        /// <summary>
        /// Mes del período contable (1-12)
        /// </summary>
        [Required]
        public int Mes { get; set; }

        /// <summary>
        /// Nombre descriptivo del período (ej: "Enero 2024")
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; }

        /// <summary>
        /// Fecha de inicio del período
        /// </summary>
        [Required]
        public DateTime FechaInicio { get; set; }

        /// <summary>
        /// Fecha de fin del período
        /// </summary>
        [Required]
        public DateTime FechaFin { get; set; }

        /// <summary>
        /// Estado del período
        /// </summary>
        public EstadoPeriodo Estado { get; set; }

        /// <summary>
        /// Fecha en que se cerró el período
        /// </summary>
        public DateTime? FechaCierre { get; set; }

        /// <summary>
        /// Usuario que realizó el cierre
        /// </summary>
        [MaxLength(100)]
        public string UsuarioCierre { get; set; }

        /// <summary>
        /// Fecha en que se reabrió el período (si aplica)
        /// </summary>
        public DateTime? FechaReapertura { get; set; }

        /// <summary>
        /// Usuario que reabrió el período
        /// </summary>
        [MaxLength(100)]
        public string UsuarioReapertura { get; set; }

        /// <summary>
        /// Motivo de la reapertura
        /// </summary>
        [MaxLength(500)]
        public string MotivoReapertura { get; set; }

        /// <summary>
        /// Indica si es el período actual activo
        /// </summary>
        public bool EsPeriodoActual { get; set; }

        /// <summary>
        /// Observaciones del período
        /// </summary>
        [MaxLength(1000)]
        public string Observaciones { get; set; }

        /// <summary>
        /// Indica si el registro está activo
        /// </summary>
        public bool IsActive { get; set; } = true;

        // Navegación
        public virtual ICollection<AsientoContable> Asientos { get; set; }
        public virtual ICollection<SaldoCuenta> Saldos { get; set; }
        public virtual ICollection<CierreContable> Cierres { get; set; }

        public PeriodoContable()
        {
            Asientos = new List<AsientoContable>();
            Saldos = new List<SaldoCuenta>();
            Cierres = new List<CierreContable>();
            Estado = EstadoPeriodo.Abierto;
            IsActive = true;
        }
    }

    /// <summary>
    /// Estados posibles de un período contable
    /// </summary>
    public enum EstadoPeriodo
    {
        /// <summary>
        /// Período abierto para recibir movimientos
        /// </summary>
        Abierto = 1,

        /// <summary>
        /// Período en proceso de cierre
        /// </summary>
        EnCierre = 2,

        /// <summary>
        /// Período cerrado, no permite movimientos
        /// </summary>
        Cerrado = 3,

        /// <summary>
        /// Período reabierto temporalmente
        /// </summary>
        Reabierto = 4
    }
}
