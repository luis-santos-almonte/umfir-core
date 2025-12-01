using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Abp.UI;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.MotivoConsultaNs;
using UMFIR.Entidades.MotivoConsultaNs.Dto;

namespace UMFIR.Entidades.HistorialClinicoActualNs
{ 
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_GrupoPacientes, PermissionNames.Pages_MotivoConsulta)]

    public class MotivoConsultaAppService : AsyncCrudAppService<MotivoConsulta, MotivoConsultaDto, int, PagedMCResultRequestDto, MotivoConsultaDto, MotivoConsultaDto>, IMotivoConsultaAppService

    {

        private readonly IRepository<MotivoConsulta> _hcaRepository;
        private readonly IRepository<MotivoConsulta> _historialRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public MotivoConsultaAppService(
            IRepository<MotivoConsulta, int> hca1Repository,
            IRepository<MotivoConsulta> hcaRepository,
            IAbpSession abpSession,
           LogInManager logInManager) : base(hcaRepository)
        {
            _hcaRepository = hcaRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public async Task<MotivoConsulta> Registrar(MotivoConsulta entity)
        {


            var hca = _hcaRepository.GetAll()
                                            .Where(x => x.IdPaciente == entity.IdPaciente)
                                            .AsNoTracking()
                                            .FirstOrDefault();

            if (hca.Id != entity.Id && (hca != null && hca.Id > 0))
            {
                throw new UserFriendlyException("Historial Médico existe", "Este código del historial médico  ya esta en uso");
            }

            hca.IdPaciente = entity.IdPaciente;
            hca.IndMovDolor = entity.IndMovDolor;
            hca.IndMovEdema = entity.IndMovEdema;
            hca.IndMovTrastornoDesarrollo = entity.IndMovTrastornoDesarrollo;
            hca.IndMovFaltaMovilidad = entity.IndMovFaltaMovilidad;
            hca.IndMovDificultaMarcha = entity.IndMovDificultaMarcha;
            hca.HistEnf_Act_Texto = entity.HistEnf_Act_Texto;
            hca.FechaCreacion = DateTime.Now; ;
            await _hcaRepository.InsertOrUpdateAsync(entity);
            hca = _hcaRepository.GetAll()
                                          .Where(x => x.IdPaciente == entity.IdPaciente)
                                          .AsNoTracking()
                                          .FirstOrDefault();



            return hca;
        }


        public Task<PagedResultDto<MotivoConsultaDto>> getHistoriaClinicaActual(PagedMCResultRequestDto input)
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
                var query = _hcaRepository.GetAll()
                                           .Where(x => x.IdPaciente == idPaciente)
                                           .AsNoTracking()
                                           .OrderByDescending(x => x.Id)
                                           .AsQueryable();

                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<MotivoConsulta> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<MotivoConsultaDto>(query.Count(), ObjectMapper.Map<List<MotivoConsultaDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<MotivoConsultaDto>(0, new List<MotivoConsultaDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<MotivoConsultaDto>> getMaxHistoriaClinicaActual(PagedMCResultRequestDto input)
        {
            //que error retorna si no es numerica
            var isNumeric = int.TryParse(input.Keyword, out int n);
            int idPaciente = -1;
            int idMaxHitoriaActual = 0;
            if (isNumeric == true)
            {
                idPaciente = Convert.ToInt32(input.Keyword);
                idMaxHitoriaActual = _hcaRepository.GetAll()
                                        .Where(x => x.IdPaciente == idPaciente)
                                        .Select(x => x.Id)
                                        .DefaultIfEmpty()
                                        .Max();

            }
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                var query = _hcaRepository.GetAll()
                                           .Where(x => x.IdPaciente == idPaciente)
                                           .WhereIf(idMaxHitoriaActual > 0, x => x.Id == idMaxHitoriaActual)
                                           .OrderByDescending(x => x.Id)
                                           .AsQueryable();

                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<MotivoConsulta> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<MotivoConsultaDto>(query.Count(), ObjectMapper.Map<List<MotivoConsultaDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<MotivoConsultaDto>(0, new List<MotivoConsultaDto>());
                return Task.FromResult(result);
            }

        }


        public Task<MotivoConsulta> ObtenerHCAId(int id)
        {
            var result = new MotivoConsulta();
            if (id > 0)
            {
                result = _hcaRepository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public override async Task<MotivoConsultaDto> CreateAsync(MotivoConsultaDto input)
        {
            CheckCreatePermission();
            var hca = ObjectMapper.Map<MotivoConsulta>(input);
            hca.IdPaciente = input.IdPaciente;

            hca.IndMovDolor = input.IndMovDolor;
            hca.IndMovEdema = input.IndMovEdema;
            hca.IndMovTrastornoDesarrollo = input.IndMovTrastornoDesarrollo;
            hca.IndMovFaltaMovilidad = input.IndMovFaltaMovilidad;
            hca.IndMovDificultaMarcha = input.IndMovDificultaMarcha;
            hca.HistEnf_Act_Texto = input.HistEnf_Act_Texto;
            hca.FechaCreacion = DateTime.Now;
            var result = await _hcaRepository.InsertAsync(hca);
            var lista = new List<HistorialClinicoActual>();

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }


        public override async Task<MotivoConsultaDto> UpdateAsync(MotivoConsultaDto input)
        {
            CheckUpdatePermission();
            var hca = await _hcaRepository.GetAsync(input.Id);
            MapToEntity(input, hca);

            var result = await _hcaRepository.UpdateAsync(hca);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(hca);
        }
        public override Task<PagedResultDto<MotivoConsultaDto>> GetAllAsync(PagedMCResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _hcaRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.HistEnf_Act_Texto.Contains(input.Keyword)).ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<MotivoConsulta> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<MotivoConsultaDto>(query.Count(), ObjectMapper.Map<List<MotivoConsultaDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<MotivoConsultaDto>(0, new List<MotivoConsultaDto>());
                return Task.FromResult(result);
            }
        }



        protected override void MapToEntity(MotivoConsultaDto input, MotivoConsulta entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.

            entity.IndMovDolor = input.IndMovDolor;
            entity.IndMovEdema = input.IndMovEdema;
            entity.IndMovTrastornoDesarrollo = input.IndMovTrastornoDesarrollo;
            entity.IndMovFaltaMovilidad = input.IndMovFaltaMovilidad;
            entity.IndMovDificultaMarcha = input.IndMovDificultaMarcha;
            entity.HistEnf_Act_Texto = input.HistEnf_Act_Texto;
            entity.IsActive = input.IsActive;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var hist = await _hcaRepository.GetAsync(input.Id);
            await _historialRepository.DeleteAsync(hist);
            var hca = await _hcaRepository.GetAsync(input.Id);
            await _hcaRepository.DeleteAsync(hca);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }


    }
}
