using Abp.Application.Services;

namespace UMFIR.Entidades.AntecedenteFamiliarNs
{
    public interface IAntecedentefAppService : IAsyncCrudAppService<AntecedenteFamiliarDto, int, PagedAFResultRequestDto, AntecedenteFamiliarDto, AntecedenteFamiliarDto>
    {

    }
}
