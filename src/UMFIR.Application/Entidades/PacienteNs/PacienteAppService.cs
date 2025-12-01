using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Runtime.Security;
using Abp.Runtime.Session;
using Abp.UI;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NPOI.HPSF;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.DocumentoNs;
using UMFIR.Entidades.ExamenFisicoNs;
using UMFIR.Entidades.ExamenFisicoNs.Dto;
using UMFIR.Entidades.HistorialClinicoActualNs;
using UMFIR.Entidades.PacienteNs.Dto;
using UMFIR.Shared;

namespace UMFIR.Entidades.PacienteNs
{
      [AbpAuthorize(PermissionNames.Pages_Users,PermissionNames.Pages_Pacientes, PermissionNames.Pages_GrupoPacientes)]

    public class PacienteAppService : AsyncCrudAppService<Paciente, PacienteDto, int, PagedPacientetResultRequestDto, PacienteDto, PacienteDto>, IPacienteAppService
    {

        private readonly IRepository<Paciente> _pacienteRepository;
        private readonly IRepository<HistorialClinicoActual> _historialRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        private readonly IRepository<ExamenFisicoPaciente> _efPacienteRepository;
        private readonly IRepository<HistoriaClinicaPaciente> _historiaClinicaRepository;
        private readonly IRepository<ExamenFisico> _preguntaExamenFisicoRepository;
        private readonly IRepository<Recetario> _recetarioRepository;
        private readonly IWebHostEnvironment _webHostEnvironment; 
        private readonly FileStorageSettings _settings;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<AppDocument> _appDocumentRepository;
        public PacienteAppService(
            IRepository<Paciente, int> pacienteRepository,
            IRepository<Paciente> pacientRepository,
            IRepository<HistorialClinicoActual> historialRepository,
            IRepository<HistoriaClinicaPaciente> historiaClinicaRepository,
            IAbpSession abpSession,
            IRepository<ExamenFisicoPaciente> efPacienteRepository,
            IRepository<Recetario> recetarioRepository,
            IRepository<ExamenFisico> preguntaExamenFisicoRepository,
            IWebHostEnvironment webHostEnvironment,
            IRepository<AppDocument> appDocumentRepository, 
            IUnitOfWorkManager unitOfWorkManager,
            IOptions<FileStorageSettings> settings,
            LogInManager logInManager) : base(pacienteRepository)
        {
            _unitOfWorkManager = unitOfWorkManager;
            _pacienteRepository = pacientRepository;
            _abpSession = abpSession;
            _historialRepository = historialRepository;
            _logInManager = logInManager;
            _efPacienteRepository = efPacienteRepository;
            _recetarioRepository = recetarioRepository;
            _webHostEnvironment = webHostEnvironment;
            _settings = settings.Value;
            _historiaClinicaRepository = historiaClinicaRepository;
            _preguntaExamenFisicoRepository = preguntaExamenFisicoRepository;
            _appDocumentRepository = appDocumentRepository; 
        }

        public async Task<Paciente> Registrar(Paciente entity)
        {


            var paciente = _pacienteRepository.GetAll()
                                            .Where(x => x.Identificacion == entity.Identificacion)
                                            .AsNoTracking()
                                            .FirstOrDefault();

            if (paciente.Id != entity.Id && (paciente != null && paciente.Id > 0))
            {
                throw new UserFriendlyException("Paciente existe", "Este código de paciente ya esta en uso");
            }

            paciente.TenantId = _abpSession.TenantId.Value;
            paciente.UserName = _abpSession.UserId.ToString();
            paciente.IsActive = true;
            paciente.Fecha = DateTime.Now;
            await _pacienteRepository.InsertOrUpdateAsync(entity);
            paciente = _pacienteRepository.GetAll()
                                          .Where(x => x.Identificacion == entity.Identificacion)
                                          .AsNoTracking()
                                          .FirstOrDefault();


            //var listaHistorialClinicoActual = _historialRepository.GetAll()
            //                      .Where(x => x.IdPaciente == entity.Id)
            //                      .ToList();

            //foreach (var item in listaHistorialClinicoActual)
            //{
            //    _historialRepository.Delete(item);
            //}
            //var lista = new List<HistorialClinicoActual>();
            //foreach (var item in entity.ListaHistClinicaActuals)
            //{
            //    item.IdPaciente = entity.Id;
            //    await _historialRepository.InsertOrUpdateAsync(item);
            //    lista.Add(item);
            //}
            //paciente.ListaHistClinicaActuals = lista;


            return paciente;
        }

