using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UMFIR.Entidades.PreguntasNs;

namespace UMFIR.Entidades.RepuestaNS
{
    public class Respuesta : Entity<int>
    {

        [Required]
        public string RespuestaTexto { get; set; }
        [ForeignKey(nameof(Pregunta))]
        public int PreguntaId { get; set; }
        public int Orden { get; set; }

        public string TipoDato { get; set; }
        public bool IsActive { get; set; }
    }
}
