using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.HorasExtras
{
    /// <summary>
    /// Entidad para gestión de horas extras según Art. 203 Código de Trabajo Dominicano
    /// - 35% adicional para las primeras 68 horas mensuales
    /// - 100% adicional después de 68 horas mensuales
    /// - Trabajo nocturno: 15% adicional (10pm-6am)
    /// - Trabajo dominical y feriados: 100% adicional si no es descanso compensatorio
    /// </summary>
    [Table("HorasExtras")]
    public class HorasExtras : FullAuditedEntity<long>
    {
        /// <summary>
        /// ID del empleado
        /// </summary>
        public int EmpleadoId { get; set; }
        
        /// <summary>
        /// Fecha de trabajo
        /// </summary>
        public DateTime FechaTrabajo { get; set; }
        
        /// <summary>
        /// Año y mes para agrupación de cálculos
        /// </summary>
        public int Año { get; set; }
        public int Mes { get; set; }
        
        // HORAS TRABAJADAS
        /// <summary>
        /// Horas normales trabajadas en el día (máximo 8)
        /// </summary>
        public decimal HorasNormales { get; set; } = 0;
        
        /// <summary>
        /// Horas extras diurnas (35% adicional hasta 68 horas mensuales)
        /// </summary>
        public decimal HorasExtrasDiurnas35 { get; set; } = 0;
        
        /// <summary>
        /// Horas extras diurnas (100% adicional después de 68 horas mensuales)
        /// </summary>
        public decimal HorasExtrasDiurnas100 { get; set; } = 0;
        
        /// <summary>
        /// Horas extras nocturnas (10pm-6am): 75% adicional (35% + 40% nocturno)
        /// </summary>
        public decimal HorasExtrasNocturnas { get; set; } = 0;
        
        /// <summary>
        /// Horas trabajadas en días feriados (100% adicional)
        /// </summary>
        public decimal HorasFeriado { get; set; } = 0;
        
        /// <summary>
        /// Horas trabajadas en domingo sin descanso compensatorio (100% adicional)
        /// </summary>
        public decimal HorasDominical { get; set; } = 0;
        
        // CÁLCULOS MONETARIOS
        /// <summary>
        /// Salario base por hora para cálculos
        /// </summary>
        public decimal SalarioPorHora { get; set; }
        
        /// <summary>
        /// Monto pagado por horas normales
        /// </summary>
        public decimal MontoHorasNormales { get; set; } = 0;
        
        /// <summary>
        /// Monto pagado por horas extras 35%
        /// </summary>
        public decimal MontoHorasExtras35 { get; set; } = 0;
        
        /// <summary>
        /// Monto pagado por horas extras 100%
        /// </summary>
        public decimal MontoHorasExtras100 { get; set; } = 0;
        
        /// <summary>
        /// Monto pagado por horas nocturnas
        /// </summary>
        public decimal MontoHorasNocturnas { get; set; } = 0;
        
        /// <summary>
        /// Monto pagado por horas feriados
        /// </summary>
        public decimal MontoHorasFeriado { get; set; } = 0;
        
        /// <summary>
        /// Monto pagado por horas dominicales
        /// </summary>
        public decimal MontoHorasDominical { get; set; } = 0;
        
        /// <summary>
        /// Total de horas trabajadas en el día
        /// </summary>
        [NotMapped]
        public decimal TotalHorasTrabajadas => 
            HorasNormales + HorasExtrasDiurnas35 + HorasExtrasDiurnas100 + 
            HorasExtrasNocturnas + HorasFeriado + HorasDominical;
        
        /// <summary>
        /// Total monetario del día
        /// </summary>
        [NotMapped]
        public decimal TotalMonetario => 
            MontoHorasNormales + MontoHorasExtras35 + MontoHorasExtras100 + 
            MontoHorasNocturnas + MontoHorasFeriado + MontoHorasDominical;
        
        // CONTROL Y VALIDACIONES
        /// <summary>
        /// Tipo de día: Normal, Feriado, Domingo, Nocturno
        /// </summary>
        public string TipoDia { get; set; }
        
        /// <summary>
        /// Indica si el domingo tiene descanso compensatorio
        /// </summary>
        public bool TieneDescansoCompensatorio { get; set; } = false;
        
        /// <summary>
        /// Hora de inicio de la jornada
        /// </summary>
        public TimeSpan? HoraInicio { get; set; }
        
        /// <summary>
        /// Hora de finalización de la jornada
        /// </summary>
        public TimeSpan? HoraFin { get; set; }
        
        /// <summary>
        /// Observaciones sobre las horas trabajadas
        /// </summary>
        public string Observaciones { get; set; }
        
        /// <summary>
        /// Estado del registro: Borrador, Aprobado, Pagado
        /// </summary>
        public string Estado { get; set; } = "Borrador";
        
        /// <summary>
        /// Usuario que aprueba las horas extras
        /// </summary>
        public long? AprobadoPorUsuario { get; set; }
        
        /// <summary>
        /// Fecha de aprobación
        /// </summary>
        public DateTime? FechaAprobacion { get; set; }
        
        /// <summary>
        /// Acumulado de horas extras en el mes (para control de 68 horas)
        /// </summary>
        public decimal HorasExtrasAcumuladasMes { get; set; } = 0;
        
        // Relación con empleado
        [ForeignKey("EmpleadoId")]
        public virtual Empleado.Empleados Empleado { get; set; }
        
        /// <summary>
        /// Calcula los montos según las horas trabajadas y tarifas
        /// </summary>
        public void CalcularMontos()
        {
            // Tarifa base por hora
            var tarifaBase = SalarioPorHora;
            
            // Horas normales
            MontoHorasNormales = HorasNormales * tarifaBase;
            
            // Horas extras 35% (primeras 68 del mes)
            MontoHorasExtras35 = HorasExtrasDiurnas35 * tarifaBase * 1.35m;
            
            // Horas extras 100% (después de 68 del mes)
            MontoHorasExtras100 = HorasExtrasDiurnas100 * tarifaBase * 2.0m;
            
            // Horas nocturnas (15% adicional base + 35% o 100% según corresponda)
            MontoHorasNocturnas = HorasExtrasNocturnas * tarifaBase * 1.75m; // 35% + 40% nocturno
            
            // Horas feriado (100% adicional)
            MontoHorasFeriado = HorasFeriado * tarifaBase * 2.0m;
            
            // Horas dominicales (100% adicional si no hay descanso compensatorio)
            if (!TieneDescansoCompensatorio)
            {
                MontoHorasDominical = HorasDominical * tarifaBase * 2.0m;
            }
            else
            {
                MontoHorasDominical = HorasDominical * tarifaBase; // Tarifa normal
            }
        }
    }
    
    /// <summary>
    /// Resumen mensual de horas extras por empleado
    /// </summary>
    [Table("HorasExtrasResumenMensual")]
    public class HorasExtrasResumenMensual : FullAuditedEntity<long>
    {
        public int EmpleadoId { get; set; }
        public int Año { get; set; }
        public int Mes { get; set; }
        
        // Totales mensuales
        public decimal TotalHorasNormales { get; set; } = 0;
        public decimal TotalHorasExtras35 { get; set; } = 0;
        public decimal TotalHorasExtras100 { get; set; } = 0;
        public decimal TotalHorasNocturnas { get; set; } = 0;
        public decimal TotalHorasFeriado { get; set; } = 0;
        public decimal TotalHorasDominical { get; set; } = 0;
        
        // Totales monetarios
        public decimal TotalMontoHorasNormales { get; set; } = 0;
        public decimal TotalMontoHorasExtras { get; set; } = 0;
        public decimal TotalMontoHorasNocturnas { get; set; } = 0;
        public decimal TotalMontoHorasEspeciales { get; set; } = 0; // Feriados + Dominicales
        
        // Propiedades calculadas
        [NotMapped]
        public decimal TotalHorasExtrasEnElMes => TotalHorasExtras35 + TotalHorasExtras100;
        
        [NotMapped]
        public bool ExcedeLimite68Horas => TotalHorasExtrasEnElMes > 68;
        
        [NotMapped]
        public decimal TotalMonetarioMes => 
            TotalMontoHorasNormales + TotalMontoHorasExtras + 
            TotalMontoHorasNocturnas + TotalMontoHorasEspeciales;
        
        // Relación
        [ForeignKey("EmpleadoId")]
        public virtual Empleado.Empleados Empleado { get; set; }
    }
    
    /// <summary>
    /// Enumeraciones para tipos de día
    /// </summary>
    public enum TipoDiaTrabajo
    {
        Normal,
        Feriado,
        Domingo,
        Nocturno,
        FeriadoNocturno,
        DomingoNocturno
    }
    
    /// <summary>
    /// Estados de horas extras
    /// </summary>
    public enum EstadoHorasExtras
    {
        Borrador,
        Pendiente,
        Aprobado,
        Rechazado,
        Pagado,
        Anulado
    }
    
    /// <summary>
    /// Constantes para cálculos de horas extras según legislación dominicana
    /// </summary>
    public static class ConstantesHorasExtras
    {
        // Porcentajes según Art. 203 Código de Trabajo
        public const decimal PORCENTAJE_HORAS_EXTRAS_35 = 1.35m; // 35% adicional
        public const decimal PORCENTAJE_HORAS_EXTRAS_100 = 2.0m; // 100% adicional
        public const decimal PORCENTAJE_TRABAJO_NOCTURNO = 0.15m; // 15% adicional nocturno
        public const decimal PORCENTAJE_NOCTURNO_TOTAL = 1.75m; // 35% + 40% = 75% total
        public const decimal PORCENTAJE_FERIADO = 2.0m; // 100% adicional
        public const decimal PORCENTAJE_DOMINICAL = 2.0m; // 100% adicional
        
        // Límites
        public const int LIMITE_HORAS_EXTRAS_35 = 68; // Primeras 68 horas mensuales
        public const int HORAS_NORMALES_DIA = 8;
        public const int HORAS_NORMALES_SEMANA = 44;
        
        // Horarios
        public static readonly TimeSpan INICIO_NOCTURNO = new TimeSpan(22, 0, 0); // 10pm
        public static readonly TimeSpan FIN_NOCTURNO = new TimeSpan(6, 0, 0); // 6am
    }
}