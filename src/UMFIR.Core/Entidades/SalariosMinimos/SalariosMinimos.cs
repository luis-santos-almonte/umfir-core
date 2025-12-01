using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.SalariosMinimos
{
    /// <summary>
    /// Entidad para gestionar salarios mínimos por sector según legislación dominicana
    /// Actualizada por resoluciones del Ministerio de Trabajo
    /// </summary>
    [Table("SalariosMinimos")]
    public class SalariosMinimos : FullAuditedEntity<long>
    {
        /// <summary>
        /// Sector económico (Nacional, Empresas Grandes, MIPYMES, Zona Franca, etc.)
        /// </summary>
        public string Sector { get; set; }
        
        /// <summary>
        /// Descripción detallada del sector
        /// </summary>
        public string DescripcionSector { get; set; }
        
        /// <summary>
        /// Monto del salario mínimo mensual
        /// </summary>
        public decimal SalarioMinimoMensual { get; set; }
        
        /// <summary>
        /// Monto del salario mínimo diario
        /// </summary>
        public decimal SalarioMinimoDiario { get; set; }
        
        /// <summary>
        /// Monto del salario mínimo por hora
        /// </summary>
        public decimal SalarioMinimoHora { get; set; }
        
        /// <summary>
        /// Fecha de vigencia desde
        /// </summary>
        public DateTime FechaVigenciaDesde { get; set; }
        
        /// <summary>
        /// Fecha de vigencia hasta
        /// </summary>
        public DateTime? FechaVigenciaHasta { get; set; }
        
        /// <summary>
        /// Número de resolución que establece el salario
        /// </summary>
        public string NumeroResolucion { get; set; }
        
        /// <summary>
        /// Organismo que emite la resolución (Ministerio de Trabajo, CNSS, etc.)
        /// </summary>
        public string OrganismoEmisor { get; set; }
        
        /// <summary>
        /// Indica si es el salario mínimo nacional general
        /// </summary>
        public bool EsSalarioNacional { get; set; } = false;
        
        /// <summary>
        /// Indica si está vigente actualmente
        /// </summary>
        public bool EstaVigente { get; set; } = true;
        
        /// <summary>
        /// Observaciones sobre el salario mínimo
        /// </summary>
        public string Observaciones { get; set; }
        
        /// <summary>
        /// Tipo de empleado al que aplica (Tiempo Completo, Medio Tiempo, Por Horas)
        /// </summary>
        public string TipoEmpleado { get; set; }
        
        /// <summary>
        /// Código del sector para referencias externas
        /// </summary>
        public string CodigoSector { get; set; }
        
        // Propiedades calculadas
        [NotMapped]
        public bool VigenteActualmente => 
            FechaVigenciaDesde <= DateTime.Now && 
            (!FechaVigenciaHasta.HasValue || FechaVigenciaHasta >= DateTime.Now) &&
            EstaVigente;
            
        [NotMapped]
        public decimal TopeMaximoTSS => SalarioMinimoMensual * 20; // 20 salarios mínimos
    }
    
    /// <summary>
    /// Datos maestros de sectores para salarios mínimos República Dominicana
    /// Basado en resoluciones vigentes 2024
    /// </summary>
    public static class SectoresSalarioMinimo
    {
        public const string NACIONAL = "NACIONAL";
        public const string EMPRESAS_GRANDES = "EMPRESAS_GRANDES";
        public const string MIPYMES = "MIPYMES";
        public const string ZONA_FRANCA = "ZONA_FRANCA";
        public const string SECTOR_PUBLICO = "SECTOR_PUBLICO";
        public const string CONSTRUCCION = "CONSTRUCCION";
        public const string AGRICULTURA = "AGRICULTURA";
        public const string TURISMO = "TURISMO";
        public const string DOMESTICO = "DOMESTICO";
        public const string TRANSPORTE = "TRANSPORTE";
    }
    
    /// <summary>
    /// Helper para montos vigentes 2024 (actualizar según resoluciones)
    /// </summary>
    public static class SalariosVigentes2024
    {
        // Montos vigentes desde enero 2024
        public const decimal SALARIO_NACIONAL_MENSUAL = 21000m;
        public const decimal EMPRESAS_GRANDES_MENSUAL = 25000m;
        public const decimal MIPYMES_MENSUAL = 23000m;
        public const decimal ZONA_FRANCA_MENSUAL = 24000m;
        
        // Cálculos automáticos
        public static decimal SalarioDiario(decimal mensual) => mensual / 30;
        public static decimal SalarioHora(decimal mensual) => mensual / 208; // 8 horas x 26 días
        public static decimal TopeMaximoTSS(decimal nacional) => nacional * 20;
    }
}