using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Entities;
using UMFIR.Entidades.Comprobante;

namespace UMFIR.Entidades.ComprobanteDetalle
{
    [Table("ComprobantesDetalles")]
    public class ComprobantesDetalles : Entity<int>
    {
        public int IDComprobante { get; set; }
        public int Secuencia { get; set; }
        public string NumeroComprobante { get; set; }
        public string Estado { get; set; }
        public Nullable<DateTime> FechaImpresion { get; set; }
        public bool IsActive { get; set; }
        public int TenantId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
        public virtual Comprobantes Comprobante { get; set; }
    }
}
