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
using UMFIR.Entidades.HistorialClinicoActualNs.Dto;

namespace UMFIR.Entidades.HistorialClinicoActualNs
{ 
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_GrupoPacientes, PermissionNames.Pages_Diagnostico)]

    public class HistorialClinicoActualAppService : AsyncCrudAppService<HistorialClinicoActual, HistorialClinicoActualDto, int, PagedHistorialClinicoActualResultRequestDto, HistorialClinicoActualDto, HistorialClinicoActualDto>, IHistorialClinicoActualAppService

    {

        private readonly IRepository<HistorialClinicoActual> _hcaRepository;
        private readonly IRepository<HistorialClinicoActual> _historialRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public HistorialClinicoActualAppService(
            IRepository<HistorialClinicoActual, int> hca1Repository,
            IRepository<HistorialClinicoActual> hcaRepository,
            IAbpSession abpSession,
           LogInManager logInManager) : base(hcaRepository)
        {
            _hcaRepository = hcaRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public async Task<HistorialClinicoActual> Registrar(HistorialClinicoActual entity)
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
            hca.EnfermedadActual = entity.EnfermedadActual;
            hca.MotivoConsulta = entity.MotivoConsulta;
            hca.FechaCreacion = DateTime.Now; ;
            await _hcaRepository.InsertOrUpdateAsync(entity);
            hca = _hcaRepository.GetAll()
                                          .Where(x => x.IdPaciente == entity.IdPaciente)
                                          .AsNoTracking()
                                          .FirstOrDefault();



            return hca;
        }

        public Task<PagedResultDto<HistorialClinicoActualDto>> getMaxHistoriaClinicaActual(PagedHistorialClinicoActualResultRequestDto input)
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
                List<HistorialClinicoActual> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<HistorialClinicoActualDto>(query.Count(), ObjectMapper.Map<List<HistorialClinicoActualDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<HistorialClinicoActualDto>(0, new List<HistorialClinicoActualDto>());
                return Task.FromResult(result);
            }
        }


        public Task<PagedResultDto<HistorialClinicoActualDto>> getHistoriaClinicaActual(PagedHistorialClinicoActualResultRequestDto input)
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
                List<HistorialClinicoActual> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<HistorialClinicoActualDto>(query.Count(), ObjectMapper.Map<List<HistorialClinicoActualDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<HistorialClinicoActualDto>(0, new List<HistorialClinicoActualDto>());
                return Task.FromResult(result);
            }
        }


        public Task<HistorialClinicoActual> ObtenerHCAId(int id)
        {
            var result = new HistorialClinicoActual();
            if (id > 0)
            {
                result = _hcaRepository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public override async Task<HistorialClinicoActualDto> CreateAsync(HistorialClinicoActualDto input)
        {
            CheckCreatePermission();
            var hca = ObjectMapper.Map<HistorialClinicoActual>(input);
            hca.IdPaciente = input.IdPaciente;
            hca.EnfermedadActual = input.EnfermedadActual;
            hca.MotivoConsulta = input.MotivoConsulta;
            hca.FechaCreacion = DateTime.Now;
            var result = await _hcaRepository.InsertAsync(hca);
            var lista = new List<HistorialClinicoActual>();

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }


        public override async Task<HistorialClinicoActualDto> UpdateAsync(HistorialClinicoActualDto input)
        {
            CheckUpdatePermission();
            var hca = await _hcaRepository.GetAsync(input.Id);
            MapToEntity(input, hca);

            var result = await _hcaRepository.UpdateAsync(hca);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(hca);
        }
        public override Task<PagedResultDto<HistorialClinicoActualDto>> GetAllAsync(PagedHistorialClinicoActualResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _hcaRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.MotivoConsulta.Contains(input.Keyword)
                                                                                     || x.EnfermedadActual.Contains(input.Keyword)).ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<HistorialClinicoActual> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<HistorialClinicoActualDto>(query.Count(), ObjectMapper.Map<List<HistorialClinicoActualDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<HistorialClinicoActualDto>(0, new List<HistorialClinicoActualDto>());
                return Task.FromResult(result);
            }
        }



        protected override void MapToEntity(HistorialClinicoActualDto updateInput, HistorialClinicoActual entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.MotivoConsulta = updateInput.MotivoConsulta;
            entity.EnfermedadActual = updateInput.EnfermedadActual;
            entity.IsActive = updateInput.IsActive;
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
