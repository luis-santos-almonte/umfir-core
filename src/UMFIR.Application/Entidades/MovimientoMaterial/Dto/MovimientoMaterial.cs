using System;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using UMFIR.Entidades.Material;
using UMFIR.Entidades.Material.Dto;
using UMFIR.Entidades.MovimientoMaterial;

namespace UMFIR.Entidades.MovimientoMaterial.Dto
{
    [AutoMapTo(typeof(MovimientosMateriales))]
    public class MovimientoMaterialDto : EntityDto<int>
    {
        public int IDMaterial { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Total { get; set; }
        public string TipoMovimiento { get; set; }
        public bool IsActive { get; set; }
        public virtual Materiales Material { get; set; }
    }
}