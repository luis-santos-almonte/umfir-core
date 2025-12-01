using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.AuditoriaLogNs
{
    [Table("EventoAuditoria")]
    public class EventoAuditoria : Entity<long>
    {
        public string TipoEvento { get; set; } // Login, DataAccess, Transaction, SystemChange, Security
        public string CategoriaEvento { get; set; } // Clinico, Administrativo, Financiero, Seguridad, Sistema
        public string AccionEjecutada { get; set; } // CREATE, READ, UPDATE, DELETE, LOGIN, LOGOUT, etc.
        public string EntidadAfectada { get; set; } // Tabla o entidad principal
        public int? EntidadId { get; set; }
        public string UsuarioId { get; set; }
        public string NombreUsuario { get; set; }
        public string RolUsuario { get; set; }
        public DateTime FechaEvento { get; set; }
        public string DireccionIP { get; set; }
        public string UserAgent { get; set; }
        public string SesionId { get; set; }
        public string ModuloSistema { get; set; } // Citas, Pacientes, Facturacion, etc.
        public string DescripcionEvento { get; set; }
        public string ValoresAnteriores { get; set; } // JSON
        public string ValoresNuevos { get; set; } // JSON
        public string MetadatosAdicionales { get; set; } // JSON
        public string NivelSeveridad { get; set; } // Info, Warning, Error, Critical
        public bool EsEventoCritico { get; set; }
        public bool RequiereInvestigacion { get; set; }
        public string MotivoAcceso { get; set; }
        public bool AccesoAutorizado { get; set; }
        public string JustificacionAcceso { get; set; }
        public string PacienteAfectado { get; set; }
        public bool ContieneInformacionSensible { get; set; }
        public string HashIntegridad { get; set; }
        public string FirmaDigital { get; set; }
        public bool EsInmutable { get; set; }
        public string OrigenEvento { get; set; } // WebApp, MobileApp, API, System
        public string VersionAplicacion { get; set; }
        public long? EventoPadreId { get; set; }
        public string CorrelacionId { get; set; }
        public bool IsActive { get; set; }
        public int TenantId { get; set; }
    }
}