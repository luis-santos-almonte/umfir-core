using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using UMFIR.Entidades.CalidadAseguramientoNs;

namespace UMFIR.Entidades.CalidadNs.Dto
{
    [AutoMapFrom(typeof(IndicadorCalidad))]
    [AutoMapTo(typeof(IndicadorCalidad))]
    public class IndicadorCalidadDto : EntityDto<int>
    {
        public string CodigoIndicador { get; set; }
        public string NombreIndicador { get; set; }
        public string Descripcion { get; set; }
        public string CategoriaIndicador { get; set; }
        public string AreaAplicacion { get; set; }
        public string TipoMedicion { get; set; }
        public string Formula { get; set; }
        public decimal? MetaObjetivo { get; set; }
        public decimal? UmbralAceptable { get; set; }
        public decimal? UmbralCritico { get; set; }
        public string UnidadMedida { get; set; }
        public string FrecuenciaMedicion { get; set; }
        public string ResponsableIndicador { get; set; }
        public string FuenteDatos { get; set; }
        public string MetodologiaCalculo { get; set; }
        public bool EstaActivo { get; set; }
        public DateTime FechaImplementacion { get; set; }
        public DateTime? FechaDiscontinuacion { get; set; }
        public string EstandarReferencia { get; set; }
        public DateTime FechaCreacion { get; set; }
    }

    public class CreateIndicadorCalidadDto
    {
        public string CodigoIndicador { get; set; }
        public string NombreIndicador { get; set; }
        public string Descripcion { get; set; }
        public string CategoriaIndicador { get; set; }
        public string AreaAplicacion { get; set; }
        public string TipoMedicion { get; set; }
        public string Formula { get; set; }
        public decimal? MetaObjetivo { get; set; }
        public decimal? UmbralAceptable { get; set; }
        public decimal? UmbralCritico { get; set; }
        public string UnidadMedida { get; set; }
        public string FrecuenciaMedicion { get; set; }
        public string ResponsableIndicador { get; set; }
        public string FuenteDatos { get; set; }
        public string MetodologiaCalculo { get; set; }
        public DateTime FechaImplementacion { get; set; }
        public string EstandarReferencia { get; set; }
    }

    public class PagedIndicadorCalidadResultRequestDto : PagedResultRequestDto
    {
        public string CategoriaIndicador { get; set; }
        public string AreaAplicacion { get; set; }
        public string FrecuenciaMedicion { get; set; }
        public bool? EstaActivo { get; set; }
    }
}
