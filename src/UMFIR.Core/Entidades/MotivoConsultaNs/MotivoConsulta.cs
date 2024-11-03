using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.MotivoConsultaNs
{
    [Table("MotivoConsulta")]
    public class MotivoConsulta : Entity<int>
    {
        public int IdPaciente { get; set; }
        public bool IndMovDolor { get; set; }

        public bool IndMovEdema { get; set; }

        public bool IndMovTrastornoDesarrollo { get; set; }

        public bool IndMovFaltaMovilidad { get; set; }

        public bool IndMovDificultaMarcha { get; set; }
        public String HistEnf_Act_Texto { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public string UserName { get; set; }
    }
}
