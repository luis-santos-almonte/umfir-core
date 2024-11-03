using Abp.Domain.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using UMFIR.Entidades.ListaValoresNs;

namespace UMFIR.Entidades.Dir_ListaValoresNs
{
    [Table("Dir_ListaValores")]
    public class Dir_ListaValores : Entity<int>
    {

        public string Tipolista { get; set; }
        public string codigo { get; set; }
        public string Descripcion { get; set; }
        public bool IsActive { get; set; }
        public IEnumerable<ListaValores> ListaValores { get; set; }
    }
}
