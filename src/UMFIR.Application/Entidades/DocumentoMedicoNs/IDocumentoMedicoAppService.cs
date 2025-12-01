using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMFIR.Entidades.DocumentoMedicoNs.Dto;

namespace UMFIR.Entidades.DocumentoMedicoNs
{
    public interface IDocumentoMedicoAppService : IAsyncCrudAppService<DocumentoMedicoDto, int, PagedDocumentoMedicoResultRequestDto, CreateDocumentoMedicoDto, DocumentoMedicoDto>
    {
        Task<PagedResultDto<DocumentoMedicoDto>> GetDocumentosConFiltros(PagedDocumentoMedicoResultRequestDto input);
        Task<List<DocumentoMedicoDto>> GetDocumentosPorPaciente(int pacienteId);
        Task<List<DocumentoMedicoDto>> GetDocumentosPorCita(int citaId);
        Task ArchivarDocumento(int id);
        Task AutorizarDocumento(int id, string autorizadoPor);
        Task IncrementarContadorAccesos(int id);
    }
}
