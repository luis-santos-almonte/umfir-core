using AutoMapper;

namespace UMFIR.Entidades.DesarrolloPsicomotorNs.Dto
{
    public class DPProfile : Profile
    {
        public DPProfile()
        {
            CreateMap<DesarrolloPsicomotor, DesarrolloPsicomotorDto>();
            CreateMap<DesarrolloPsicomotorDto, DesarrolloPsicomotor>();
        }
    }

}



