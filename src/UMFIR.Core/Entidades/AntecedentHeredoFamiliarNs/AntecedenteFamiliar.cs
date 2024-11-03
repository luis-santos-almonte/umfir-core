using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.AntecedentHeredoFamiliarNs
{
    [Table("AntecedenteFamiliar")]

    public class AntecedenteFamiliar : Entity<int>
    {
        public int IdPaciente { get; set; }
        public string Padre { get; set; }
        public string Madre { get; set; }
        public string Hermanos { get; set; }
        public string Hijos { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public string UserName { get; set; }
        public bool IsActive { get; set; }
    }
}
