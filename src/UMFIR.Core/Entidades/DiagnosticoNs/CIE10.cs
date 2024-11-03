using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.DiagnosticoNs
{
    [Table("CIE10")]
    public class CIE10 : Entity<int>
    {
        public int Codigo { get; set; }
        public string Descripcion { get; set; } 

    }
}
