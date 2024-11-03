using Abp.Application.Services.Dto;
using Abp.AutoMapper;

namespace UMFIR.Entidades.ListaValoresNs.Dto
{
    [AutoMap(typeof(ListaValores))]
    public class ListaDto : EntityDto<int>
    {
        public string codigo { get; set; }
        public string Descripcion { get; set; }
    }
}
