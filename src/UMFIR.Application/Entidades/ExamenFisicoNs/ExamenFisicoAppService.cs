using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Runtime.Session;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.AutorizacionMedicaNs;
using UMFIR.Entidades.CitaNs;
using UMFIR.Entidades.ExamenFisicoNs;
using UMFIR.Entidades.ExamenFisicoNs.Dto;
using UMFIR.Entidades.ListaValoresNs;
using UMFIR.Entidades.PacienteNs;
using PagedExamenFisicoResultRequestDto = UMFIR.Entidades.ExamenFisicoNs.Dto.PagedExamenFisicoResultRequestDto;

namespace MiProyecto.ExamenesFisicos
{

    public class ExamenFisicoAppService : AsyncCrudAppService<ExamenFisico, ExamenFisicoDto, int, PagedExamenFisicoResultRequestDto, ExamenFisicoDto, ExamenFisicoDto>, IExamenFisicoAppService
    {



        private readonly IRepository<RespuestaExamenFisico> _respuestaRepository;
        private readonly IRepository<ExamenFisico> _appRepository;
        private readonly ListaValoresAppService _listRepository;
        private readonly AutorizacionMedicaAppService _autRepository;
        private readonly CitaAppService _citatRepository;
        private readonly PacienteAppService _pacienteRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public ExamenFisicoAppService(
              IRepository<ExamenFisico> apprepository,
               IRepository<ExamenFisico, int> repository1,
                IRepository<RespuestaExamenFisico> repository,
                    ListaValoresAppService listRepository,
                    PacienteAppService pacienteAppService,
                    CitaAppService citatRepository,
                    IAbpSession abpSession,
                     LogInManager logInManager
            ) : base(repository1)
        {
            _appRepository = apprepository;
            _respuestaRepository = repository;
            _abpSession = abpSession;
            _logInManager = logInManager;
            _listRepository = listRepository;
            _pacienteRepository = pacienteAppService;
            _citatRepository = citatRepository;
        }
        public override async Task<PagedResultDto<ExamenFisicoDto>> GetAllAsync(PagedExamenFisicoResultRequestDto input)
        {
            if (input == null) input = new PagedExamenFisicoResultRequestDto();
            var filtro = input.Filter ?? string.Empty;
            var especialidad = input.Especialidad ?? string.Empty;

            try
            {
                var query = Repository.GetAll()
                    .WhereIf(!filtro.IsNullOrWhiteSpace(), x =>
                        (x.Caracteristica != null && x.Caracteristica.Contains(filtro)) ||
                        (x.Pregunta != null && x.Pregunta.Contains(filtro)))
                    .WhereIf(!especialidad.IsNullOrWhiteSpace(), x => x.Especialidad == especialidad)
                    .WhereIf(true, x => x.IsActive) // mantener solo activos; quitar si no aplica
                    ;

                var totalCount = await query.CountAsync();

                var lista = await query
                    .OrderBy(e => e.Especialidad)
                    .ThenBy(e => e.ordengrupo)
                    .ThenBy(e => e.Orden)
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToListAsync();

                return new PagedResultDto<ExamenFisicoDto>(totalCount, ObjectMapper.Map<List<ExamenFisicoDto>>(lista));
            }
            catch (Exception ex)
            {
                // Optional: log error
                return new PagedResultDto<ExamenFisicoDto>(0, new List<ExamenFisicoDto>());
            }
        }

        //public override async Task<PagedResultDto<RespuestaExamenFisico>> GetAllAsync(PagedExamenFisicoResultRequestDto input)
        //{
        //    var query = _respuestaRepository.GetAll()
        //       .WhereIf(!string.IsNullOrWhiteSpace(input.idPaciente.ToString()), e => e.PacienteId == input.idPaciente)
        //       ;

        //    var totalCount = await query.CountAsync();
        //    try
        //    {
        //        var lista = await query
        //                 .OrderBy(e => e.ExamenFisico.Caracteristica)
        //                 .ThenBy(e => e.ExamenFisico.Especialidad)
        //                 .Skip(input.SkipCount)
        //                 .Take(input.MaxResultCount)
        //                 .ToListAsync(); // Usar versión asíncrona

        //        // Mapear entidades a DTOs
        //        var dtos = ObjectMapper.Map<List<RespuestaExamenFisico>>(lista);

        //        // Devolver resultado paginado
        //        return new PagedResultDto<RespuestaExamenFisico>(totalCount, dtos);

        //    }
        //    catch (System.Exception ex)
        //    {
        //        var mensaje = ex.Message;
        //        throw;
        //    }



        //}

        [AbpAuthorize]
        public async Task<List<ExamenFisicoDto>> GetByEspecialidadAsync(string especialidad)
        {
            var examenes = await Repository.GetAll()
                .Where(e => e.Especialidad == especialidad && e.IsActive)
                .OrderBy(e => e.Caracteristica)
                .ThenBy(e => e.Orden)
                .ToListAsync();

            return ObjectMapper.Map<List<ExamenFisicoDto>>(examenes);
        }


        public async Task<string> GuardarRespuestaAsync(int? nIdePaciente, List<RespuestaExamenFisico> input)
        {
            if (nIdePaciente == null || input == null || !input.Any())
                throw new ArgumentException("Los datos del examen físico no pueden estar vacíos.");
            try
            {
                ExamenFisicoPaciente _efp;
                foreach (var examen in input)
                {
                    
                    _efp = new();
                    _efp.IdPaciente = nIdePaciente; // Asegurar que se asigne correctamente
                    _efp.Pregunta = examen.ExamenFisico.Pregunta;
                    _efp.Respuesta1 = examen.ExamenFisico.Respuesta1;
                    _efp.Respuesta2 = examen.ExamenFisico.Respuesta2;
                    _efp.Respuesta3 = examen.ExamenFisico.Respuesta3;
                    _efp.Respuesta4 = examen.ExamenFisico.Respuesta4;
                    _efp.Respuesta5 = examen.ExamenFisico.Respuesta5;
                    _efp.Caracteristica = examen.ExamenFisico.Caracteristica;
                    _efp.Comentarios = examen.ExamenFisico.Comentarios;
                    _efp.Especialidad = examen.ExamenFisico.Especialidad;
                    _efp.Orden = examen.ExamenFisico.Orden;
                    _efp.ordengrupo = examen.ExamenFisico.ordengrupo;
                    _efp.respuestaseleccionada = examen.ExamenFisico.respuestaseleccionada;
                    _efp.TipoPersona = examen.ExamenFisico.TipoPersona;
                    _efp.IsActive = examen.ExamenFisico.IsActive;
                    _pacienteRepository.GuardarExamenFisico(_efp);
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


    }
}