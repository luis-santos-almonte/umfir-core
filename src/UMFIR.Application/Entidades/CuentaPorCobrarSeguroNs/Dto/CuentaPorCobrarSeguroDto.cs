using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using UMFIR.Entidades.ReclamosFacturacionNs;

namespace UMFIR.Entidades.CuentaPorCobrarSeguroNs.Dto
{
    [AutoMapFrom(typeof(CuentaPorCobrarSeguro))]
    [AutoMapTo(typeof(CuentaPorCobrarSeguro))]
    public class CuentaPorCobrarSeguroDto : EntityDto<int>
    {
        public int ReclamoSeguroId { get; set; }
        public int PacienteId { get; set; }
        public int SeguroId { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime FechaFactura { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal MontoOriginal { get; set; }
        public decimal MontoAdeudado { get; set; }
        public decimal MontoPagado { get; set; }
        public string EstadoCuenta { get; set; }
        public int DiasVencimiento { get; set; }
        public string RangoAntiguedad { get; set; }
        public string TipoPagador { get; set; }
        public string ContactoCobranza { get; set; }
        public DateTime? UltimaGestionCobranza { get; set; }
        public string AccionCobranza { get; set; }
        public string ObservacionesCobranza { get; set; }
        public bool EnProcesoLegal { get; set; }
        public string AgenciaCobranza { get; set; }
        public decimal? ComisionCobranza { get; set; }
        public bool RequiereAtencionEspecial { get; set; }
        public bool IsActive { get; set; }

        // Propiedades de navegacion para mostrar en UI
        public string NombrePaciente { get; set; }
        public string NombreSeguro { get; set; }
    }

    public class CreateCuentaPorCobrarSeguroDto
    {
        public int ReclamoSeguroId { get; set; }
        public int PacienteId { get; set; }
        public int SeguroId { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime FechaFactura { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal MontoOriginal { get; set; }
        public decimal MontoAdeudado { get; set; }
        public decimal MontoPagado { get; set; }
        public string EstadoCuenta { get; set; }
        public string TipoPagador { get; set; }
        public string ContactoCobranza { get; set; }
        public string ObservacionesCobranza { get; set; }
    }

    public class PagedCuentaPorCobrarSeguroResultRequestDto : PagedResultRequestDto
    {
        public int? SeguroId { get; set; }
        public int? PacienteId { get; set; }
        public string EstadoCuenta { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public bool? EnProcesoLegal { get; set; }
        public string RangoAntiguedad { get; set; }
    }
}
