using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.AntecedentePersonalPatologicoNs
{
    [Table("AntecendetePersonalPatologico")]
    public class AntecendetePersonalPatologico : Entity<int>
    {
        public int IdPaciente { get; set; }
        public string Ninez { get; set; }
        public string Adolecencia { get; set; }
        public string Adultez { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public DateTime Fecha { get; set; }
        public string UserName { get; set; }

    }
}
