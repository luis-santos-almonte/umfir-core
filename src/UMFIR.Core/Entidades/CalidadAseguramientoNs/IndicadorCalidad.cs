using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.CalidadAseguramientoNs
{
    [Table("IndicadorCalidad")]
    public class IndicadorCalidad : Entity<int>
    {
        public string CodigoIndicador { get; set; }
        public string NombreIndicador { get; set; }
        public string Descripcion { get; set; }
        public string CategoriaIndicador { get; set; } // Estructura, Proceso, Resultado
        public string AreaAplicacion { get; set; } // Clinica, Administrativa, Financiera, Seguridad
        public string TipoMedicion { get; set; } // Porcentaje, Ratio, Promedio, Conteo
        public string Formula { get; set; }
        public decimal? MetaObjetivo { get; set; }
        public decimal? UmbralAceptable { get; set; }
        public decimal? UmbralCritico { get; set; }
        public string UnidadMedida { get; set; }
        public string FrecuenciaMedicion { get; set; } // Diaria, Semanal, Mensual, Trimestral, Anual
        public string ResponsableIndicador { get; set; }
        public string FuenteDatos { get; set; }
        public string MetodologiaCalculo { get; set; }
        public bool EstaActivo { get; set; }
        public DateTime FechaImplementacion { get; set; }
        public DateTime? FechaDiscontinuacion { get; set; }
        public string EstandarReferencia { get; set; } // Joint Commission, CMS, Local
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public int TenantId { get; set; }
    }
}