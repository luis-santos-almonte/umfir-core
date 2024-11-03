using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.DiagnosticoNs
{
    [Table("Diagnostico")]
    public class Diagnostico : Entity<int>
    {
        public int IdPaciente { get; set; }
        public string Diagnosticos { get; set; }
        public string Procedimiento { get; set; }
        public string PlanAseguir { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaInicioTerapia { get; set; }
        public int HoraTerapia { get; set; }
        public int MinutoTerapia { get; set; }
        public int CantidadTerapia { get; set; }
        public int IntervaloTerapia { get; set; }

        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public string UserName { get; set; }

    }
}
