using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.CuentasPorCobrarNs
{
    /// <summary>
    /// Entidad que representa un pago realizado por un seguro médico sobre una autorización
    /// </summary>
    [Table("PagoSeguro")]
    public class PagoSeguro : FullAuditedEntity, IMayHaveTenant
    {
        /// <summary>
        /// Tenant Id para soporte multi-tenancy
        /// </summary>
        public int? TenantId { get; set; }

        /// <summary>
        /// ID de la autorización médica asociada
        /// </summary>
        [Required]
        public int IdAutorizacion { get; set; }

        /// <summary>
        /// Número de autorización médica (desnormalizado para queries rápidas)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string NoAutorizacion { get; set; }

        /// <summary>
        /// ID del seguro médico que realizó el pago
        /// </summary>
        [Required]
        public int IdSeguro { get; set; }

        /// <summary>
        /// Monto pagado por el seguro en la moneda local (RD$)
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoPagado { get; set; }

        /// <summary>
        /// Fecha en que se realizó el pago
        /// </summary>
        [Required]
        public DateTime FechaPago { get; set; }

        /// <summary>
        /// Número de referencia o transacción del pago
        /// </summary>
        [MaxLength(100)]
        public string ReferenciaPago { get; set; }

        /// <summary>
        /// Notas o comentarios adicionales sobre el pago
        /// </summary>
        public string Observaciones { get; set; }

        /// <summary>
        /// Nombre del archivo Excel/CSV de donde se importó el pago (si aplica)
        /// </summary>
        [MaxLength(255)]
        public string ArchivoOrigen { get; set; }

        /// <summary>
        /// Nombre del usuario que registró el pago manualmente (si aplica)
        /// </summary>
        [MaxLength(100)]
        public string UsuarioRegistro { get; set; }

        // Navegación (opcional - descomentar si tienes las entidades relacionadas)
        /*
        [ForeignKey("IdAutorizacion")]
        public virtual Autorizacion Autorizacion { get; set; }

        [ForeignKey("IdSeguro")]
        public virtual Seguro Seguro { get; set; }
        */
    }
}
