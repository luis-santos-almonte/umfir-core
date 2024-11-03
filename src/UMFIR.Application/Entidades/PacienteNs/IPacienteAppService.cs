using Abp.Application.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMFIR.Entidades.PacienteNs.Dto;

namespace UMFIR.Entidades.PacienteNs
{
    public interface IPacienteAppService : IAsyncCrudAppService<PacienteDto, int, PagedPacientetResultRequestDto, PacienteDto, PacienteDto>
    {
        public Task<List<ConsultaPacienteDto>> GetConsulta(PagedPacientetResultRequestDto input);
        public Task<List<object>> GetPatientDocuments(string patientId);

    }
}
