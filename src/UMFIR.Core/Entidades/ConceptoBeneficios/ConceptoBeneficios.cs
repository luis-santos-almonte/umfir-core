    using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFIR.Entidades.ConceptoBeneficio
{
    [Table("ConceptoBeneficios")]
    public class ConceptoBeneficios : Entity<int>
    {
        public string Descripcion { get; set; }
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
        public bool AplicaAlSalario { get; set; }
        public bool VisibleVoucherEmpleado { get; set; }
        public bool DespuesImpuestos { get; set; }
        public bool EsFijo { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public DateOnly Inicio { get; set; }
        public DateOnly Fin { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
    }
}
