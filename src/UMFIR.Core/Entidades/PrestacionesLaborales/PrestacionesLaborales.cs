using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.PrestacionesLaborales
{
    /// <summary>
    /// Entidad para manejar prestaciones laborales obligatorias según legislación dominicana
    /// - Regalía Pascual (Salario de Navidad)
    /// - Vacaciones acumuladas
    /// - Cesantía acumulada
    /// </summary>
    [Table("PrestacionesLaborales")]
    public class PrestacionesLaborales : FullAuditedEntity<long>
    {
        /// <summary>
        /// ID del empleado
        /// </summary>
        public int EmpleadoId { get; set; }
        
        /// <summary>
        /// Año fiscal de las prestaciones
        /// </summary>
        public int Año { get; set; }
        
        /// <summary>
        /// Mes hasta el cual se han calculado las prestaciones
        /// </summary>
        public int MesCalculado { get; set; }
        
        // REGALÍA PASCUAL (Salario de Navidad)
        /// <summary>
        /// Monto acumulado de regalía pascual (1/12 del salario anual)
        /// </summary>
        public decimal RegaliaPascualAcumulada { get; set; } = 0;
        
        /// <summary>
        /// Meses trabajados para cálculo de regalía
        /// </summary>
        public int MesesTrabajadosRegalia { get; set; } = 0;
        
        /// <summary>
        /// Indica si la regalía fue pagada en el año
        /// </summary>
        public bool RegaliaPagada { get; set; } = false;
        
        /// <summary>
        /// Fecha de pago de regalía (debe ser antes del 20 de diciembre)
        /// </summary>
        public DateTime? FechaPagoRegalia { get; set; }
        
        // VACACIONES
        /// <summary>
        /// Días de vacaciones acumulados (14 días mínimo después de 1 año)
        /// </summary>
        public decimal DiasVacacionesAcumulados { get; set; } = 0;
        
        /// <summary>
        /// Monto en dinero de vacaciones acumuladas
        /// </summary>
        public decimal VacacionesAcumuladas { get; set; } = 0;
        
        /// <summary>
        /// Días de vacaciones disfrutados
        /// </summary>
        public decimal DiasVacacionesDisfrutados { get; set; } = 0;
        
        /// <summary>
        /// Días de vacaciones pendientes de disfrute
        /// </summary>
        [NotMapped]
        public decimal DiasVacacionesPendientes => DiasVacacionesAcumulados - DiasVacacionesDisfrutados;
        
        // CESANTÍA
        /// <summary>
        /// Monto acumulado de cesantía (23 días por año según antigüedad)
        /// </summary>
        public decimal CesantiaAcumulada { get; set; } = 0;
        
        /// <summary>
        /// Días de cesantía por año según antigüedad del empleado
        /// - Menos de 3 años: 6 días por año
        /// - 3 a 5 años: 13 días por año  
        /// - Más de 5 años: 23 días por año
        /// </summary>
        public int DiasCesantiaPorAño { get; set; } = 6;
        
        // PREAVISO
        /// <summary>
        /// Días de preaviso según antigüedad
        /// - Menos de 3 meses: 7 días
        /// - 3 meses a 1 año: 14 días
        /// - Más de 1 año: 28 días
        /// </summary>
        public int DiasPreaviso { get; set; } = 7;
        
        /// <summary>
        /// Monto acumulado de preaviso
        /// </summary>
        public decimal PreavisoAcumulado { get; set; } = 0;
        
        // CÁLCULOS AUXILIARES
        /// <summary>
        /// Salario base usado para cálculos (promedio últimos 12 meses)
        /// </summary>
        public decimal SalarioBasePrestaciones { get; set; } = 0;
        
        /// <summary>
        /// Promedio de comisiones y bonos últimos 12 meses
        /// </summary>
        public decimal PromedioComisionesBonos { get; set; } = 0;
        
        /// <summary>
        /// Fecha de último cálculo de prestaciones
        /// </summary>
        public DateTime FechaUltimoCalculo { get; set; }
        
        /// <summary>
        /// Observaciones sobre las prestaciones
        /// </summary>
        public string Observaciones { get; set; }
        
        /// <summary>
        /// Estado de las prestaciones: Vigente, Liquidada, Suspendida
        /// </summary>
        public string Estado { get; set; } = "Vigente";
        
        // Relación con empleado
        [ForeignKey("EmpleadoId")]
        public virtual Empleado.Empleados Empleado { get; set; }
    }
    
    /// <summary>
    /// Enumeración para estados de prestaciones
    /// </summary>
    public enum EstadoPrestaciones
    {
        Vigente,
        Liquidada,
        Suspendida,
        Calculada
    }
    
    /// <summary>
    /// Enumeración para tipos de prestación
    /// </summary>
    public enum TipoPrestacion
    {
        RegaliaPascual,
        Vacaciones,
        Cesantia,
        Preaviso
    }
}