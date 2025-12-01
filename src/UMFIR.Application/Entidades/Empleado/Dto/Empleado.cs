using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;

namespace UMFIR.Entidades.Empleado.Dto
{
    [AutoMapTo(typeof(Empleados))]
    public class EmpleadoDto : EntityDto<int>
    {
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public decimal Salario { get; set; }
        public int RegularidadPago { get; set; }
        public string DNI { get; set; }
        public DateOnly FechaContratacion { get; set; }
        public bool IsActive { get; set; }
    }
}