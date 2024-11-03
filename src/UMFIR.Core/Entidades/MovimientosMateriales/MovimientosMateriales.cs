using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Entities;
using UMFIR.Entidades.Material;

namespace UMFIR.Entidades.MovimientoMaterial
{
    [Table("MovimientosMateriales")]
    public class MovimientosMateriales : Entity<int>
    {
        public int IDMaterial { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Total { get; set; }
        public string TipoMovimiento { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
        public virtual Materiales Material { get; set; }
    }
}
  