using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using UMFIR.Entidades.EvalucacionCategoriaNs;

namespace UMFIR.Entidades.EvaluacionCategoriaNs.Dto
{
    [AutoMap(typeof(EvaluacionCategoria))]
    public class EvaluacionCategoriaDto : EntityDto<int>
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
