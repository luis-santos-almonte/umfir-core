using Abp.Application.Services;
using System.Threading.Tasks;
using UMFIR.Sessions.Dto;

namespace UMFIR.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
    }
}
