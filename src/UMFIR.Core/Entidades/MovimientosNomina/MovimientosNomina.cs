using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Entities;

namespace UMFIR.Entidades.MovimientosNomina
{
    [Table("MovimientosNomina")]
    public class MovimientosNomina : Entity<int>
    {
        public int IDEmpleado { get; set; }
        public int IDConceptoIngreso { get; set; }
        public int IDConceptoDeduccion{ get; set; }
        public int IDConceptoBeneficio{ get; set; }
        public int IDConceptoISR { get; set; }
        public int IDConceptoPrestamo { get; set; }
        public int IDResumenNomina { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Importe { get; set; }
        public string Estado { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
        public virtual Empleado.Empleados Empleado { get; set; }
        public virtual ConceptoIngreso.ConceptoIngresos ConceptoIngreso { get; set; }
        public virtual ConceptoDeduccion.ConceptoDeducciones ConceptoDeduccion { get; set; }
        public virtual ConceptoBeneficio.ConceptoBeneficios ConceptoBeneficio { get; set; }
        public virtual ConceptoISR.ConceptoISR ConceptoISR { get; set; }
        public virtual ConceptoPrestamo.ConceptoPrestamos ConceptoPrestamo { get; set; }
    }
}
