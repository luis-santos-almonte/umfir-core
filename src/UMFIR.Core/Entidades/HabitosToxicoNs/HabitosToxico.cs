using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.HabitosToxicoNs
{
    [Table("HabitosToxico")]
    public class HabitosToxico : Entity<int>
    {
        public int IdPaciente { get; set; }
        public string TipoHabitoTexico { get; set; }
        public string HabitoToxico { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public string UserName { get; set; }
    }
}
