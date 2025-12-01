using Abp.Application.Services;
using UMFIR.Entidades.EvaluacionCategoriaNs.Dto;

namespace UMFIR.Entidades.EvaluacionCategoriaNs
{
    public interface IEvaluacionCategoriaAppService : IAsyncCrudAppService<EvaluacionCategoriaDto, int, PagedEvaluacionCategoriaResultRequestDto, EvaluacionCategoriaDto, EvaluacionCategoriaDto>
    {

    }
}
