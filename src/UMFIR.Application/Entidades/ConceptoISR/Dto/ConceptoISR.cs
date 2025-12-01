using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;

namespace UMFIR.Entidades.ConceptoISR.Dto
{
    [AutoMapTo(typeof(ConceptoISR))]
    public class ConceptoISRDto : EntityDto<int>
    {
        public decimal MontoMinimo { get; set; }
        public decimal MontoMaximo { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal MontoFijo { get; set; }
        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaVencimiento { get; set; }
        public bool VisibleVoucherEmpleado { get; set; }
        public bool IsActive { get; set; }
    }
}
