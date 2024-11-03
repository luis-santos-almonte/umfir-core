using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using UMFIR.Entidades.PreguntasNs;

namespace UMFIR.Entidades.TemasNs
{
    public class Tema : Entity<int>
    {

        [Required]
        public string NombreTema { get; set; }

        public int Orden { get; set; }

        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public string UserName { get; set; }
        // Relación uno a muchos con preguntas
        public virtual ICollection<Pregunta> Preguntas { get; set; }
    }
}
