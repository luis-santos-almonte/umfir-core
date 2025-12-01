using AutoMapper;

namespace UMFIR.Entidades.Material.Dto
{
    public class MaterialMapProfile : Profile
    {
        public MaterialMapProfile()
        {
            CreateMap<Materiales, MaterialDto>();
            CreateMap<MaterialDto, Materiales>();
        }
    }
}
