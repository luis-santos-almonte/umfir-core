using System.Threading.Tasks;
using Abp.Application.Services;
using UMFIR.Sessions.Dto;

namespace UMFIR.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
    }
}
