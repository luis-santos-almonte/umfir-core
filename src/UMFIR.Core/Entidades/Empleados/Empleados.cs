using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.Empleado
{
    [Table("Empleados")]
    public class Empleados : Entity<int>
    {
        // Campos existentes
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public decimal Salario { get; set; }
        public int RegularidadPago { get; set; }
        public string DNI { get; set; }
        public DateOnly FechaContratacion { get; set; }
        
        // Campos requeridos para legislación dominicana
        public string Cargo { get; set; }
        public string Departamento { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string EstadoCivil { get; set; }
        public int NumeroHijos { get; set; } = 0;
        public string NumeroSeguroSocial { get; set; }
        public string NumeroCuentaBanco { get; set; }
        public string TipoContrato { get; set; } // Fijo, Temporal, Prueba
        public DateTime? FechaFinContrato { get; set; }
        public bool EsExentoISR { get; set; } = false;
        public string Sector { get; set; } // Para validación salario mínimo
        public decimal? SalarioMinimoAplicable { get; set; }
        
        // Campos ABP/Sistema
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
        
        // Propiedades calculadas
        [NotMapped]
        public string NombreCompleto => $"{Nombres} {Apellidos}";
        
        [NotMapped]
        public int AñosServicio => DateTime.Now.Year - FechaContratacion.Year;
        
        [NotMapped]
        public bool EnPeriodoPrueba => 
            FechaContratacion.AddDays(90) > DateOnly.FromDateTime(DateTime.Now);
    }
}