using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.PacienteNs
{
    [Table("ExamenFisicoPaciente")]
    public class ExamenFisicoPaciente : Entity<int>
    {
        public int? IdPaciente { get; set; }
        public string Pregunta { get; set; }


        [StringLength(255)]
        public string Respuesta1 { get; set; }


        [StringLength(255)]
        public string Respuesta2 { get; set; }

        [StringLength(255)]
        public string Respuesta3 { get; set; }

        [StringLength(255)]
        public string Respuesta4 { get; set; }

        [StringLength(255)]
        public string Respuesta5 { get; set; }

        [StringLength(1000)]
        public string Comentarios { get; set; }


        [StringLength(100)]
        public string Caracteristica { get; set; }


        [StringLength(100)]
        public string Especialidad { get; set; }

        public int Orden { get; set; }

        public bool IsActive { get; set; }
        public int ordengrupo { get; set; }
        public string TipoPersona { get; set; }
        public string respuestaseleccionada { get; set; }
    }
}
