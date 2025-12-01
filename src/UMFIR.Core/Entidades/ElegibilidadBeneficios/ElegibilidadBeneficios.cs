using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ElegibilidadBeneficios
{
    [Table("ElegibilidadBeneficios")]
    public class ElegibilidadBeneficios : Entity<int>
    {
        public int PacienteId { get; set; }
        public int SeguroId { get; set; }
        public string NumeroPoliza { get; set; }
        public DateTime FechaVerificacion { get; set; }
        public string EstadoElegibilidad { get; set; } // Activo, Suspendido, Cancelado
        public decimal MontoCobertura { get; set; }
        public decimal MontoDeducible { get; set; }
        public decimal MontoCopagoConsulta { get; set; }
        public decimal MontoCopagoMedicamentos { get; set; }
        public string PlanCobertura { get; set; }
        public DateTime FechaInicioCobertura { get; set; }
        public DateTime? FechaFinCobertura { get; set; }
        public string TipoAfiliacion { get; set; } // Titular, Dependiente
        public string GrupoBeneficiario { get; set; }
        public string ServiciosCubiertos { get; set; } // JSON
        public string LimitacionesEspeciales { get; set; }
        public string ObservacionesElegibilidad { get; set; }
        public bool RequierePreautorizacion { get; set; }
        public string ProveedorPreferido { get; set; }
        public DateTime FechaUltimaActualizacion { get; set; }
        public string ActualizadoPor { get; set; }
        public bool IsActive { get; set; }
        public int TenantId { get; set; }
    }
}