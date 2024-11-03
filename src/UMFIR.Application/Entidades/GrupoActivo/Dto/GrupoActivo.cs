using System;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;

namespace UMFIR.Entidades.GrupoActivo.Dto
{
    [AutoMapTo(typeof(GruposActivos))]
    public class GrupoActivoDto : EntityDto<int>
    {
        public string Nombre { get; set; }
        public decimal PorcentajeDepreciacion { get; set; }
        public bool IsActive { get; set; }
    }
}