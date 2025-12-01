using Abp.Application.Services;
using UMFIR.Entidades.CitaNs.Dto;

namespace UMFIR.Entidades.CitaNs
{

    public interface ICitappService : IAsyncCrudAppService<CitaDto, int, PagedCitaResultRequestDto, CitaDto, CitaDto>
    {
    }
}

