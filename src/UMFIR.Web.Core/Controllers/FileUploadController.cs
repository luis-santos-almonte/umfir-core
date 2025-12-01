using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Controllers;
using Abp.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMFIR.Entidades.PacienteNs;
using UMFIR.Entidades.PacienteNs.Dto;
using UMFIR.Shared;
using UMFIR.Controllers;
using UMFIR.Authorization;

namespace UMFIR.Web.Core.Controllers
{
    [Route("api/services/app/Paciente")]
    [ApiController]
    public class FileUploadController : UMFIRControllerBase
    {
        private readonly IPacienteAppService _pacienteAppService;

        public FileUploadController(IPacienteAppService pacienteAppService)
        {
            _pacienteAppService = pacienteAppService;
        }

        [HttpPost("uploadPacienteFiles")]
        [AbpAuthorize(PermissionNames.Pages_Pacientes)]
        public async Task<ApiResponse<List<PatientDocumentDto>>> UploadPacienteFiles(
            [FromForm] string patientId,
            [FromForm] List<IFormFile> files)
        {
            try
            {
                return await _pacienteAppService.UploadPacienteFilesAsync(patientId, files);
            }
            catch (Exception ex)
            {
                Logger.Error("Error in UploadPacienteFiles", ex);
                throw;
            }
        }
    }
}