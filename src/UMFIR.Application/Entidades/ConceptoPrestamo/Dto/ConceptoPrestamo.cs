using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;

namespace UMFIR.Entidades.ConceptoPrestamo.Dto
{
    [AutoMapTo(typeof(ConceptoPrestamos))]
    public class ConceptoPrestamoDto : EntityDto<int>
    {
        public int IDEmpleado { get; set; }
        public string Descripcion { get; set; }
        public decimal MontoPrestado { get; set; }
        public decimal MontoRestante { get; set; }
        public decimal MontoCuota { get; set; }
        public decimal PorcentajeCuota { get; set; }
        public bool AplicaAlSalario { get; set; }
        public bool VisibleVoucherEmpleado { get; set; }
        public bool DespuesImpuestos { get; set; }
        public bool EsFijo { get; set; }
        public DateOnly Inicio { get; set; }
        public DateOnly Fin { get; set; }
        public bool IsActive { get; set; }
    }
}