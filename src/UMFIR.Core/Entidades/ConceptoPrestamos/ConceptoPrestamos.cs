using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Entities;
using UMFIR.Entidades.Empleado;

namespace UMFIR.Entidades.ConceptoPrestamo
{
    [Table("ConceptoPrestamos")]
    public class ConceptoPrestamos : Entity<int>
    {
        public int IDEmpleado { get; set; }
        public virtual Empleados Empleado { get; set; }
        public string Descripcion { get; set; }
        public decimal MontoPrestado { get; set; }
        public decimal MontoRestante { get; set; }
        public decimal MontoCuota { get; set; }
        public decimal PorcentajeCuota { get; set; }
        public bool AplicaAlSalario { get; set; }
        public bool VisibleVoucherEmpleado { get; set; }
        public bool DespuesImpuestos { get; set; }
        public bool EsFijo { get; set; }
        public bool IsActive { get; set; }
        public DateOnly Inicio { get; set; }
        public DateOnly Fin { get; set; }
        public int TenantId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
    }
}