        public Task<Paciente> getIdentificacion(string cIdentificacion)

        {
            var result = new Paciente();
            if (!String.IsNullOrEmpty(cIdentificacion))
            {
                result = Repository.GetAll()
                                          .Where(x => x.Identificacion == cIdentificacion)
                                          .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public Task<Paciente> getNss(string cNss)

        {
            var result = new Paciente();
            if (!String.IsNullOrEmpty(cNss))
            {
                result = Repository.GetAll()
                                          .Where(x => x.Nss == cNss)
                                          .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public Task<Paciente> Obtener(int id)
        {
            var result = new Paciente();
            if (id > 0)
            {
                //var listaHistorialClinicoActual = _historialRepository.GetAll()
                //               .Where(x => x.IdPaciente == id)
                //               .ToList();
                result = Repository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();
                //result.ListaHistClinicaActuals= listaHistorialClinicoActual;
            }

            return Task.FromResult(result);
        }
        public Task<int> getPacienteSeguro(int id)
        {
            int result = 0;
            if (id > 0)
            {
                var _result = new Paciente();
                _result = Repository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();
                if (!_result.IdSeguro.ToString().IsNullOrEmpty())
                {
                    result = Convert.ToInt32(_result.IdSeguro.ToString());
                }
                else
                {
                    result = 0;
                }

            }

            return Task.FromResult<int>(result);
        }
        public override async Task<PacienteDto> CreateAsync(PacienteDto input)
        {
            CheckCreatePermission();
            try
            {
                var paciente = ObjectMapper.Map<Paciente>(input);
                var tenantId = _abpSession.TenantId;
                if (tenantId == null)
                { paciente.TenantId = 0; }
                else
                { paciente.TenantId = tenantId.Value; }
                paciente.UserName = _abpSession.GetUserId().ToString();
                paciente.IsActive = true;
                paciente.Fecha = DateTime.Now;
                paciente.IdSeguro = input.IdSeguro;
                paciente.Direccion = input.Direccion;
                paciente.Nss = input.Nss;
                paciente.Sexo = input.Sexo;
                paciente.Tutor = input.Tutor;
                paciente.Correo = input.Correo;
                paciente.numeroAfiliado = input.numeroAfiliado;
                var result = await _pacienteRepository.InsertAsync(paciente);


                //result.ListaHistClinicaActuals = lista;
                await CurrentUnitOfWork.SaveChangesAsync();
                return MapToEntityDto(result);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

 
        public override async Task<PacienteDto> UpdateAsync(PacienteDto input)
        {
            CheckUpdatePermission();
            var paciente = await _pacienteRepository.GetAsync(input.Id);
            MapToEntity(input, paciente);


            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(paciente);
        }
        public override Task<PagedResultDto<PacienteDto>> GetAllAsync(PagedPacientetResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            var keyword = input.Keyword.ToLower();
            try
            {


                var query = _pacienteRepository.GetAll()
                                               .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                                                        (x.NombresCompleto?.ToLower().Contains(keyword) ?? false) ||
                                                        (x.Identificacion?.ToLower().Contains(keyword) ?? false) ||
                                                        (x.Telefono?.ToLower().Contains(keyword) ?? false)
                                                    )
                                                 .ToList();


                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                //if (query.Count < 10) { input.SkipCount = query.Count-1; }
                //if (input.SkipCount == 1) { input.SkipCount =0; }
                List<Paciente> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<PacienteDto>(query.Count(), ObjectMapper.Map<List<PacienteDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<PacienteDto>(0, new List<PacienteDto>());
                return Task.FromResult(result);
            }
        }

        public Task<List<ConsultaPacienteDto>> GetConsulta(PagedPacientetResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _pacienteRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NombresCompleto.Contains(input.Keyword)
                                                                                     || x.Identificacion.Contains(input.Keyword))
                                     .ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                ConsultaPacienteDto cp = new();
                List<ConsultaPacienteDto> listadoPaciente = new();
                List<Paciente> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();
                foreach (var item in lista)
                {
                    cp = new();
                    cp.Id = item.Id;
                    cp.Identificacion = item.Identificacion;
                    cp.NombresCompleto = item.NombresCompleto;
                    cp.Sexo = item.Sexo == "M" ? "Masculino" : "Femenino";
                    cp.Telefono = item.Telefono;
                    cp.Correo = item.Correo;
                    cp.Nss = item.Nss;
                    listadoPaciente.Add(cp);
                }

                return Task.FromResult(listadoPaciente);
            }
            catch (Exception e)
            {
                ConsultaPacienteDto cp = new();
                List<ConsultaPacienteDto> listadoPaciente = new();
                return Task.FromResult(listadoPaciente);
            }
        }

        protected override IQueryable<Paciente> CreateFilteredQuery(PagedPacientetResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                return (IQueryable<Paciente>)Repository.GetAll()
                                          .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NombresCompleto.Contains(input.Keyword) || x.Identificacion.Contains(input.Keyword))
                                          ;



                // return (IQueryable<Paciente>)result.ToList();
            }
            catch (Exception e)
            {
                Paciente _pac = new();

                return (IQueryable<Paciente>)_pac;
            }





        }

        protected override void MapToEntity(PacienteDto updateInput, Paciente entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.NombresCompleto = updateInput.NombresCompleto;
            entity.Identificacion = updateInput.Identificacion;
            entity.Telefono = updateInput.Telefono;
            entity.Correo = updateInput.Correo;
            entity.FecNac = updateInput.FecNac;
            entity.UserName = _abpSession.UserId.Value.ToString();
            entity.TenantId = _abpSession.TenantId.Value;
            entity.IsActive = updateInput.IsActive;
            entity.Fecha = DateTime.Now;
            entity.Sexo = updateInput.Sexo;
            entity.IdSeguro = updateInput.IdSeguro;
            entity.Direccion = updateInput.Direccion;
            entity.Tutor = updateInput.Tutor;
            entity.Nss = updateInput.Nss;
            entity.numeroAfiliado = updateInput.numeroAfiliado;
            //if (updateInput.ListaHistClinicaActuals.Count()> 0) { 
            //entity.ListaHistClinicaActuals = updateInput.ListaHistClinicaActuals;
            //}
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var paciente = await _pacienteRepository.GetAsync(input.Id);
            await _pacienteRepository.DeleteAsync(paciente);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
     

        private void ValidateInput(UploadPacienteFileDto input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            if (string.IsNullOrWhiteSpace(input.PatientId))
                throw new ArgumentException("El ID del paciente es requerido", nameof(input.PatientId));

            if (string.IsNullOrWhiteSpace(input.FileName))
                throw new ArgumentException("El nombre del archivo es requerido", nameof(input.FileName));

            if (string.IsNullOrWhiteSpace(input.FileContent))
                throw new ArgumentException("El contenido del archivo es requerido", nameof(input.FileContent));
        }
        public bool ValidateFileExtension(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;

            string extension = Path.GetExtension(fileName).ToLower();
            return true;
        }
 
        public async void GuardarExamenFisico(ExamenFisicoPaciente input)
        {
            CheckCreatePermission();
            var result = await _efPacienteRepository.InsertAsync(input);


        }
       public async void GuardarEditarExamenFisico(ExamenFisicoPaciente input)
        {
            CheckCreatePermission();
            var result = await _efPacienteRepository.UpdateAsync(input);


        }
        public async Task<PagedResultDto<ExamenFisicoPacienteDto>> GetExmanePaciente(PagedPacientetResultRequestDto input, int nIdPaciente)
        {

            if (nIdPaciente  == null)
            {
                nIdPaciente = 0;
            }
            if (input.Keyword == null || input.Keyword == "null" || input.Keyword == "0")
            {
                input.Keyword = "";
            }
            var query = _efPacienteRepository.GetAll()
                    .Where(e => e.IdPaciente == nIdPaciente)
               // .WhereIf(!string.IsNullOrWhiteSpace(input.Keyword), e => e.Caracteristica  == input.Keyword   )

               .OrderBy(e => e.Orden);




            var totalCount = query.Count();
            try
            {
                var lista = query
                         .OrderBy(e => e.Especialidad)
                         .ThenBy(e => e.ordengrupo)
                         .Skip(input.SkipCount)
                         .Take(input.MaxResultCount)
                         .ToList(); // Usar versión asíncrona

                // Mapear entidades a DTOs
                var dtos = ObjectMapper.Map<List<ExamenFisicoPacienteDto>>(lista);

                // Devolver resultado paginado
                return new PagedResultDto<ExamenFisicoPacienteDto>(totalCount, dtos);

            }
            catch (System.Exception ex)
            {
                var mensaje = ex.Message;
                throw;
            }



        }

        public async Task<List<string>> GetCaracteristicasAsync(int nIdPaciente)
        {
            try
            {
                var lista = await _efPacienteRepository.GetAll()
                    .Where(e => e.IdPaciente == nIdPaciente)
                    .OrderBy(e => e.Orden)
                    .Select(e => e.Caracteristica)
                    .ToListAsync(); // ⚡ Ahora es asíncrono

                return lista;
            }
            catch (Exception ex)
            {
                // Manejo de errores mejorado
                throw new Exception($"Error al obtener características del paciente {nIdPaciente}: {ex.Message}", ex);
            }
        }

        public async Task<string> GuardarRespuestaAsync(int? nIdePaciente, List<ExamenFisicoPaciente> input)
        {
            if (input == null || input == null || !input.Any())
                throw new ArgumentException("Los datos del examen físico no pueden estar vacíos.");
            try
            {
                int nid = 0; 
                foreach (var examen in input)
                {
                  var _efp =await _efPacienteRepository.GetAll()
                                .Where(e => e.IdPaciente == nIdePaciente && e.Id==examen.Id).FirstOrDefaultAsync();
                    
                    _efp.IdPaciente = nIdePaciente; // Asegurar que se asigne correctamente
                    _efp.Comentarios = examen.Comentarios;
                    _efp.respuestaseleccionada = examen.respuestaseleccionada;
                    var result = await _efPacienteRepository.UpdateAsync(_efp);



                }

                await CurrentUnitOfWork.SaveChangesAsync();
                return "OK";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar el examen físico: {ex.Message}");
                return "ERROR";  // Devolver después de loguear el error
            }
        }
        // Verificar si ya existe una respuesta para este examen y paciente


        //documentos
        
        /// <summary>
        /// Obtiene la lista de documentos de un paciente
        /// </summary>
        [HttpGet]
        public async Task<ApiResponse<List<PatientDocumentDto>>> GetPatientDocuments(string patientId)
        {
            try
            {
                int _idPaciente = 0;
                string identificador = "";

                if (patientId.IsNullOrEmpty())
                {
                    return new ApiResponse<List<PatientDocumentDto>>
                    {
                        Success = false,
                        Message = "ID de paciente no proporcionado",
                        Data = new List<PatientDocumentDto>()
                    };
                }

                _idPaciente = int.Parse(patientId);
                var paciente = _pacienteRepository.GetAll()
                              .FirstOrDefault(x => x.Id == _idPaciente);

                if (paciente == null)
                {
                    return new ApiResponse<List<PatientDocumentDto>>
                    {
                        Success = false,
                        Message = "Paciente no encontrado",
                        Data = new List<PatientDocumentDto>()
                    };
                }

                identificador = paciente.Identificacion;

                // MEJORA: Usar Path.Combine con normalización multiplataforma
                // Usar la misma ruta que UploadPacienteFilesAsync: ContentRootPath + _settings.BasePath + identificador
                string folderPath = Path.Combine(
                    _webHostEnvironment.ContentRootPath,
                    _settings.BasePath,
                    identificador
                );
                folderPath = Path.GetFullPath(folderPath); // Normalizar ruta

                if (!Directory.Exists(folderPath))
                {
                    return new ApiResponse<List<PatientDocumentDto>>
                    {
                        Success = true,
                        Message = "No hay documentos para este paciente",
                        Data = new List<PatientDocumentDto>()
                    };
                }

                // Obtener documentos desde la base de datos
                var dbDocuments = await _appDocumentRepository.GetAll()
                    .Where(x => x.ModuleName == "Pacientes" &&
                                x.Identifier == identificador &&
                                x.IsActive &&
                                !x.IsDeleted)
                    .OrderByDescending(x => x.UploadDate)
                    .ToListAsync();

                var documentsList = new List<PatientDocumentDto>();

                foreach (var dbDoc in dbDocuments)
                {
                    try
                    {
                        // Verificar que el archivo físico existe
                        if (File.Exists(dbDoc.FilePath))
                        {
                            var fileInfo = new FileInfo(dbDoc.FilePath);

                            // Crear URL relativa desde wwwroot para servir archivos estáticos
                            // Los archivos están en wwwroot/uploads/{cedula}, URL debe ser /uploads/{cedula}/archivo
                            string wwwrootPath = Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");
                            string relativePath = Path.GetRelativePath(wwwrootPath, dbDoc.FilePath);
                            string fileUrl = "/" + relativePath.Replace(Path.DirectorySeparatorChar, '/');

                            var document = new PatientDocumentDto
                            {
                                Id = dbDoc.Id,
                                Name = dbDoc.OriginalFileName,
                                Path = dbDoc.FilePath,
                                Url = fileUrl,
                                Size = dbDoc.FileSize,
                                UploadDate = dbDoc.UploadDate.ToString("yyyy-MM-dd"),
                                Description = dbDoc.Description,
                                Category = dbDoc.Category,
                                Tags = dbDoc.Tags,
                                MimeType = dbDoc.MimeType
                            };

                            documentsList.Add(document);
                        }
                        else
                        {
                            // Marcar como inactivo si el archivo no existe
                            dbDoc.IsActive = false;
                            await _appDocumentRepository.UpdateAsync(dbDoc);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log del error pero continuar con otros archivos
                        // _logger?.LogWarning($"Error procesando documento {dbDoc.FileName}: {ex.Message}");
                        continue;
                    }
                }

                return new ApiResponse<List<PatientDocumentDto>>
                {
                    Success = true,
                    Message = $"{documentsList.Count} documentos encontrados",
                    Data = documentsList
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<PatientDocumentDto>>
                {
                    Success = false,
                    Error = $"Error al obtener documentos: {ex.Message}",
                    Data = new List<PatientDocumentDto>()
                };
            }
        }

        /// <summary>
        /// Sube archivos de documentos para un paciente específico
        /// </summary>
        /// <param name="patientId">ID del paciente</param>
        /// <param name="files">Archivos a subir</param>
        /// <returns>Respuesta con los documentos subidos</returns>
        [HttpPost("uploadPacienteFiles")]
        [Consumes("multipart/form-data")]
        public async Task<ApiResponse<List<PatientDocumentDto>>> UploadPacienteFilesAsync(
            [FromForm] string patientId,
            [FromForm] List<IFormFile> files)
        {
            try
            {
                int _idPaciente = 0;
                string identificador = "";

                if (!patientId.IsNullOrEmpty())
                {
                    _idPaciente = int.Parse(patientId);
                    var paciente = _pacienteRepository.GetAll()
                                   .FirstOrDefault(x => x.Id == _idPaciente);

                    if (paciente == null)
                    {
                        throw new UserFriendlyException("Paciente no encontrado");
                    }

                    identificador = paciente.Identificacion;
                }

                var results = new List<PatientDocumentDto>();
                var errors = new List<string>();

                // MEJORA: Usar Path.Combine multiplataforma
                string folderPath = Path.Combine(
                    _webHostEnvironment.ContentRootPath,
                    _settings.BasePath,
                    identificador
                );
                folderPath = Path.GetFullPath(folderPath); // Normalizar ruta

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                foreach (var file in files)
                {
                    if (file != null && file.Length > 0)
                    {
                        PatientDocumentDto uploadedFile = null;
                        int maxRetries = 3;

                        if (!ValidateFileExtension(file.FileName))
                        {
                            errors.Add($"Extensión de archivo no permitida para {file.FileName}");
                            continue;
                        }

                        for (int retry = 0; retry < maxRetries; retry++)
                        {
                            try
                            {
                                // Generar nombre único
                                var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
                                var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
                                var fileExtension = Path.GetExtension(file.FileName);
                                string fileName = SanitizeFileName(
                                    $"{patientId}_{identificador}_{fileNameWithoutExtension}-{timestamp}{fileExtension}"
                                );

                                string filePath = Path.Combine(folderPath, fileName);
                                filePath = Path.GetFullPath(filePath); // Normalizar ruta

                                // Guardar archivo físicamente
                                using (var stream = new FileStream(
                                    filePath,
                                    FileMode.Create,
                                    FileAccess.Write,
                                    FileShare.None,
                                    bufferSize: 8192,
                                    useAsync: true))
                                {
                                    await file.CopyToAsync(stream);
                                    await stream.FlushAsync();
                                }

                                // Verificar que el archivo se escribió correctamente
                                if (File.Exists(filePath))
                                {

                                    var fileInfo = new FileInfo(filePath);

                                    // Crear URL relativa desde wwwroot para servir archivos estáticos
                                    // Los archivos están en wwwroot/uploads/{cedula}, URL debe ser /uploads/{cedula}/archivo
                                    string wwwrootPath = Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");
                                    string relativePath = Path.GetRelativePath(wwwrootPath, filePath);
                                    string fileUrl = "/" + relativePath.Replace(Path.DirectorySeparatorChar, '/');

                                    // Determinar categoría automáticamente por extensión
                                    string category = DetermineCategory(fileExtension);

                                    // Guardar información en la base de datos
                                    var appDocument = new AppDocument
                                    {
                                        TenantId = AbpSession.TenantId,
                                        ModuleName = "Pacientes",
                                        Identifier = identificador,
                                        FileName = fileName,
                                        OriginalFileName = file.FileName,
                                        FilePath = filePath,
                                        MimeType = file.ContentType,
                                        FileSize = fileInfo.Length,
                                       // Description = scanResult.ExtractedFieldsJson, // Se puede actualizar después
                                        Category = category, // Auto-detectada
                                        Tags = null, // Se puede actualizar después
                                        IsActive = true,
                                        UploadDate = DateTime.UtcNow,
                                        RelatedEntityId = _idPaciente,
                                        RelatedEntityType = "Patient"
                                    };

                                    await _appDocumentRepository.InsertAsync(appDocument);
                                    await CurrentUnitOfWork.SaveChangesAsync();

                                    uploadedFile = new PatientDocumentDto
                                    {
                                        Id = appDocument.Id,
                                        Name = fileName,
                                        Path = filePath,
                                        Url = fileUrl,
                                        Size = fileInfo.Length,
                                        UploadDate = fileInfo.CreationTime.ToString("yyyy-MM-dd"),
                                        Description = null,
                                        Category = category,
                                        Tags = null,
                                        MimeType = file.ContentType
                                    };

                                    results.Add(uploadedFile);
                                    break; // Éxito, salir del loop de reintentos
                                }
                            }
                            catch (IOException ioEx) when (retry < maxRetries - 1)
                            {
                                // Esperar antes de reintentar
                                await Task.Delay(100 * (retry + 1));
                            }
                            catch (Exception ex)
                            {
                                errors.Add($"Error subiendo {file.FileName}: {ex.Message}");
                                break; // No reintentar en otros tipos de errores
                            }
                        }
                    }
                }

                // Esperar antes de devolver respuesta
                await Task.Delay(100);

                // Obtener lista actualizada de documentos
                var response = await GetPatientDocuments(patientId);

                if (errors.Any())
                {
                    response.Message = $"{response.Message}. Algunos archivos no pudieron subirse: {string.Join(", ", errors)}";
                }

                return response;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException($"Error al subir los archivos: {ex.Message}");
            }
        }

        // Método auxiliar para determinar categoría por extensión
        private string DetermineCategory(string fileExtension)
        {
            return fileExtension?.ToLowerInvariant() switch
            {
                ".pdf" => "Documento",
                ".doc" or ".docx" => "Documento",
                ".jpg" or ".jpeg" or ".png" or ".gif" => "Imagen",
                ".xls" or ".xlsx" => "Hoja de Cálculo",
                ".mp4" or ".avi" or ".mov" => "Video",
                ".mp3" or ".wav" => "Audio",
                ".zip" or ".rar" => "Archivo Comprimido",
                _ => "Otros"
            };
        }
        private string SanitizeFileName(string fileName)
        {
            // Remover caracteres inválidos multiplataforma
            char[] invalidChars = Path.GetInvalidFileNameChars();
            foreach (char c in invalidChars)
            {
                fileName = fileName.Replace(c, '_');
            }

            // Remover espacios múltiples y reemplazar espacios por guiones bajos
            fileName = System.Text.RegularExpressions.Regex.Replace(fileName, @"\s+", "_");

            return fileName;
        }

         

        private async Task<bool> IsFileLockedAsync(string filePath, int maxRetries = 3)
        {
            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        return false; // El archivo no está bloqueado
                    }
                }
                catch (IOException)
                {
                    if (i == maxRetries - 1)
                        return true; // El archivo está bloqueado después de todos los reintentos

                    await Task.Delay(100 * (i + 1));
                }
            }
            return true;
        }

        //Recetario
        public async void GuardarRecetario(Recetario input)
        {

            try
            {
                var recetario = new Recetario
                {
                    IdPaciente = input.IdPaciente,
                    Fecha = input.Fecha,
                    Usuario = input.Usuario,
                    Notas = input.Notas
                };

                await _recetarioRepository.InsertAsync(recetario);
            }

            catch (Exception ex)
            {
                throw new UserFriendlyException("No se encontraron recetarios para este paciente" + ex.Message);

            }


        }
        public async void ActualizarRecetario(Recetario input)
        {
            CheckCreatePermission();
            Recetario _rec = await _recetarioRepository.GetAsync(input.Id);
            _rec.Fecha = DateTime.Now;
            _rec.Usuario = input.Usuario;
            _rec.Notas = input.Notas;

            var result = await _recetarioRepository.UpdateAsync(_rec);
        }
        public async Task<List<Recetario>> GetConsultaRecetario(PagedPacientetResultRequestDto input, int nIdPaciente)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                var recetarios = _recetarioRepository.GetAll()
                    .Where(x => x.IdPaciente == nIdPaciente)
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.Notas.Contains(input.Keyword)).ToList();

                return await Task.FromResult(recetarios);
            }
            catch (Exception e)
            {
                return new List<Recetario>();
            }
        }

