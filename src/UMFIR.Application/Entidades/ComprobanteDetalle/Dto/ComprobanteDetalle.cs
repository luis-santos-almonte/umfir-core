using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using UMFIR.Entidades.Comprobante;
using UMFIR.Entidades.ComprobanteDetalle;

namespace UMFIR.Entidades.ComprobanteDetalle.Dto
{
    [AutoMapTo(typeof(ComprobantesDetalles))]
    public class ComprobanteDetalleDto : EntityDto<int>
    {
        public int IDComprobante { get; set; }
        public int Secuencia { get; set; }
        public string NumeroComprobante { get; set; }
        public string Estado { get; set; }
        public Nullable<DateTime> FechaImpresion { get; set; }
        public bool IsActive { get; set; }
        public virtual Comprobantes Comprobante { get; set; }
    }
}