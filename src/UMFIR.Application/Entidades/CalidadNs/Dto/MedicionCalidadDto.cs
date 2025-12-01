using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using UMFIR.Entidades.CalidadAseguramientoNs;

namespace UMFIR.Entidades.CalidadNs.Dto
{
    [AutoMapFrom(typeof(MedicionCalidad))]
    [AutoMapTo(typeof(MedicionCalidad))]
    public class MedicionCalidadDto : EntityDto<int>
    {
        public int IndicadorCalidadId { get; set; }
        public DateTime FechaMedicion { get; set; }
        public string PeriodoMedicion { get; set; }
        public decimal ValorNumerador { get; set; }
        public decimal ValorDenominador { get; set; }
        public decimal ValorCalculado { get; set; }
        public string UnidadResultado { get; set; }
        public string EstatusResultado { get; set; }
        public string VariacionAnterior { get; set; }
        public decimal? PorcentajeVariacion { get; set; }
        public string AnalisisTendencia { get; set; }
        public string AccionesRequeridas { get; set; }
        public string ResponsableAccion { get; set; }
        public DateTime? FechaAccion { get; set; }
        public string ObservacionesMedicion { get; set; }
        public string MetodologiaAplicada { get; set; }
        public string FuenteDatosUtilizada { get; set; }
        public bool DatoValidado { get; set; }
        public string ValidadoPor { get; set; }
        public DateTime? FechaValidacion { get; set; }
        public string DepartamentoResponsable { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool IsActive { get; set; }

        // Propiedades de navegacion
        public string NombreIndicador { get; set; }
    }

    public class CreateMedicionCalidadDto
    {
        public int IndicadorCalidadId { get; set; }
        public DateTime FechaMedicion { get; set; }
        public string PeriodoMedicion { get; set; }
        public decimal ValorNumerador { get; set; }
        public decimal ValorDenominador { get; set; }
        public string ObservacionesMedicion { get; set; }
        public string MetodologiaAplicada { get; set; }
        public string FuenteDatosUtilizada { get; set; }
        public string DepartamentoResponsable { get; set; }
    }

    public class PagedMedicionCalidadResultRequestDto : PagedResultRequestDto
    {
        public int? IndicadorCalidadId { get; set; }
        public string EstatusResultado { get; set; }
        public string PeriodoMedicion { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public bool? DatoValidado { get; set; }
    }
}
