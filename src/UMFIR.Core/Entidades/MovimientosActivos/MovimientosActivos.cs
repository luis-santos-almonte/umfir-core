using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using UMFIR.Entidades.ActivoFijo;

namespace UMFIR.Entidades.MovimientoActivo
{
    [Table("MovimientosActivos")]
    public class MovimientosActivos : Entity<int>
    {
        public int IDActivo { get; set; }
        public DateTime Fecha { get; set; }
        public decimal MontoDepreciado { get; set; }
        public int CurrentYear { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
        public virtual ActivosFijos Activo { get; set; }
    }
}
