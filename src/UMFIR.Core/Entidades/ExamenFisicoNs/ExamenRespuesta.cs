using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.RepuestaNS
{
    [Table("ExamenRespuesta")]
    public class ExamenRespuesta : Entity<int>
    {


        public int IdPaciente { get; set; }

        public int IdPregunta { get; set; }
        public string Respuestalabel { get; set; }
        public string Observacion { get; set; }
        public int Orden { get; set; }
        public bool IsActive { get; set; }
        public bool isActiveFalse { get; set; }
        public bool isActiveTrue { get; set; }
    }
}
