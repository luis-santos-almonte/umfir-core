using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.PreautorizacionNs
{
    [Table("Preautorizacion")]
    public class Preautorizacion : Entity<int>
    {
        public string NumeroPreautorizacion { get; set; }
        public int PacienteId { get; set; }
        public int SeguroId { get; set; }
        public int CitaId { get; set; }
        public string TipoServicio { get; set; } // Consulta, Procedimiento, Terapia, Medicamentos
        public string CodigoServicio { get; set; }
        public string DescripcionServicio { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public DateTime? FechaAprobacion { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public string EstadoPreautorizacion { get; set; } // Pendiente, Aprobada, Rechazada, Vencida
        public decimal MontoSolicitado { get; set; }
        public decimal MontoAprobado { get; set; }
        public string JustificacionMedica { get; set; }
        public string DiagnosticoPrincipal { get; set; }
        public string DiagnosticosSecundarios { get; set; }
        public string MedicoSolicitante { get; set; }
        public string ContactoSeguro { get; set; }
        public string NumeroReferenciaSeguro { get; set; }
        public string ObservacionesSeguro { get; set; }
        public string CondicionesAprobacion { get; set; }
        public int? CantidadSesionesAprobadas { get; set; }
        public string ProveedorAutorizado { get; set; }
        public bool RequiereRevalidacion { get; set; }
        public DateTime? FechaProximaRevalidacion { get; set; }
        public string DocumentosAdjuntos { get; set; } // JSON
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool IsActive { get; set; }
        public int TenantId { get; set; }
    }
}