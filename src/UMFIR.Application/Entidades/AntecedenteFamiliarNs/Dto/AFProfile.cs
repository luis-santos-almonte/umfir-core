using AutoMapper;
using UMFIR.Entidades.AntecedenteFamiliarNs;

namespace UMFIR.Entidades.AntecedentHeredoFamiliarNs.Dto
{

    public class AFProfile : Profile
    {
        public AFProfile()
        {
            CreateMap<AntecedenteFamiliar, AntecedenteFamiliarDto>();
            CreateMap<AntecedenteFamiliarDto, AntecedenteFamiliar>();
        }
    }
}




