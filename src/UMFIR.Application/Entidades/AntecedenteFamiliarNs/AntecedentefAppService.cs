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
using UMFIR.Entidades.AntecedentHeredoFamiliarNs;

namespace UMFIR.Entidades.AntecedenteFamiliarNs
{
    [AbpAuthorize(PermissionNames.Pages_AntecedenteFamiliar)]
    public class AntecedentefAppService : AsyncCrudAppService<AntecedenteFamiliar, AntecedenteFamiliarDto, int, PagedAFResultRequestDto, AntecedenteFamiliarDto, AntecedenteFamiliarDto>, IAntecedentefAppService

    {

        private readonly IRepository<AntecedenteFamiliar> _appRepository;
        private readonly IRepository<AntecedenteFamiliar> appRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public AntecedentefAppService(
            IRepository<AntecedenteFamiliar, int> appRepository,
            IRepository<AntecedenteFamiliar> appRepositorys,
            IAbpSession abpSession,
           LogInManager logInManager) : base(appRepository)
        {
            _appRepository = appRepositorys;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public async Task<AntecedenteFamiliar> Registrar(AntecedenteFamiliar entity)
        {


            var ent = _appRepository.GetAll()
                                            .Where(x => x.IdPaciente == entity.IdPaciente)
                                            .AsNoTracking()
                                            .FirstOrDefault();

            if (ent.Id != entity.Id && (ent != null && ent.Id > 0))
            {
                throw new UserFriendlyException("Historial Médico existe", "Este código del historial médico  ya esta en uso");
            }

            ent.IdPaciente = entity.IdPaciente;
            ent.Madre = entity.Madre;
            ent.Padre = entity.Padre;
            ent.Hermanos = entity.Hermanos;
            ent.Hijos = entity.Hijos;
            ent.FechaCreacion = DateTime.Now;
            await _appRepository.InsertOrUpdateAsync(ent);
            ent = _appRepository.GetAll()
                                          .Where(x => x.IdPaciente == entity.IdPaciente)
                                          .AsNoTracking()
                                          .FirstOrDefault();



            return ent;
        }


        public Task<PagedResultDto<AntecedenteFamiliarDto>> getAntecedenteFamiliar(PagedAFResultRequestDto input)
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
                List<AntecedenteFamiliar> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<AntecedenteFamiliarDto>(query.Count(), ObjectMapper.Map<List<AntecedenteFamiliarDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<AntecedenteFamiliarDto>(0, new List<AntecedenteFamiliarDto>());
                return Task.FromResult(result);
            }
        }


        public Task<AntecedenteFamiliar> ObtenerAFId(int id)
        {
            var result = new AntecedenteFamiliar();
            if (id > 0)
            {
                result = _appRepository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public override async Task<AntecedenteFamiliarDto> CreateAsync(AntecedenteFamiliarDto input)
        {
            CheckCreatePermission();
            var ent = ObjectMapper.Map<AntecedenteFamiliar>(input);
            ent.Madre = input.Madre;
            ent.Padre = input.Padre;
            ent.Hermanos = input.Hermanos;
            ent.Hijos = input.Hijos;
            ent.IdPaciente = input.IdPaciente;
            ent.FechaCreacion = DateTime.Now;
            var result = await _appRepository.InsertAsync(ent);
            var lista = new List<AntecedenteFamiliar>();

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }


        public override async Task<AntecedenteFamiliarDto> UpdateAsync(AntecedenteFamiliarDto input)
        {
            CheckUpdatePermission();
            var ent = await _appRepository.GetAsync(input.Id);
            MapToEntity(input, ent);

            var result = await _appRepository.UpdateAsync(ent);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ent);
        }
        public override Task<PagedResultDto<AntecedenteFamiliarDto>> GetAllAsync(PagedAFResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _appRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.Madre.Contains(input.Keyword)
                                                                                     || x.Padre.Contains(input.Keyword)
                                                                                     || x.Hermanos.Contains(input.Keyword)
                                                                                     || x.Hijos.Contains(input.Keyword)).ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<AntecedenteFamiliar> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<AntecedenteFamiliarDto>(query.Count(), ObjectMapper.Map<List<AntecedenteFamiliarDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<AntecedenteFamiliarDto>(0, new List<AntecedenteFamiliarDto>());
                return Task.FromResult(result);
            }
        }



        protected override void MapToEntity(AntecedenteFamiliarDto updateInput, AntecedenteFamiliar entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.Madre = updateInput.Madre;
            entity.Padre = updateInput.Padre;
            entity.Hermanos = updateInput.Hermanos;
            entity.Hijos = updateInput.Hijos;
            entity.IsActive = updateInput.IsActive;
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
