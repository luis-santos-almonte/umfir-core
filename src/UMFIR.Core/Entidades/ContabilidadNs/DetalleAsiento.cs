using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Entidad que representa una línea de detalle de un asiento contable
    /// </summary>
    [Table("DetallesAsiento")]
    public class DetalleAsiento : CreationAuditedEntity<int>, IMayHaveTenant
    {
        /// <summary>
        /// Tenant Id para soporte multi-tenancy
        /// </summary>
        public int? TenantId { get; set; }

        /// <summary>
        /// ID del asiento contable padre
        /// </summary>
        [Required]
        public int AsientoContableId { get; set; }

        /// <summary>
        /// ID de la cuenta contable afectada
        /// </summary>
        [Required]
        public int CuentaContableId { get; set; }

        /// <summary>
        /// Número de línea dentro del asiento (para ordenamiento)
        /// </summary>
        public int NumeroLinea { get; set; }

        /// <summary>
        /// Monto al débito
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Debito { get; set; }

        /// <summary>
        /// Monto al crédito
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Credito { get; set; }

        /// <summary>
        /// Descripción específica del movimiento
        /// </summary>
        [MaxLength(500)]
        public string Descripcion { get; set; }

        /// <summary>
        /// ID del centro de costo (opcional)
        /// </summary>
        public int? CentroCostoId { get; set; }

        /// <summary>
        /// ID del proyecto (opcional, para control de costos por proyecto)
        /// </summary>
        public int? ProyectoId { get; set; }

        /// <summary>
        /// Referencia al tercero relacionado (cliente, proveedor, empleado)
        /// </summary>
        public int? TerceroId { get; set; }

        /// <summary>
        /// Tipo de tercero (CLIENTE, PROVEEDOR, EMPLEADO, SEGURO)
        /// </summary>
        [MaxLength(20)]
        public string TipoTercero { get; set; }

        /// <summary>
        /// Nombre del tercero (desnormalizado para reportes)
        /// </summary>
        [MaxLength(200)]
        public string NombreTercero { get; set; }

        /// <summary>
        /// Documento de referencia adicional
        /// </summary>
        [MaxLength(50)]
        public string DocumentoReferencia { get; set; }

        /// <summary>
        /// Indica si el registro está activo
        /// </summary>
        public bool IsActive { get; set; } = true;

        // Navegación
        [ForeignKey("AsientoContableId")]
        public virtual AsientoContable AsientoContable { get; set; }

        [ForeignKey("CuentaContableId")]
        public virtual CuentaContable CuentaContable { get; set; }

        [ForeignKey("CentroCostoId")]
        public virtual CentroCosto CentroCosto { get; set; }

        public DetalleAsiento()
        {
            IsActive = true;
        }
    }

    /// <summary>
    /// Tipos de tercero para detalles de asiento
    /// </summary>
    public static class TipoTerceroContable
    {
        public const string Cliente = "CLIENTE";
        public const string Proveedor = "PROVEEDOR";
        public const string Empleado = "EMPLEADO";
        public const string Seguro = "SEGURO";
        public const string Paciente = "PACIENTE";
    }
}
