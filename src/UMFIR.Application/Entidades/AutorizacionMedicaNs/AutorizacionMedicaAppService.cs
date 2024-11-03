using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Abp.Domain.Services;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.MultiTenancy;
using Abp.Runtime.Security;
using Abp.Runtime.Session;
using Abp.UI;
using Castle.Core.Internal;
using Castle.DynamicProxy.Generators;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore; 
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Authorization.Roles;
using UMFIR.Authorization.Users;
using UMFIR.Editions;
using UMFIR.Entidades.AutorizacionMedicaNs;
using UMFIR.Entidades.AutorizacionMedicaNs.Dto;
using UMFIR.Entidades.HistorialClinicoActualNs;
using UMFIR.Entidades.HistorialClinicoActualNs.Dto;
using UMFIR.Entidades.MotivoConsultaNs;
using UMFIR.Entidades.MotivoConsultaNs.Dto;
using UMFIR.Entidades.PacienteNs;
using UMFIR.Entidades.PacienteNs.Dto;
using UMFIR.MultiTenancy;
using UMFIR.MultiTenancy.Dto;
using UMFIR.Shared;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static UMFIR.Authorization.Roles.StaticRoleNames;

namespace UMFIR.Entidades.AutorizacionMedicaNs 
{
    [AbpAuthorize(PermissionNames.Pages_Pacientes)]
    public class AutorizacionMedicaAppService : AsyncCrudAppService<AutorizacionMedica, AutorizacionMedicaDto, int, PagedAMResultRequestDto, AutorizacionMedicaDto, AutorizacionMedicaDto>, IAutorizacionMedicaAppService

    {

        private readonly IRepository<AutorizacionMedica> _hcaRepository;
        private readonly IRepository<AutorizacionMedica> _historialRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public AutorizacionMedicaAppService(  
            IRepository<AutorizacionMedica, int> hca1Repository ,
            IRepository<AutorizacionMedica> hcaRepository,
            IAbpSession abpSession,
           LogInManager logInManager) : base(hcaRepository)
        {
            _hcaRepository = hcaRepository;
            _abpSession = abpSession; 
            _logInManager = logInManager;
        }

        public async Task<AutorizacionMedica> Registrar(AutorizacionMedica entity)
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

            hca.NoAutorizacion = entity.NoAutorizacion;
            hca.Tipomotivo = entity.Tipomotivo;
            hca.Descripcion = entity.Descripcion;
            hca.FechaTerapia = entity.FechaTerapia; 
            hca.cantidadTerapia = entity.cantidadTerapia;
            hca.IdDiagnostico = entity.IdDiagnostico; 
            hca.Monto = entity.Monto;
            hca.FechaCreacion = DateTime.Now; 
            hca.IdDiagnostico = entity.IdDiagnostico;
            entity.IdAutorizacion = entity.IdAutorizacion;
            entity.HoraTerapia = entity.HoraTerapia;
            entity.MinutoTerapia = entity.MinutoTerapia;
            hca.cantidadTerapia = entity.cantidadTerapia;
            hca.FechaTerapia =   entity.FechaTerapia;
            
            await _hcaRepository.InsertOrUpdateAsync(hca);
            hca = _hcaRepository.GetAll()
                                          .Where(x => x.IdPaciente == entity.IdPaciente)
                                          .AsNoTracking()
                                          .FirstOrDefault();

            
             
            return hca;
        }

        
        public   Task<PagedResultDto<AutorizacionMedicaDto>> getAutorizacionMedica (PagedAMResultRequestDto input)
        {
        //que error retorna si no es numerica
             var isNumeric = int.TryParse(input.Keyword, out int n);
             int idPaciente = -1;
            if (isNumeric == true) {
                idPaciente= Convert.ToInt32(input.Keyword);
            }
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                var query = _hcaRepository.GetAll()
                                           .Where(x => x.IdPaciente == idPaciente )
                                           .AsNoTracking()
                                           .OrderByDescending(x => x.Id)
                                           .AsQueryable();

                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<AutorizacionMedica> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                 var result = new PagedResultDto<AutorizacionMedicaDto>(query.Count(), ObjectMapper.Map<List<AutorizacionMedicaDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<AutorizacionMedicaDto>(0, new List<AutorizacionMedicaDto>());
                return Task.FromResult(result);
            }
        }


