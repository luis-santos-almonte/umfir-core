using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.CalidadAseguramientoNs
{
    [Table("MedicionCalidad")]
    public class MedicionCalidad : Entity<int>
    {
        public int IndicadorCalidadId { get; set; }
        public DateTime FechaMedicion { get; set; }
        public string PeriodoMedicion { get; set; } // 2024-01, 2024-Q1, 2024-01-15
        public decimal ValorNumerador { get; set; }
        public decimal ValorDenominador { get; set; }
        public decimal ValorCalculado { get; set; }
        public string UnidadResultado { get; set; }
        public string EstatusResultado { get; set; } // Cumple, No Cumple, En Riesgo
        public string VariacionAnterior { get; set; } // Mejora, Empeora, Sin Cambio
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
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool IsActive { get; set; }
        public int TenantId { get; set; }
    }
}