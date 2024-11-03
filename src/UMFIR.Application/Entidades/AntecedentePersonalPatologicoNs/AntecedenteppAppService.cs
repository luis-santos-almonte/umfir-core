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
using UMFIR.Entidades.AntecedentePersonalPatologicoNs;
using UMFIR.Entidades.AntecedentePersonalPatologicoNs.Dto;
using UMFIR.Entidades.AntecendentePersonalPatologicoNs;

namespace AntecendentePersonalPatologicoNs
{
    [AbpAuthorize(PermissionNames.Pages_AntecedentePersonalPatologico)]
    public class AntecedenteppAppService : AsyncCrudAppService<AntecendetePersonalPatologico, AntecendetePersonalPatologicoDto, int, PagedAPPResultRequestDto, AntecendetePersonalPatologicoDto, AntecendetePersonalPatologicoDto>, IAntecedenteppAppService

    {

        private readonly IRepository<AntecendetePersonalPatologico> _appRepository;
        private readonly IRepository<AntecendetePersonalPatologico> appRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public AntecedenteppAppService(
            IRepository<AntecendetePersonalPatologico, int> appRepository,
            IRepository<AntecendetePersonalPatologico> appRepositorys,
            IAbpSession abpSession,
           LogInManager logInManager) : base(appRepository)
        {
            _appRepository = appRepositorys;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public async Task<AntecendetePersonalPatologico> Registrar(AntecendetePersonalPatologico entity)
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
            ent.Adolecencia = entity.Adolecencia;
            ent.Ninez = entity.Ninez;
            ent.Adultez = entity.Adultez;
            ent.FechaCreacion = DateTime.Now; ;
            await _appRepository.InsertOrUpdateAsync(ent);
            ent = _appRepository.GetAll()
                                          .Where(x => x.IdPaciente == entity.IdPaciente)
                                          .AsNoTracking()
                                          .FirstOrDefault();



            return ent;
        }

        public Task<PagedResultDto<AntecendetePersonalPatologicoDto>> getMaxAntecedentePersonalPatologico(PagedAPPResultRequestDto input)
        {
            //que error retorna si no es numerica
            var isNumeric = int.TryParse(input.Keyword, out int n);
            int idPaciente = -1;
            int idNoPatologico = 0;
            if (isNumeric == true)
            {
                idPaciente = Convert.ToInt32(input.Keyword);
                idNoPatologico = _appRepository.GetAll()
                                           .Where(x => x.IdPaciente == idPaciente).Max(x => x.Id);
            }
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                var query = _appRepository.GetAll()
                                           .Where(x => x.IdPaciente == idPaciente)
                                           .WhereIf(idNoPatologico > 0, x => x.Id == idNoPatologico)
                                           .OrderByDescending(x => x.Id)
                                           .AsQueryable();

                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<AntecendetePersonalPatologico> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<AntecendetePersonalPatologicoDto>(query.Count(), ObjectMapper.Map<List<AntecendetePersonalPatologicoDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<AntecendetePersonalPatologicoDto>(0, new List<AntecendetePersonalPatologicoDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<AntecendetePersonalPatologicoDto>> getAntecedentePersonalPatologico(PagedAPPResultRequestDto input)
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
                List<AntecendetePersonalPatologico> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<AntecendetePersonalPatologicoDto>(query.Count(), ObjectMapper.Map<List<AntecendetePersonalPatologicoDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<AntecendetePersonalPatologicoDto>(0, new List<AntecendetePersonalPatologicoDto>());
                return Task.FromResult(result);
            }
        }


        public Task<AntecendetePersonalPatologico> ObtenerAPPId(int id)
        {
            var result = new AntecendetePersonalPatologico();
            if (id > 0)
            {
                result = _appRepository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public override async Task<AntecendetePersonalPatologicoDto> CreateAsync(AntecendetePersonalPatologicoDto input)
        {
            CheckCreatePermission();
            var ent = ObjectMapper.Map<AntecendetePersonalPatologico>(input);
            ent.IdPaciente = input.IdPaciente;
            ent.Adolecencia = input.Adolecencia;
            ent.Ninez = input.Ninez;
            ent.Adultez = input.Adultez;
            ent.FechaCreacion = DateTime.Now;
            var result = await _appRepository.InsertAsync(ent);
            var lista = new List<AntecendetePersonalPatologico>();

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }


        public override async Task<AntecendetePersonalPatologicoDto> UpdateAsync(AntecendetePersonalPatologicoDto input)
        {
            CheckUpdatePermission();
            var ent = await _appRepository.GetAsync(input.Id);
            MapToEntity(input, ent);

            var result = await _appRepository.UpdateAsync(ent);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ent);
        }
        public override Task<PagedResultDto<AntecendetePersonalPatologicoDto>> GetAllAsync(PagedAPPResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _appRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.Adultez.Contains(input.Keyword)
                                                                                     || x.Ninez.Contains(input.Keyword)
                                                                                     || x.Adolecencia.Contains(input.Keyword)).ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<AntecendetePersonalPatologico> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<AntecendetePersonalPatologicoDto>(query.Count(), ObjectMapper.Map<List<AntecendetePersonalPatologicoDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<AntecendetePersonalPatologicoDto>(0, new List<AntecendetePersonalPatologicoDto>());
                return Task.FromResult(result);
            }
        }



        protected override void MapToEntity(AntecendetePersonalPatologicoDto updateInput, AntecendetePersonalPatologico entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.Ninez = updateInput.Ninez;
            entity.Adultez = updateInput.Adultez;
            entity.Adolecencia = updateInput.Adolecencia;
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
