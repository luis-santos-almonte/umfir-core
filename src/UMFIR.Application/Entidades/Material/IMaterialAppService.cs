using Abp.Application.Services;
using UMFIR.Entidades.Material.Dto;

namespace UMFIR.Entidades.Material
{
    public interface IMaterialAppService : IAsyncCrudAppService<MaterialDto, int, PagedMaterialResultRequestDto, MaterialDto, MaterialDto>
    {
    }
}