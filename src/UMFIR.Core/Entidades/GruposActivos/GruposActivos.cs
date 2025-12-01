using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.GrupoActivo
{
    [Table("GruposActivos")]
    public class GruposActivos : Entity<int>
    {
        public string Nombre { get; set; }
        public decimal PorcentajeDepreciacion { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
    }
}
