using Abp.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMFIR.Entidades.PacienteNs.Dto;

namespace UMFIR.Entidades.PacienteNs
{
    public interface IPacienteAppService : IAsyncCrudAppService<PacienteDto, int, PagedPacientetResultRequestDto, PacienteDto, PacienteDto>
    {
        public Task<List<ConsultaPacienteDto>> GetConsulta(PagedPacientetResultRequestDto input);
        public Task<ApiResponse<List<PatientDocumentDto>>> GetPatientDocuments(string patientId);
        Task<ApiResponse<List<PatientDocumentDto>>> UploadPacienteFilesAsync(string patientId, List<IFormFile> files);
        public Task<int> getPacienteSeguro(int id);
        public Task<Paciente> getIdentificacion(string cIdentificacion);
        public Task<Paciente> getNss(string cNss);
    }
}
