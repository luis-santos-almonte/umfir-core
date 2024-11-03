using Abp.Application.Services;
using UMFIR.Entidades.ActivoFijo.Dto;

namespace UMFIR.Entidades.ActivoFijo
{
    public interface IActivoFijoAppService : IAsyncCrudAppService<ActivoFijoDto, int, PagedActivoFijoResultRequestDto, ActivoFijoDto, ActivoFijoDto>
    {
    }
}