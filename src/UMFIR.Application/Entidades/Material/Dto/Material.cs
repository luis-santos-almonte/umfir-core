using System;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;

namespace UMFIR.Entidades.Material.Dto
{
    [AutoMapTo(typeof(Materiales))]
    public class MaterialDto : EntityDto<int>
    {
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public decimal Stock { get; set; }
        public bool AplicaStock { get; set; }
        public bool IsActive { get; set; }
    }
}