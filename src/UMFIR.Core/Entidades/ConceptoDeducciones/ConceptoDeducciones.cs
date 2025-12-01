using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ConceptoDeduccion
{
    [Table("ConceptoDeducciones")]
    public class ConceptoDeducciones : Entity<int>
    {
        // Campos existentes
        public string Descripcion { get; set; }
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
        public bool AplicaAlSalario { get; set; }
        public bool VisibleVoucherEmpleado { get; set; }
        public bool DespuesImpuestos { get; set; }
        public bool EsFijo { get; set; }
        
        // Campos específicos para aportes TSS según Ley 87-01
        /// <summary>
        /// Indica si es aporte AFP (Administradora de Fondos de Pensiones) - 2.87% empleado + 7.10% empleador
        /// </summary>
        public bool EsAporteAFP { get; set; } = false;
        
        /// <summary>
        /// Indica si es aporte SFS (Seguro Familiar de Salud) - 3.04% empleado + 7.09% empleador
        /// </summary>
        public bool EsAporteSFS { get; set; } = false;
        
        /// <summary>
        /// Indica si es aporte SRL (Seguro de Riesgos Laborales) - 1.2% empleador (varía según riesgo)
        /// </summary>
        public bool EsAporteSRL { get; set; } = false;
        
        /// <summary>
        /// Indica si es aporte INFOTEP - 1% empleador sobre nómina total
        /// </summary>
        public bool EsAporteINFOTEP { get; set; } = false;
        
        /// <summary>
        /// Tipo de TSS específico para control: AFP_EMPLEADO, AFP_EMPLEADOR, SFS_EMPLEADO, etc.
        /// </summary>
        public string TipoTSS { get; set; }
        
        /// <summary>
        /// Porcentaje específico según tipo de riesgo para SRL (1.2%, 2.4%, 3.6%)
        /// </summary>
        public decimal? PorcentajeRiesgoSRL { get; set; }
        
        /// <summary>
        /// Indica si aplica tope máximo TSS (20 salarios mínimos nacionales)
        /// </summary>
        public bool AplicaTopeTSS { get; set; } = true;
        
        /// <summary>
        /// Código de concepto para reportes TSS (SUIR)
        /// </summary>
        public string CodigoTSS { get; set; }
        
        /// <summary>
        /// Código de concepto para reportes DGII
        /// </summary>
        public string CodigoDGII { get; set; }
        
        /// <summary>
        /// Categoría de deducción: TSS, IMPUESTO, PRESTAMO, VOLUNTARIO, JUDICIAL
        /// </summary>
        public string CategoriaDeduccion { get; set; }
        
        /// <summary>
        /// Orden de prioridad en descuentos (1 = más prioritario)
        /// Según Art. 47 Código de Trabajo: límite 20% del salario
        /// </summary>
        public int OrdenPrioridad { get; set; } = 999;
        
        /// <summary>
        /// Indica si requiere autorización escrita del empleado
        /// </summary>
        public bool RequiereAutorizacion { get; set; } = true;
        
        /// <summary>
        /// Porcentaje máximo que puede descontarse del salario para este concepto
        /// </summary>
        public decimal? PorcentajeMaximoDescuento { get; set; }
        
        // Campos del sistema
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public DateOnly Inicio { get; set; }
        public DateOnly Fin { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
        
        // Propiedades calculadas
        [NotMapped]
        public bool EsAporteTSS => EsAporteAFP || EsAporteSFS || EsAporteSRL || EsAporteINFOTEP;
        
        [NotMapped]
        public bool RequiereCalculoEspecial => EsAporteTSS || CategoriaDeduccion == "IMPUESTO";
        
        [NotMapped]
        public decimal PorcentajeTotal => EsAporteTSS ? CalcularPorcentajeTSSCompleto() : Porcentaje;
        
        /// <summary>
        /// Calcula el porcentaje total TSS (empleado + empleador) según el tipo
        /// </summary>
        private decimal CalcularPorcentajeTSSCompleto()
        {
            if (EsAporteAFP) return 9.97m; // 2.87% + 7.10%
            if (EsAporteSFS) return 10.13m; // 3.04% + 7.09%
            if (EsAporteSRL) return PorcentajeRiesgoSRL ?? 1.2m; // Solo empleador
            if (EsAporteINFOTEP) return 1.0m; // Solo empleador
            return Porcentaje;
        }
    }
    
    /// <summary>
    /// Constantes para tipos TSS según legislación dominicana
    /// </summary>
    public static class TiposTSS
    {
        // AFP - Administradora de Fondos de Pensiones
        public const string AFP_EMPLEADO = "AFP_EMPLEADO"; // 2.87%
        public const string AFP_EMPLEADOR = "AFP_EMPLEADOR"; // 7.10%
        
        // SFS - Seguro Familiar de Salud
        public const string SFS_EMPLEADO = "SFS_EMPLEADO"; // 3.04%
        public const string SFS_EMPLEADOR = "SFS_EMPLEADOR"; // 7.09%
        
        // SRL - Seguro de Riesgos Laborales
        public const string SRL_BAJO = "SRL_BAJO"; // 1.2%
        public const string SRL_MEDIO = "SRL_MEDIO"; // 2.4%
        public const string SRL_ALTO = "SRL_ALTO"; // 3.6%
        
        // INFOTEP
        public const string INFOTEP = "INFOTEP"; // 1%
    }
    
    /// <summary>
    /// Porcentajes TSS vigentes según Ley 87-01
    /// </summary>
    public static class PorcentajesTSS
    {
        // AFP
        public const decimal AFP_EMPLEADO = 2.87m;
        public const decimal AFP_EMPLEADOR = 7.10m;
        public const decimal AFP_TOTAL = 9.97m;
        
        // SFS
        public const decimal SFS_EMPLEADO = 3.04m;
        public const decimal SFS_EMPLEADOR = 7.09m;
        public const decimal SFS_TOTAL = 10.13m;
        
        // SRL
        public const decimal SRL_RIESGO_BAJO = 1.2m;
        public const decimal SRL_RIESGO_MEDIO = 2.4m;
        public const decimal SRL_RIESGO_ALTO = 3.6m;
        
        // INFOTEP
        public const decimal INFOTEP = 1.0m;
        
        // TOTAL EMPLEADO
        public const decimal TOTAL_EMPLEADO = AFP_EMPLEADO + SFS_EMPLEADO; // 5.91%
        
        // TOTAL EMPLEADOR (con riesgo bajo)
        public const decimal TOTAL_EMPLEADOR_MINIMO = AFP_EMPLEADOR + SFS_EMPLEADOR + SRL_RIESGO_BAJO + INFOTEP; // 16.39%
    }
}
