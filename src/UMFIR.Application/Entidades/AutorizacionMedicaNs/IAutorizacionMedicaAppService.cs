using Abp.Application.Services;
using UMFIR.Entidades.AutorizacionMedicaNs.Dto;

namespace UMFIR.Entidades.AutorizacionMedicaNs
{
    public interface IAutorizacionMedicaAppService : IAsyncCrudAppService<AutorizacionMedicaDto, int, PagedAutorizarResultRequestDto, AutorizacionMedicaDto, AutorizacionMedicaDto>
    {

    }
}
