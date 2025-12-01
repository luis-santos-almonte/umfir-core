using Abp.Application.Services;
using System.Threading.Tasks;
using UMFIR.Authorization.Accounts.Dto;

namespace UMFIR.Authorization.Accounts
{
    public interface IAccountAppService : IApplicationService
    {
        Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

        Task<RegisterOutput> Register(RegisterInput input);
    }
}
