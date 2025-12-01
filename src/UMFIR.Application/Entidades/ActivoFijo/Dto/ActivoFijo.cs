using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using UMFIR.Entidades.GrupoActivo;

namespace UMFIR.Entidades.ActivoFijo.Dto
{
    [AutoMapTo(typeof(ActivosFijos))]
    public class ActivoFijoDto : EntityDto<int>
    {
        public string Descripcion { get; set; }
        public int IDGrupo { get; set; }
        public decimal Precio { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Total { get; set; }
        public decimal MontoDepreciadoAcumulado { get; set; }
        public DateTime FechaIngreso { get; set; }
        public bool IsActive { get; set; }
        public virtual GruposActivos GruposActivos { get; set; }
    }
}