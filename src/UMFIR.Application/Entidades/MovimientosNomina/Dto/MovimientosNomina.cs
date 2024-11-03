using System;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;

namespace UMFIR.Entidades.MovimientosNomina.Dto
{
    [AutoMapTo(typeof(MovimientosNomina))]
    public class MovimientosNominaDto : EntityDto<int>
    {
        public int IDEmpleado { get; set; }
        public int IDConceptoIngreso { get; set; }
        public int IDConceptoDeduccion { get; set; }
        public int IDConceptoBeneficio { get; set; }
        public int IDConceptoISR { get; set; }
        public int IDConceptoPrestamo { get; set; }
        public int IDResumenNomina { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Importe { get; set; }
        public string Estado { get; set; }
        public bool IsActive { get; set; }
        public virtual Empleado.Empleados Empleado { get; set; }
        public virtual ConceptoIngreso.ConceptoIngresos ConceptoIngreso { get; set; }
        public virtual ConceptoDeduccion.ConceptoDeducciones ConceptoDeduccion { get; set; }
        public virtual ConceptoBeneficio.ConceptoBeneficios ConceptoBeneficio { get; set; }
        public virtual ConceptoISR.ConceptoISR ConceptoISR { get; set; }
        public virtual ConceptoPrestamo.ConceptoPrestamos ConceptoPrestamo { get; set; }
    }
}