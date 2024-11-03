using Abp.Application.Services;
using UMFIR.Entidades.MotivoConsultaNs.Dto;

namespace UMFIR.Entidades.MotivoConsultaNs
{
    public interface IMotivoConsultaAppService : IAsyncCrudAppService<MotivoConsultaDto, int, PagedMCResultRequestDto, MotivoConsultaDto, MotivoConsultaDto>
    {

    }
}
