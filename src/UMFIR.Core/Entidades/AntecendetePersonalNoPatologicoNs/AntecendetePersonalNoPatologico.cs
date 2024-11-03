using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.AntecedentePersonalNoPatologicoNs
{
    [Table("AntecendetePersonalNoPatologico")]
    public class AntecendetePersonalNoPatologico : Entity<int>
    {
        public int IdPaciente { get; set; }
        public string Alergias { get; set; }
        public string Cirugia { get; set; }
        public string Trauma { get; set; }
        public string Transfuciones { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public string UserName { get; set; }

    }
}
