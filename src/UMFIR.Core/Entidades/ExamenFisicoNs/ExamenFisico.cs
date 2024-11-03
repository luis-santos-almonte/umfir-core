using Abp.Domain.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using UMFIR.Entidades.RepuestaNS;

namespace UMFIR.Entidades.ExamenFisicoNs
{
    [Table("ExamenFisico")]
    public class ExamenFisico : Entity<int>
    {
        public int IdPaciente { get; set; }
        public int IdPregunta { get; set; }
        public string Pregunta { get; set; }
        public ICollection<ExamenRespuesta> ExamenRespuesta { get; set; }
    }
}
