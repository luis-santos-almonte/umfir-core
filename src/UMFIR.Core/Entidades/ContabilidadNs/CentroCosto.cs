using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Entidad que representa un centro de costo para control de gastos
    /// </summary>
    [Table("CentrosCosto")]
    public class CentroCosto : FullAuditedEntity<int>, IMayHaveTenant
    {
        /// <summary>
        /// Tenant Id para soporte multi-tenancy
        /// </summary>
        public int? TenantId { get; set; }

        /// <summary>
        /// Código único del centro de costo
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string Codigo { get; set; }

        /// <summary>
        /// Nombre del centro de costo
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        /// <summary>
        /// Descripción del centro de costo
        /// </summary>
        [MaxLength(300)]
        public string Descripcion { get; set; }

        /// <summary>
        /// ID del centro de costo padre (para jerarquía)
        /// </summary>
        public int? CentroCostoPadreId { get; set; }

        /// <summary>
        /// Tipo de centro de costo
        /// </summary>
        public TipoCentroCosto Tipo { get; set; }

        /// <summary>
        /// Responsable del centro de costo
        /// </summary>
        [MaxLength(100)]
        public string Responsable { get; set; }

        /// <summary>
        /// Presupuesto asignado al centro de costo
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal PresupuestoAsignado { get; set; }

        /// <summary>
        /// Indica si el registro está activo
        /// </summary>
        public bool IsActive { get; set; } = true;

        // Navegación
        [ForeignKey("CentroCostoPadreId")]
        public virtual CentroCosto CentroCostoPadre { get; set; }

        public virtual ICollection<CentroCosto> CentrosCostoHijos { get; set; }

        public virtual ICollection<DetalleAsiento> DetallesAsiento { get; set; }

        public CentroCosto()
        {
            CentrosCostoHijos = new List<CentroCosto>();
            DetallesAsiento = new List<DetalleAsiento>();
            IsActive = true;
        }
    }

    /// <summary>
    /// Tipos de centro de costo
    /// </summary>
    public enum TipoCentroCosto
    {
        /// <summary>
        /// Centro de costo administrativo
        /// </summary>
        Administrativo = 1,

        /// <summary>
        /// Centro de costo operativo (servicios médicos)
        /// </summary>
        Operativo = 2,

        /// <summary>
        /// Centro de costo de ventas
        /// </summary>
        Ventas = 3,

        /// <summary>
        /// Centro de costo por departamento
        /// </summary>
        Departamento = 4,

        /// <summary>
        /// Centro de costo por proyecto
        /// </summary>
        Proyecto = 5
    }
}