        public Task<AutorizacionMedica> ObtenerId(int id)
        {
            var result = new AutorizacionMedica();
            if (id>0)
            {
                result = _hcaRepository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public Task<PagedResultDto<AutorizacionMedicaDto>> ObtenerDiagnosticoPaciente(int nIdPaciente,int nDiagnostico, int SkipCount, int MaxResultCount)
        {
            //que error retorna si no es numerica
             
            try
            {
                var result = new PagedResultDto<AutorizacionMedicaDto>(0, new List<AutorizacionMedicaDto>());
                if ( nDiagnostico > 0 ) { 
                var query = _hcaRepository.GetAll()
                                           .Where(x => x.IdDiagnostico== nDiagnostico &&  x.IdPaciente == nIdPaciente)
                                           .AsNoTracking()
                                           .OrderByDescending(x => x.Id)
                                           .AsQueryable();

                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<AutorizacionMedica> lista = query
                   .Skip(SkipCount)
                   .Take( MaxResultCount)
                   .ToList();
                    result = new PagedResultDto<AutorizacionMedicaDto>(query.Count(), ObjectMapper.Map<List<AutorizacionMedicaDto>>(lista));
                  
                }else if ( nIdPaciente > 0)
                {
                    var query = _hcaRepository.GetAll()
                                               .Where(x =>  x.IdPaciente == nIdPaciente)
                                               .AsNoTracking()
                                               .OrderByDescending(x => x.Id)
                                               .AsQueryable();

                    // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                    List<AutorizacionMedica> lista = query
                       .Skip(SkipCount)
                       .Take(MaxResultCount)
                       .ToList();
                    result = new PagedResultDto<AutorizacionMedicaDto>(query.Count(), ObjectMapper.Map<List<AutorizacionMedicaDto>>(lista));
               
                }
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<AutorizacionMedicaDto>(0, new List<AutorizacionMedicaDto>());
                return Task.FromResult(result);
            }
            
        }

       
        public override async Task<AutorizacionMedicaDto> CreateAsync(AutorizacionMedicaDto input)
        {
            CheckCreatePermission();
            var entity = ObjectMapper.Map<AutorizacionMedica>(input);
            entity.IdPaciente = input.IdPaciente;
             
            entity.NoAutorizacion = input.NoAutorizacion;
            entity.Tipomotivo = input.Tipomotivo;
            entity.Descripcion = input.Descripcion;
            entity.Monto = input.Monto;
            entity.FechaCreacion = DateTime.Now;
            entity.IdDiagnostico = input.IdDiagnostico;
            entity.IdAutorizacion = input.IdAutorizacion;
            entity.HoraTerapia = input.HoraTerapia;
            entity.MinutoTerapia = input.MinutoTerapia;
            entity.cantidadTerapia = input.cantidadTerapia;
            entity.FechaTerapia = input.FechaTerapia;
            var result = await _hcaRepository.InsertAsync(entity);
            var lista = new List<AutorizacionMedica>();
             
            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }
                 
        public override async Task<AutorizacionMedicaDto> UpdateAsync(AutorizacionMedicaDto input)
        {
            CheckUpdatePermission();
            var hca = await _hcaRepository.GetAsync(input.Id);
            MapToEntity(input, hca);

          var result = await _hcaRepository.UpdateAsync(hca);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(hca);
        }
        public override Task<PagedResultDto<AutorizacionMedicaDto>> GetAllAsync(PagedAMResultRequestDto input)
        {
              
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {

            
            var query= _hcaRepository.GetAll()
                                .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NoAutorizacion.Contains(input.Keyword) 
                                                                                      || x.Tipomotivo.Contains(input.Keyword)
                                                                                      ||   x.Descripcion.Contains(input.Keyword)).ToList();




               // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
             List<AutorizacionMedica> lista = query
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToList();
           
            
            var  result = new PagedResultDto<AutorizacionMedicaDto>(query.Count(), ObjectMapper.Map<List<AutorizacionMedicaDto>>(lista));
            return Task.FromResult(result);
        }
            catch (Exception e)
            {
                var result = new PagedResultDto<AutorizacionMedicaDto>(0, new List<AutorizacionMedicaDto>());
                return Task.FromResult(result);
            }
        }

        

        protected override void MapToEntity(AutorizacionMedicaDto input, AutorizacionMedica entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.IdPaciente = input.IdPaciente;
            entity.NoAutorizacion = input.NoAutorizacion;
            entity.Tipomotivo = input.Tipomotivo;
            entity.Descripcion = input.Descripcion; 
            entity.Monto = input.Monto; 
            entity.IsActive= input.IsActive;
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
        public  DateTime MoverAlProximoDiaHabil(DateTime fecha)
        {
            // Verifica si la fecha es sábado o domingo
            if (fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday)
            {
                // Mueve la fecha al próximo día hábil (lunes)
                fecha = fecha.AddDays(1);

                // También puedes manejar casos específicos, como mover al martes si es domingo
                // if (fecha.DayOfWeek == DayOfWeek.Sunday)
                // {
                //     fecha = fecha.AddDays(1);
                // }
            }

            return fecha;
        }

    }
}
