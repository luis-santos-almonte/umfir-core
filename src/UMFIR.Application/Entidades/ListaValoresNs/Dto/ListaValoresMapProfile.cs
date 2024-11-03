using AutoMapper;


namespace UMFIR.Entidades.ListaValoresNs.Dto
{
    public class ListaValoresMapProfile : Profile
    {
        public ListaValoresMapProfile()
        {
            CreateMap<ListaValores, ListaValoresDto>();
            CreateMap<ListaValoresDto, ListaValores>();
        }
    }
}
