using Abp.Application.Services;
using UMFIR.MultiTenancy.Dto;

namespace UMFIR.MultiTenancy
{
    public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
    {
    }
}

