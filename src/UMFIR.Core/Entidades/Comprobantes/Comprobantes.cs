using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Entities;
using UMFIR.Entidades.ComprobanteDetalle;

namespace UMFIR.Entidades.Comprobante
{
    [Table("Comprobantes")]
    public class Comprobantes : Entity<int>
    {
        public string TipoComprobante { get; set; }
        public string Constante { get; set; }
        public int Digitos { get; set; }
        public int Inicio { get; set; }
        public int Fin { get; set; }
        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaFin { get; set; }
        public bool IsActive { get; set; }
        public int TenantId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
        public virtual ICollection<ComprobantesDetalles> ComprobantesDetalles { get; set; }
    }
}
