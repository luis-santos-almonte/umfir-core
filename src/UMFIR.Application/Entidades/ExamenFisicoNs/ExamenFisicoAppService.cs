using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.ExamenFisicoNs.Dto;
using UMFIR.Entidades.HabitosToxicoNs;
using UMFIR.Entidades.PreguntasNs;
using UMFIR.Entidades.RepuestaNS;
using UMFIR.Entidades.TemasNs;

namespace UMFIR.Entidades.ExamenFisicoNs
{
    [AbpAuthorize(PermissionNames.Pages_ExamenFisico)]
    public class ExamenFisicoAppService : AsyncCrudAppService<ExamenFisico, ExamenFisicoDto, int, PagedHTResultRequestDto, ExamenFisicoDto, ExamenFisicoDto>, IExamenFisicoAppService

    {

        private readonly IRepository<ExamenFisico> _appRepository;
        private readonly ITemasAppService TemasRepository;
        IRepository<Tema> _temasRepository1;
        IRepository<Pregunta> _preguntaRepository;
        IRepository<ExamenRespuesta> _respuestaRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public ExamenFisicoAppService(
            IRepository<ExamenFisico, int> appRepository,
            IRepository<ExamenFisico> appRepositorys,
            IRepository<Tema> temasRepository1,
            IRepository<Pregunta> preguntaRepository,
            IRepository<ExamenRespuesta> respuestaRepository,
            IAbpSession abpSession,
           LogInManager logInManager) : base(appRepository)
        {
            _appRepository = appRepositorys;
            _abpSession = abpSession;
            _logInManager = logInManager;
            _temasRepository1 = temasRepository1;
        }


        public Task<PagedResultDto<ExamenFisicoDto>> getExamenFisico(PagedHTResultRequestDto input)
        {
            //que error retorna si no es numerica
            var isNumeric = int.TryParse(input.Keyword, out int n);
            int idPaciente = -1;
            if (isNumeric == true)
            {
                idPaciente = Convert.ToInt32(input.Keyword);
            }
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                var query = _appRepository.GetAll()
                                           .Where(x => x.IdPaciente == idPaciente)
                                           .AsNoTracking()
                                           .OrderByDescending(x => x.Id)
                                           .AsQueryable();

                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<ExamenFisico> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<ExamenFisicoDto>(query.Count(), ObjectMapper.Map<List<ExamenFisicoDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ExamenFisicoDto>(0, new List<ExamenFisicoDto>());
                return Task.FromResult(result);
            }
        }


        public async Task<List<ExamenFisicoDto>> ObtenerAPPId(int id, int idPaciente)
        {
            if (id > 0)
            {
                var examenFisicos = await _appRepository.GetAll()
                    .Include(t => t.ExamenRespuesta)
                    .Where(t => t.Id == id)
                    .ToListAsync();

                return examenFisicos.Select(ef => MapExamenFisicoToDto(ef)).ToList();
            }
            else
            {
                var tema = await _temasRepository1.GetAll()
                    .Include(t => t.Preguntas)
                    .ThenInclude(p => p.Respuesta)
                    .Where(x => x.Id == 1)
                    .FirstOrDefaultAsync();

                var result = new List<ExamenFisicoDto>();

                if (tema != null)
                {
                    foreach (var pregunta in tema.Preguntas)
                    {
                        var exf = new ExamenFisicoDto
                        {
                            IdPaciente = idPaciente,
                            IdPregunta = pregunta.Id,
                            Pregunta = pregunta.PreguntaTexto,
                            ExamenRespuesta = pregunta.Respuesta
                                .Select(respuesta => new ExamenRespuesta
                                {
                                    IdPaciente = idPaciente,
                                    IdPregunta = pregunta.Id,
                                    Respuestalabel = respuesta.RespuestaTexto,
                                    Orden = respuesta.Orden,
                                    IsActive = false
                                })
                                .ToList()
                        };

                        await this.CreateAsync(exf);
                        await CurrentUnitOfWork.SaveChangesAsync();
                        result.Add(exf);
                    }
                }

                return result;
            }
        }

        private ExamenFisicoDto MapExamenFisicoToDto(ExamenFisico examenFisico)
        {
            return new ExamenFisicoDto
            {
                IdPaciente = examenFisico.IdPaciente,
                IdPregunta = examenFisico.IdPregunta,
                Pregunta = examenFisico.Pregunta,
                Id = examenFisico.Id,
                ExamenRespuesta = examenFisico.ExamenRespuesta
                                .Select(respuesta => new ExamenRespuesta
                                {
                                    IdPaciente = examenFisico.IdPaciente,
                                    IdPregunta = examenFisico.IdPregunta,
                                    Respuestalabel = respuesta.Respuestalabel,
                                    Orden = respuesta.Orden,
                                    IsActive = respuesta.IsActive
                                })
                                .ToList()
            };
        }

        public override async Task<ExamenFisicoDto> CreateAsync(ExamenFisicoDto input)
        {
            CheckCreatePermission();
            var ent = ObjectMapper.Map<ExamenFisico>(input);
            var result = await _appRepository.InsertAsync(ent);
            var lista = new List<ExamenFisico>();

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }


        public override async Task<ExamenFisicoDto> UpdateAsync(ExamenFisicoDto input)
        {
            CheckUpdatePermission();
            var ent = await _appRepository.GetAsync(input.Id);
            MapToEntity(input, ent);

            var result = await _appRepository.UpdateAsync(ent);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ent);
        }



        protected override void MapToEntity(ExamenFisicoDto updateInput, ExamenFisico ent)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            ent.IdPaciente = updateInput.IdPaciente;
            ent.IdPregunta = updateInput.IdPregunta;
            ent.Pregunta = updateInput.Pregunta;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var hist = await _appRepository.GetAsync(input.Id);
            await _appRepository.DeleteAsync(hist);
            var hca = await _appRepository.GetAsync(input.Id);
            await _appRepository.DeleteAsync(hca);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }


    }
}
