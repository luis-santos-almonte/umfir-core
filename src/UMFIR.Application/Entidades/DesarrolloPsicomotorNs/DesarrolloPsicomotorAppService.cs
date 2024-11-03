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

namespace UMFIR.Entidades.DesarrolloPsicomotorNs
{
    [AbpAuthorize(PermissionNames.Pages_DesarrolloPsicomotor)]
    public class DesarrolloPsicomotorAppService : AsyncCrudAppService<DesarrolloPsicomotor, DesarrolloPsicomotorDto, int, PagedDPResultRequestDto, DesarrolloPsicomotorDto, DesarrolloPsicomotorDto>, IDesarrolloPsicomotorAppService

    {

        private readonly IRepository<DesarrolloPsicomotor> _appRepository;
        private readonly IRepository<DesarrolloPsicomotor> appRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public DesarrolloPsicomotorAppService(
            IRepository<DesarrolloPsicomotor, int> appRepository,
            IRepository<DesarrolloPsicomotor> appRepositorys,
            IAbpSession abpSession,
           LogInManager logInManager) : base(appRepository)
        {
            _appRepository = appRepositorys;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public async Task<DesarrolloPsicomotor> Registrar(DesarrolloPsicomotor entity)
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
            ent.DesarrControlCefalico = entity.DesarrControlCefalico;
            ent.DesarrSonrisaSocial = entity.DesarrSonrisaSocial;
            ent.DesarrRolos = entity.DesarrRolos;
            ent.DesarrControlTronco = entity.DesarrControlTronco;

            ent.DesarrSedestacion = entity.DesarrSedestacion;

            ent.DesarrCuatroPuntos = entity.DesarrCuatroPuntos;

            ent.DesarrGateo = entity.DesarrGateo;

            ent.DesarrBipedestacion = entity.DesarrBipedestacion;

            ent.DesarrDeambulacionasistida = entity.DesarrDeambulacionasistida;

            ent.DesarrDeambulacionIndependiente = entity.DesarrDeambulacionIndependiente;

            ent.DesarrBisilabo = entity.DesarrBisilabo;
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


        public Task<PagedResultDto<DesarrolloPsicomotorDto>> getDesarrolloPsicomotor(PagedDPResultRequestDto input)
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
                List<DesarrolloPsicomotor> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<DesarrolloPsicomotorDto>(query.Count(), ObjectMapper.Map<List<DesarrolloPsicomotorDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<DesarrolloPsicomotorDto>(0, new List<DesarrolloPsicomotorDto>());
                return Task.FromResult(result);
            }
        }


        public Task<DesarrolloPsicomotor> ObtenerDPId(int id)
        {
            var result = new DesarrolloPsicomotor();
            if (id > 0)
            {
                result = _appRepository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public override async Task<DesarrolloPsicomotorDto> CreateAsync(DesarrolloPsicomotorDto input)
        {
            CheckCreatePermission();
            var ent = ObjectMapper.Map<DesarrolloPsicomotor>(input);
            ent.IdPaciente = input.IdPaciente;
            ent.DesarrControlCefalico = input.DesarrControlCefalico;
            ent.DesarrSonrisaSocial = input.DesarrSonrisaSocial;
            ent.DesarrRolos = input.DesarrRolos;
            ent.DesarrControlTronco = input.DesarrControlTronco;

            ent.DesarrSedestacion = input.DesarrSedestacion;

            ent.DesarrCuatroPuntos = input.DesarrCuatroPuntos;

            ent.DesarrGateo = input.DesarrGateo;

            ent.DesarrBipedestacion = input.DesarrBipedestacion;

            ent.DesarrDeambulacionasistida = input.DesarrDeambulacionasistida;

            ent.DesarrDeambulacionIndependiente = input.DesarrDeambulacionIndependiente;

            ent.DesarrBisilabo = input.DesarrBisilabo;
            ent.TenantId = 0;
            ent.UserName = _abpSession.GetUserId().ToString();
            ent.IsActive = true;
            ent.FechaCreacion = DateTime.Now;
            var result = await _appRepository.InsertAsync(ent);
            var lista = new List<DesarrolloPsicomotor>();

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }


        public override async Task<DesarrolloPsicomotorDto> UpdateAsync(DesarrolloPsicomotorDto input)
        {
            CheckUpdatePermission();
            var ent = await _appRepository.GetAsync(input.Id);
            MapToEntity(input, ent);

            var result = await _appRepository.UpdateAsync(ent);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ent);
        }
        public override Task<PagedResultDto<DesarrolloPsicomotorDto>> GetAllAsync(PagedDPResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _appRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.DesarrControlCefalico.Contains(input.Keyword)
                                                                                     || x.DesarrSonrisaSocial.Contains(input.Keyword)
                                                                                     || x.DesarrRolos.Contains(input.Keyword)
                                                                                     || x.DesarrControlTronco.Contains(input.Keyword)
                                                                                     || x.DesarrSedestacion.Contains(input.Keyword)
                                                                                     || x.DesarrCuatroPuntos.Contains(input.Keyword)
                                                                                     || x.DesarrGateo.Contains(input.Keyword)
                                                                                     || x.DesarrBipedestacion.Contains(input.Keyword)
                                                                                     || x.DesarrDeambulacionasistida.Contains(input.Keyword)
                                                                                     || x.DesarrDeambulacionIndependiente.Contains(input.Keyword)
                                                                                    || x.DesarrBisilabo.Contains(input.Keyword)).ToList();





                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<DesarrolloPsicomotor> lista = query
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToList();


                var result = new PagedResultDto<DesarrolloPsicomotorDto>(query.Count(), ObjectMapper.Map<List<DesarrolloPsicomotorDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<DesarrolloPsicomotorDto>(0, new List<DesarrolloPsicomotorDto>());
                return Task.FromResult(result);
            }
        }



        protected override void MapToEntity(DesarrolloPsicomotorDto updateInput, DesarrolloPsicomotor ent)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            ent.IdPaciente = updateInput.IdPaciente;
            ent.DesarrControlCefalico = updateInput.DesarrControlCefalico;
            ent.DesarrSonrisaSocial = updateInput.DesarrSonrisaSocial;
            ent.DesarrRolos = updateInput.DesarrRolos;
            ent.DesarrControlTronco = updateInput.DesarrControlTronco;

            ent.DesarrSedestacion = updateInput.DesarrSedestacion;

            ent.DesarrCuatroPuntos = updateInput.DesarrCuatroPuntos;

            ent.DesarrGateo = updateInput.DesarrGateo;

            ent.DesarrBipedestacion = updateInput.DesarrBipedestacion;

            ent.DesarrDeambulacionasistida = updateInput.DesarrDeambulacionasistida;

            ent.DesarrDeambulacionIndependiente = updateInput.DesarrDeambulacionIndependiente;

            ent.DesarrBisilabo = updateInput.DesarrBisilabo;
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
