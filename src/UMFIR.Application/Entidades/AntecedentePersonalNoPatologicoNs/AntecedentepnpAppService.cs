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
using UMFIR.Entidades.AntecedentePersonalNoPatologicoNs;
using UMFIR.Entidades.AntecedentePersonalNoPatologicoNs.Dto;

namespace UMFIR.Entidades.AntecendentePersonalNoPatologicoNs
{
    [AbpAuthorize(PermissionNames.Pages_AntecedentePersonalNoPatologico)]
    public class AntecedentepnpAppService : AsyncCrudAppService<AntecendetePersonalNoPatologico, AntecendetePersonalNoPatologicoDto, int, PagedAPNPResultRequestDto, AntecendetePersonalNoPatologicoDto, AntecendetePersonalNoPatologicoDto>, IAntecedentepnpAppService

    {

        private readonly IRepository<AntecendetePersonalNoPatologico> _appRepository;
        private readonly IRepository<AntecendetePersonalNoPatologico> appRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public AntecedentepnpAppService(
            IRepository<AntecendetePersonalNoPatologico, int> appRepository,
            IRepository<AntecendetePersonalNoPatologico> appRepositorys,
            IAbpSession abpSession,
           LogInManager logInManager) : base(appRepository)
        {
            _appRepository = appRepositorys;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public async Task<AntecendetePersonalNoPatologico> Registrar(AntecendetePersonalNoPatologico entity)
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
            ent.Trauma = entity.Trauma;
            ent.Cirugia = entity.Cirugia;
            ent.Alergias = entity.Alergias;
            ent.Transfuciones = entity.Transfuciones;
            ent.FechaCreacion = DateTime.Now;
            await _appRepository.InsertOrUpdateAsync(ent);
            ent = _appRepository.GetAll()
                                          .Where(x => x.IdPaciente == entity.IdPaciente)
                                          .AsNoTracking()
                                          .FirstOrDefault();



            return ent;
        }


        public Task<PagedResultDto<AntecendetePersonalNoPatologicoDto>> getAntecedentePersonalPatologico(PagedAPNPResultRequestDto input)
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
                List<AntecendetePersonalNoPatologico> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<AntecendetePersonalNoPatologicoDto>(query.Count(), ObjectMapper.Map<List<AntecendetePersonalNoPatologicoDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<AntecendetePersonalNoPatologicoDto>(0, new List<AntecendetePersonalNoPatologicoDto>());
                return Task.FromResult(result);
            }
        }


        public Task<AntecendetePersonalNoPatologico> ObtenerAPPId(int id)
        {
            var result = new AntecendetePersonalNoPatologico();
            if (id > 0)
            {
                result = _appRepository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public override async Task<AntecendetePersonalNoPatologicoDto> CreateAsync(AntecendetePersonalNoPatologicoDto input)
        {
            CheckCreatePermission();
            var ent = ObjectMapper.Map<AntecendetePersonalNoPatologico>(input);
            ent.Trauma = input.Trauma;
            ent.Cirugia = input.Cirugia;
            ent.Alergias = input.Alergias;
            ent.Transfuciones = input.Transfuciones;
            ent.IdPaciente = input.IdPaciente;
            ent.FechaCreacion = DateTime.Now;
            var result = await _appRepository.InsertAsync(ent);
            var lista = new List<AntecendetePersonalNoPatologico>();

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }


        public override async Task<AntecendetePersonalNoPatologicoDto> UpdateAsync(AntecendetePersonalNoPatologicoDto input)
        {
            CheckUpdatePermission();
            var ent = await _appRepository.GetAsync(input.Id);
            MapToEntity(input, ent);

            var result = await _appRepository.UpdateAsync(ent);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ent);
        }
        public override Task<PagedResultDto<AntecendetePersonalNoPatologicoDto>> GetAllAsync(PagedAPNPResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _appRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.Trauma.Contains(input.Keyword)
                                                                                     || x.Cirugia.Contains(input.Keyword)
                                                                                     || x.Alergias.Contains(input.Keyword)
                                                                                     || x.Transfuciones.Contains(input.Keyword)).ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<AntecendetePersonalNoPatologico> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<AntecendetePersonalNoPatologicoDto>(query.Count(), ObjectMapper.Map<List<AntecendetePersonalNoPatologicoDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<AntecendetePersonalNoPatologicoDto>(0, new List<AntecendetePersonalNoPatologicoDto>());
                return Task.FromResult(result);
            }
        }



        protected override void MapToEntity(AntecendetePersonalNoPatologicoDto updateInput, AntecendetePersonalNoPatologico entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.Trauma = updateInput.Trauma;
            entity.Cirugia = updateInput.Cirugia;
            entity.Alergias = updateInput.Alergias;
            entity.Transfuciones = updateInput.Transfuciones;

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
