using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using UMFIR.Entidades.Dir_ListaValoresNs;

namespace UMFIR.Entidades.DirListaValoresNs.Dto
{
    [AutoMap(typeof(Dir_ListaValores))]
    public class Dir_ListaValoresDto : EntityDto<int>
    {
        public string Tipolista { get; set; }
        public string codigo { get; set; }
        public string Descripcion { get; set; }
        public bool IsActive { get; set; }
        //public IEnumerable<ListaValores> ListaValores { get; set; }
    }
}
