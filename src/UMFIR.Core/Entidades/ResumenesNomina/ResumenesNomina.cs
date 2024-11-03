using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFIR.Entidades.ResumenesNomina
{
    [Table("ResumenesNomina")]
    public class ResumenesNomina : Entity<int>
    {
        public int IDEmpleado { get; set; }
        public decimal MontoIngresos { get; set; }
        public decimal MontoIngresosTSS { get; set; }
        public decimal MontoDeducciones { get; set; }
        public decimal MontoBeneficios { get; set; }
        public decimal MontoPrestamos { get; set; }
        public decimal MontoISR { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
        public virtual Empleado.Empleados Empleado { get; set; }
    }
}