        //HistoriaClinicaPaciente
        public async void GuardarHistoriaClinicaPaciente(HistoriaClinicaPaciente input)
    {

        try
        {
            var historiaclinica = new HistoriaClinicaPaciente
            {
                IdPaciente = input.IdPaciente,
                Fecha = input.Fecha,
                Usuario = input.Usuario,
                Notas = input.Notas
            };

            await _historiaClinicaRepository.InsertAsync(historiaclinica);
        }

        catch (Exception ex)
        {
            throw new UserFriendlyException("No se encontraron recetarios para este paciente" + ex.Message);

        }


    }
    public async void ActualizarHistoriaClinicaPaciente(HistoriaClinicaPaciente input)
    {
        CheckCreatePermission();
            HistoriaClinicaPaciente _rec = await _historiaClinicaRepository.GetAsync(input.Id);
        _rec.Fecha = DateTime.Now;
        _rec.Usuario = input.Usuario;
        _rec.Notas = input.Notas;

        var result = await _historiaClinicaRepository.UpdateAsync(_rec);
    }
        public async Task<HistoriaClinicaPaciente> getConsultaHistoriaClinicaPaciente(int nIdPaciente)
        {
            try
            {
                var historiaClinica = await _historiaClinicaRepository.GetAll()
                    .Where(x => x.IdPaciente == nIdPaciente)
                    .OrderByDescending(x => x.Fecha)
                    .FirstOrDefaultAsync();

                if (historiaClinica == null)
                {
                    // ⭐ Retornar un objeto nuevo si no existe
                    return new HistoriaClinicaPaciente
                    {
                        IdPaciente = nIdPaciente,
                        Fecha = DateTime.Now,
                        Usuario = "",
                        Notas = ""
                    };
                }

                return historiaClinica;
            }
            catch (Exception e)
            {
                Logger.Error($"Error al obtener historial clínico del paciente {nIdPaciente}", e);

                return new HistoriaClinicaPaciente
                {
                    IdPaciente = nIdPaciente,
                    Fecha = DateTime.Now,
                    Usuario = "",
                    Notas = ""
                };
            }
        }

        //examen fisicio
        public async Task<List<ExamenFisicoDto>> GetByEspecialidadAsync(string especialidad)
        {
            try
            {
                var examenes = await _preguntaExamenFisicoRepository.GetAll()
                    .Where(e => e.Especialidad == especialidad)
                    .OrderBy(e => e.Caracteristica)
                    .ThenBy(e => e.Orden)
                    .ToListAsync();

                return ObjectMapper.Map<List<ExamenFisicoDto>>(examenes);
            }
            catch (Exception e)
            {
                return new List<ExamenFisicoDto>();

            }
        }
    }
  
}