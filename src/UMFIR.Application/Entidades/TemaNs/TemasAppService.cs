using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Runtime.Security;
using Abp.Runtime.Session;
using Abp.UI;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.PreguntasNs;
using UMFIR.Entidades.RepuestaNS;
using UMFIR.Entidades.TemasNs.Dto;

namespace UMFIR.Entidades.TemasNs
{
    [AbpAuthorize(PermissionNames.Pages_Pacientes)]
    public class TemasAppService : AsyncCrudAppService<Tema, TemasDto, int, PagedTemasResultRequestDto, TemasDto, TemasDto>, ITemasAppService
    {

        private readonly IRepository<Tema> _temasRepository;
        private readonly IRepository<Pregunta> _preguntaRepository;
        private readonly IRepository<ExamenRespuesta> _respuestaRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public TemasAppService(
            IRepository<Tema, int> temasRepository,
            IRepository<Tema> temasRepository1,
            IRepository<Pregunta> preguntaRepository,
            IRepository<ExamenRespuesta> respuestaRepository,
            IAbpSession abpSession,
           LogInManager logInManager) : base(temasRepository)
        {
            _temasRepository = temasRepository1;
            _preguntaRepository = preguntaRepository;
            _respuestaRepository = respuestaRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }



        public async Task<Tema> Registrar(Tema entity)
        {


            var Tema = _temasRepository.GetAll()
                                            .Where(x => x.NombreTema == entity.NombreTema)
                                            .AsNoTracking()
                                            .FirstOrDefault();

            if (Tema.Id != entity.Id && (Tema != null && Tema.Id > 0))
            {
                throw new UserFriendlyException("Tema existe", "Este código de Tema ya esta en uso");
            }

            Tema.TenantId = _abpSession.TenantId.Value;
            Tema.UserName = _abpSession.UserId.ToString();
            Tema.IsActive = true;
            Tema.FechaCreacion = DateTime.Now;
            await _temasRepository.InsertOrUpdateAsync(entity);
            Tema = _temasRepository.GetAll()
                                          .Where(x => x.NombreTema == entity.NombreTema)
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


            return Tema;
        }

        public Task<Tema> getIdentificacion(string nombreTema)
        {
            var result = new Tema();
            if (!String.IsNullOrEmpty(nombreTema))
            {
                result = Repository.GetAll()
                                          .Where(x => x.NombreTema == nombreTema)
                                          .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public async Task<Tema> Obtener(int id)
        {
            if (id <= 0)
            {
                return null; // Devuelve null si el ID no es válido
            }

            var tema = await _temasRepository.GetAll()
                                   .Include(t => t.Preguntas)
                                   .ThenInclude(p => p.Respuesta)
                                    .FirstOrDefaultAsync(t => t.Id == id);

            return tema;
        }
        public override async Task<TemasDto> CreateAsync(TemasDto input)
        {
            CheckCreatePermission();

            var Tema = ObjectMapper.Map<Tema>(input);
            Tema.TenantId = 0;
            Tema.UserName = _abpSession.GetUserId().ToString();
            Tema.IsActive = true;
            Tema.FechaCreacion = DateTime.Now;
            Tema.NombreTema = input.NombreTema;
            Tema.Orden = input.Orden;
            var result = await _temasRepository.InsertAsync(Tema);
            /*  var pregunta = ObjectMapper.Map<Pregunta>(input.Preguntas);
             var result1 = await _preguntaRepository.InsertAsync(pregunta);
             var respuesta = ObjectMapper.Map<Respuesta>(pregunta.Respuesta );
             respuesta.PreguntaId = result1.Id;
             var result2 = await _respuestaRepository.InsertAsync(respuesta);
              */
            //result.ListaHistClinicaActuals = lista;

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }


        public override async Task<TemasDto> UpdateAsync(TemasDto input)
        {
            CheckUpdatePermission();
            var Tema = await _temasRepository.GetAsync(input.Id);
            MapToEntity(input, Tema);
            //var pregunta = ObjectMapper.Map<Pregunta>(input.Preguntas);
            // var result1 = await _preguntaRepository.UpdateAsync(pregunta);
            //var respuesta = ObjectMapper.Map<Respuesta>(pregunta.Respuestas);
            //var result = await _respuestaRepository.UpdateAsync(respuesta);
            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(Tema);
        }
        public override Task<PagedResultDto<TemasDto>> GetAllAsync(PagedTemasResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _temasRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NombreTema.Contains(input.Keyword)
                                                                                     || x.NombreTema.Contains(input.Keyword))
                                     .ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<Tema> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<TemasDto>(query.Count(), ObjectMapper.Map<List<TemasDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<TemasDto>(0, new List<TemasDto>());
                return Task.FromResult(result);
            }
        }

        protected override IQueryable<Tema> CreateFilteredQuery(PagedTemasResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                return (IQueryable<Tema>)Repository.GetAll()
                                          .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NombreTema.Contains(input.Keyword))
                                          ;



                // return (IQueryable<Paciente>)result.ToList();
            }
            catch (Exception e)
            {
                Tema _pac = new();

                return (IQueryable<Tema>)_pac;
            }





        }




        protected override void MapToEntity(TemasDto updateInput, Tema entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.NombreTema = updateInput.NombreTema;
            entity.Orden = updateInput.Orden;
            //if (updateInput.ListaHistClinicaActuals.Count()> 0) { 
            //entity.ListaHistClinicaActuals = updateInput.ListaHistClinicaActuals;
            //}
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var Tema = await _temasRepository.GetAsync(input.Id);
            await _temasRepository.DeleteAsync(Tema);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }


    }
}
