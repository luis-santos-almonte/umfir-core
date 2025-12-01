using Abp.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.CitaNs
{
    [Table("Cita")]
    public class Cita : Entity<int>
    {

        public int TenantId { get; set; }
        public string UserName { get; set; }

        [Required(ErrorMessage = "El Nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El {0} debe ser al menos {2} y máximo de {1} caracteres ", MinimumLength = 3)]
        [Display(Name = "Nombres Apellidos")]
        public string NombreApellido { get; set; }

        public string Telefono { get; set; }

        [DataType(DataType.EmailAddress, ErrorMessage = "El correo no es valido.")]
        [Display(Name = "Correo")]
        public string Correo { get; set; }

        public string identificacion { get; set; }


        public string TipoCita { get; set; }

        public DateTime Fecha { get; set; }
        public bool IsActive { get; set; }
        public int Hora { get; set; }
        public int Minuto { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int? idPaciente { get; set; }
        public string nss { get; set; }
        public int? monto { get; set; }
        public int? idSeguro { get; set; }
        public int? MontoSeguro { get; set; }
        public string Direccion { get; set; }
        public string? NumAutorizacion { get; set; }
        public int? NumDiagTerapia { get; set; }
        public string Estado { get; set; }
        public DateTime? FechaCierre { get; set; }
        public string? ObservCita { get; set; }
        public string? ObservTerapia { get; set; }
        public int? NumMovContab { get; set; }
        public string? UserTerapista { get; set; }

        // Riesgo Laboral fields
        public bool EsRiesgoLaboral { get; set; }
        public string NumeroEventoLaboral { get; set; }
        public string EmpleadorNombre { get; set; }
        public string EmpleadorRNC { get; set; }
        public DateTime? FechaEventoLaboral { get; set; }
        public string DescripcionEventoLaboral { get; set; }
        public bool? AutorizadoPorSRL { get; set; }
        public int? IdSeguroRiesgoLaboral { get; set; }

    }
}
