using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.EvalucacionCategoriaNs
{
    [Table("EvaluacionCategoria")]

    public class EvaluacionCategoria : Entity<int>
    {
        public string rangotexto { get; set; }

        public decimal rangonumerico { get; set; }
        public decimal promedioevaluacion { get; set; }
        public string nombrecategoria { get; set; }

        public string nombreaplicacion { get; set; }
        public string cuadrante { get; set; }
        public string subCuadrante { get; set; }
    }
}


