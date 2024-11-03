using Abp.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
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
        public int IdPaciente { get; set; }

        [Required(ErrorMessage = "El Nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El {0} debe ser al menos {2} y máximo de {1} caracteres ", MinimumLength = 3)]
        [Display(Name = "Nombres Apellidos")]
        public string NombreApellido { get; set; }

        [Required(ErrorMessage = "El Teléfono es obligatorio")]
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        [DataType(DataType.EmailAddress, ErrorMessage = "El correo no es valido.")]
        [Display(Name = "Correo")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "El Motivo de la  Cita es obligatorio")]
        [Display(Name = "Tipo de Cita")]
        public string TipoCita { get; set; }

        [Display(Name = "Motivo Cita")]
        public string MotivoCita { get; set; }

        //[Required(ErrorMessage = "El Nss es obligatorio")]
        [MaxLength(50)]
        [Display(Name = "Nss")]
        public string Nss { get; set; }

        [DataType(DataType.DateTime)]
        [BindProperty, DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
        public DateTime Fecha { get; set; }
        public bool IsActive { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaCreacion { get; set; }
        public int IdSeguro { get; set; }
        public string AutorizacionMed { get; set; }
        public int MontoTotal { get; set; }
        public int MontoSeguro { get; set; }
        public int MontoEfectivo { get; set; }

        public int noreferencia { get; set; }
        public int CantTerapia { get; set; }
        public string dias { get; set; }
    }
}
