using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using System.Collections.Generic;
using UMFIR.Entidades.ComprobanteDetalle;

namespace UMFIR.Entidades.Comprobante.Dto
{
    [AutoMapTo(typeof(Comprobantes))]
    public class ComprobanteDto : EntityDto<int>
    {
        public string TipoComprobante { get; set; }
        public string Constante { get; set; }
        public int Digitos { get; set; }
        public int Inicio { get; set; }
        public int Fin { get; set; }
        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaFin { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<ComprobantesDetalles> ComprobantesDetalles { get; set; }
    }
}