using AutoMapper;

namespace UMFIR.Entidades.HabitosToxicoNs.Dto
{

    public class HabitosToxicoProfile : Profile
    {
        public HabitosToxicoProfile()
        {
            CreateMap<HabitosToxico, HabitosToxicoDto>();
            CreateMap<HabitosToxicoDto, HabitosToxico>();
        }
    }
}




