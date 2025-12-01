using AutoMapper;
using UMFIR.Entidades.EvalucacionCategoriaNs;

namespace UMFIR.Entidades.EvaluacionCategoriaNs.Dto
{
    public class EvaluacionCategoriaMapProfile : Profile
    {
        public EvaluacionCategoriaMapProfile()
        {
            CreateMap<EvaluacionCategoria, EvaluacionCategoriaDto>();
            CreateMap<EvaluacionCategoriaDto, EvaluacionCategoria>();
        }
    }
}
