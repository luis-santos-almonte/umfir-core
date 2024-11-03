using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMFIR.Entidades.AntecedentePersonalNoPatologicoNs.Dto;
using UMFIR.Entidades.AntecedentePersonalPatologicoNs.Dto;
using UMFIR.Entidades.DiagnosticoNs.Dto;
using UMFIR.Entidades.HabitosToxicoNs.Dto;
using UMFIR.Entidades.SeguroNs.Dto;

namespace UMFIR.Entidades.DiagnosticoNs
{
    public interface IDiagnosticoAppService : IAsyncCrudAppService<DiagnosticoDto, int, PagedDiagnosticoResultRequestDto, DiagnosticoDto, DiagnosticoDto>
    {
        public Task<DiagnosticoDto> CreateConAutorizacionAsync( DiagnosticoDto input);
        public Task<PagedResultDto<DiagnosticoDto>> GetConsulta(PagedDiagnosticoResultRequestDto input);
        public Task<DiagnosticoDto> ObtenerDiagnostico(int nId);
    }
}
