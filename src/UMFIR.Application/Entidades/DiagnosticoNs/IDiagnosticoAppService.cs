using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Threading.Tasks;
using UMFIR.Entidades.DiagnosticoNs.Dto;

namespace UMFIR.Entidades.DiagnosticoNs
{
    public interface IDiagnosticoAppService : IAsyncCrudAppService<DiagnosticoDto, int, PagedDiagnosticoResultRequestDto, DiagnosticoDto, DiagnosticoDto>
    {

      //  public Task<DiagnosticoDto> CreateConAutorizacionAsync(DiagnosticoDto input);
        public Task<PagedResultDto<DiagnosticoDto>> GetConsulta(PagedDiagnosticoResultRequestDto input);
        public Task<DiagnosticoDto> ObtenerDiagnostico(int nId);
    }
}
