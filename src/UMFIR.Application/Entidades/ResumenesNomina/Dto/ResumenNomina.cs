using System;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using UMFIR.Entidades.Empleado;
using UMFIR.Entidades.ResumenesNomina;

namespace UMFIR.Entidades.ResumenesNomina.Dto
{
    [AutoMapTo(typeof(ResumenesNomina))]
    public class ResumenNominaDto : EntityDto<int>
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
        public bool IsActive { get; set; }
        public virtual Empleados Empleado { get; set; }
    }
}