using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.HistorialClinicoActualNs
{
    [Table("HistorialClinicoActual")]
    public class HistorialClinicoActual : Entity<int>
    {

        public int IdPaciente { get; set; }
        public string MotivoConsulta { get; set; }
        public string EnfermedadActual { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public string UserName { get; set; }
        public bool IsActive { get; set; }
    }
}
