using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ListaValoresNs
{
    [Table("ListaValores")]
    public class ListaValores : Entity<int>
    {
        public string Tipolista { get; set; }
        public string codigo { get; set; }
        public string Descripcion { get; set; }
        public Int32 valor { get; set; }
        public bool IsActive { get; set; }
        public int Dir_ListaValoresId { get; set; }
    }
}
