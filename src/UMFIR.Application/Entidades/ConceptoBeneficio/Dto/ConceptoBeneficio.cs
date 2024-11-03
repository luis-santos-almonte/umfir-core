using System;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;

namespace UMFIR.Entidades.ConceptoBeneficio.Dto
{
    [AutoMapTo(typeof(ConceptoBeneficios))]
    public class ConceptoBeneficioDto : EntityDto<int>
    {
        public string Descripcion { get; set; }
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
        public bool AplicaAlSalario { get; set; }
        public bool VisibleVoucherEmpleado { get; set; }
        public bool DespuesImpuestos { get; set; }
        public bool EsFijo { get; set; }
        public DateOnly Inicio { get; set; }
        public DateOnly Fin { get; set; }
        public bool IsActive { get; set; }
    }
}
