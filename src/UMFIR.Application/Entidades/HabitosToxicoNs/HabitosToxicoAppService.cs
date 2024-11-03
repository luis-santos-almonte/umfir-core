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
using UMFIR.Entidades.HabitosToxicoNs.Dto;

namespace UMFIR.Entidades.HabitosToxicoNs
{
    [AbpAuthorize(PermissionNames.Pages_HabitosToxico)]
    public class HabitosToxicoAppService : AsyncCrudAppService<HabitosToxico, HabitosToxicoDto, int, PagedHTResultRequestDto, HabitosToxicoDto, HabitosToxicoDto>, IHabitosToxicoAppService

    {

        private readonly IRepository<HabitosToxico> _appRepository;
        private readonly IRepository<HabitosToxico> appRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public HabitosToxicoAppService(
            IRepository<HabitosToxico, int> appRepository,
            IRepository<HabitosToxico> appRepositorys,
            IAbpSession abpSession,
           LogInManager logInManager) : base(appRepository)
        {
            _appRepository = appRepositorys;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public async Task<HabitosToxico> Registrar(HabitosToxico entity)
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
            ent.TipoHabitoTexico = entity.TipoHabitoTexico;
            ent.HabitoToxico = entity.HabitoToxico;
            ent.Cantidad = entity.Cantidad;
            ent.TenantId = 0;
            ent.UserName = _abpSession.GetUserId().ToString();
            ent.IsActive = true;
            ent.FechaCreacion = DateTime.Now;

            await _appRepository.InsertOrUpdateAsync(ent);
            ent = _appRepository.GetAll()
                                          .Where(x => x.IdPaciente == entity.IdPaciente)
                                          .AsNoTracking()
                                          .FirstOrDefault();



            return ent;
        }


        public Task<PagedResultDto<HabitosToxicoDto>> getHabitoToxico(PagedHTResultRequestDto input)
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
                List<HabitosToxico> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<HabitosToxicoDto>(query.Count(), ObjectMapper.Map<List<HabitosToxicoDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<HabitosToxicoDto>(0, new List<HabitosToxicoDto>());
                return Task.FromResult(result);
            }
        }


        public Task<HabitosToxico> ObtenerAPPId(int id)
        {
            var result = new HabitosToxico();
            if (id > 0)
            {
                result = _appRepository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public override async Task<HabitosToxicoDto> CreateAsync(HabitosToxicoDto input)
        {
            CheckCreatePermission();
            var ent = ObjectMapper.Map<HabitosToxico>(input);
            ent.IdPaciente = input.IdPaciente;
            ent.TipoHabitoTexico = input.TipoHabitoTexico;
            ent.HabitoToxico = input.HabitoToxico;
            ent.Cantidad = input.Cantidad;

            ent.TenantId = 0;
            ent.UserName = _abpSession.GetUserId().ToString();
            ent.IsActive = true;
            ent.FechaCreacion = DateTime.Now;
            var result = await _appRepository.InsertAsync(ent);
            var lista = new List<HabitosToxico>();

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }


        public override async Task<HabitosToxicoDto> UpdateAsync(HabitosToxicoDto input)
        {
            CheckUpdatePermission();
            var ent = await _appRepository.GetAsync(input.Id);
            MapToEntity(input, ent);

            var result = await _appRepository.UpdateAsync(ent);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ent);
        }
        public override Task<PagedResultDto<HabitosToxicoDto>> GetAllAsync(PagedHTResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _appRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.TipoHabitoTexico.Contains(input.Keyword)
                                                                                     || x.HabitoToxico.Contains(input.Keyword)).ToList();





                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<HabitosToxico> lista = query
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToList();


                var result = new PagedResultDto<HabitosToxicoDto>(query.Count(), ObjectMapper.Map<List<HabitosToxicoDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<HabitosToxicoDto>(0, new List<HabitosToxicoDto>());
                return Task.FromResult(result);
            }
        }



        protected override void MapToEntity(HabitosToxicoDto updateInput, HabitosToxico ent)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            ent.IdPaciente = updateInput.IdPaciente;
            ent.TipoHabitoTexico = updateInput.TipoHabitoTexico;
            ent.HabitoToxico = updateInput.HabitoToxico;
            ent.Cantidad = updateInput.Cantidad;
            ent.TenantId = 0;
            ent.UserName = _abpSession.GetUserId().ToString();
            ent.IsActive = true;
            ent.FechaCreacion = DateTime.Now;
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
