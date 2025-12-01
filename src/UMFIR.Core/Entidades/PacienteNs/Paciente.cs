using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.PacienteNs
{
    [Table("Paciente")]
    public class Paciente : Entity<int>
    {
        public string Identificacion { get; set; }
        public string NombresCompleto { get; set; }
        public string Sexo { get; set; }
        public DateTime FecNac { get; set; }
        public string TipoIdentificacion { get; set; }
        public string Tutor { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Nss { get; set; }

        public string Direccion { get; set; }
        public string UserName { get; set; }
        public DateTime Fecha { get; set; }
        public int IdSeguro { get; set; }
        public int TenantId { get; set; }
        public string numeroAfiliado { get; set; }
        public bool IsActive { get; set; }

        // Campos adicionales para ERP de seguros
        public string numeroInternoHabilitado { get; set; } // Número interno del sistema
        public string EstadoCivil { get; set; }
        public string Ocupacion { get; set; }
        public string EmpleadorActual { get; set; }
        public string ContactoEmergenciaNombre { get; set; }
        public string ContactoEmergenciaTelefono { get; set; }
        public string ContactoEmergenciaRelacion { get; set; }
        public string CodigoPostal { get; set; }
        public string Ciudad { get; set; }
        public string Provincia { get; set; }
        public string Pais { get; set; }
        public string TelefonoAlternativo { get; set; }
        public string CorreoAlternativo { get; set; }
        public string PreferenciasComunicacion { get; set; } // JSON
        public string Nacionalidad { get; set; }
        public string LugarNacimiento { get; set; }
        public bool RequiereTraductor { get; set; }
        public string IdiomaPreferido { get; set; }
        public bool TieneDiscapacidad { get; set; }
        public string TipoDiscapacidad { get; set; }
        public bool RequiereAsistenciaEspecial { get; set; }
        public string ObservacionesEspeciales { get; set; }
        public DateTime? FechaUltimaActualizacion { get; set; }
        public string ActualizadoPor { get; set; }
    }
}
