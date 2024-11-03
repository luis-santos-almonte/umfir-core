using Abp.Domain.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UMFIR.Entidades.RepuestaNS;
using UMFIR.Entidades.TemasNs;

namespace UMFIR.Entidades.PreguntasNs
{
    public class Pregunta : Entity<int>
    {
        [Required]
        public string PreguntaTexto { get; set; }
        [ForeignKey(nameof(Tema))]
        public int TemaId { get; set; }
        public int Orden { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Respuesta> Respuesta { get; set; }
    }
}
