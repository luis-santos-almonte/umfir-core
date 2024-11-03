using System;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using UMFIR.Entidades.ActivoFijo;
using UMFIR.Entidades.MovimientoActivo;

namespace UMFIR.Entidades.MovimientoActivo.Dto
{
    [AutoMapTo(typeof(MovimientosActivos))]
    public class MovimientoActivoDto : EntityDto<int>
    {
        public int IDActivo { get; set; }
        public DateTime Fecha { get; set; }
        public decimal MontoDepreciado { get; set; }
        public int CurrentYear { get; set; }
        public bool IsActive { get; set; }
        public virtual ActivosFijos Activo { get; set; }
    }
}