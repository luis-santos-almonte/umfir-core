using Abp.AutoMapper;
using System.ComponentModel.DataAnnotations;

namespace UMFIR.Entidades.ExamenFisicoNs.Dto
{
    [AutoMapTo(typeof(ExamenFisico))]

    public class CrearEditarExamenFisicoDto
    {
        [Required]
        [StringLength(500)]
        public string Pregunta { get; set; }

        [Required]
        [StringLength(255)]
        public string Respuesta1 { get; set; }

        [Required]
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

        [Required]
        [StringLength(100)]
        public string Caracteristica { get; set; }

        [Required]
        [StringLength(100)]
        public string Especialidad { get; set; }

        public int Orden { get; set; }

        public bool IsActive { get; set; }
        public int ordengrupo { get; set; }
        public string TipoPersona { get; set; }
        public string respuestaseleccionada { get; set; }



    }
}
