using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using UMFIR.Entidades.PreguntasNs;

namespace UMFIR.Entidades.TemasNs.Dto
{
    [AutoMap(typeof(Tema))]
    public class TemasDto : EntityDto<int>
    {
        [Required]
        public string NombreTema { get; set; }

        public int Orden { get; set; }

        // Relación uno a muchos con preguntas
        public virtual ICollection<Pregunta> Preguntas { get; set; }
    }
}
