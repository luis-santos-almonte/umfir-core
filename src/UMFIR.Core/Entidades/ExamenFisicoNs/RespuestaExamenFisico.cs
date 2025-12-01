using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ExamenFisicoNs
{
    [Table("RespuestaExamenFisico")]
    public class RespuestaExamenFisico : Entity<int>
    {


        public int ExamenFisicoId { get; set; }

        [ForeignKey("ExamenFisicoId")]
        public virtual ExamenFisico ExamenFisico { get; set; }

        [StringLength(255)]
        public string Pregunta { get; set; }


        public int PacienteId { get; set; }

        [StringLength(255)]
        public string RespuestaSeleccionada { get; set; }

        [StringLength(1000)]
        public string Comentarios { get; set; }
    }
}

