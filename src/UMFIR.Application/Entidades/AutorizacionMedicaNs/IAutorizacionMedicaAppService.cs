using Abp.Application.Services;
using Abp.Domain.Services;
using System.Threading.Tasks;
using UMFIR.Entidades.AutorizacionMedicaNs.Dto;

namespace UMFIR.Entidades.AutorizacionMedicaNs 
{
    public interface IAutorizacionMedicaAppService : IAsyncCrudAppService<AutorizacionMedicaDto, int, PagedAMResultRequestDto, AutorizacionMedicaDto, AutorizacionMedicaDto>
    {

    }
}
