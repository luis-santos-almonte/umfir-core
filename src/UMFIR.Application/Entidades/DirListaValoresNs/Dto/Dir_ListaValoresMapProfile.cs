using AutoMapper;
using UMFIR.Entidades.Dir_ListaValoresNs;

namespace UMFIR.Entidades.DirListaValoresNs.Dto
{
    public class Dir_ListaValoresMapProfile : Profile
    {
        public Dir_ListaValoresMapProfile()
        {
            CreateMap<Dir_ListaValores, Dir_ListaValoresDto>();
            CreateMap<Dir_ListaValoresDto, Dir_ListaValores>();
        }
    }
}
