using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Entities;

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
