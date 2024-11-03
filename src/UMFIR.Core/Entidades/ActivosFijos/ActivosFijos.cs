using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Entities;
using UMFIR.Entidades.GrupoActivo;

namespace UMFIR.Entidades.ActivoFijo
{
    [Table("ActivosFijos")]
    public class ActivosFijos : Entity<int>
    {
        public string Descripcion { get; set; }
        public int IDGrupo { get; set; }
        public decimal Precio { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Total { get; set; }
        public decimal MontoDepreciadoAcumulado { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
        public virtual GruposActivos GruposActivos { get; set; }
    }
}
