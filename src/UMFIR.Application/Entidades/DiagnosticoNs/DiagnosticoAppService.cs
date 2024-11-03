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
using Castle.Facilities.TypedFactory.Internal;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore; 
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Authorization.Roles;
using UMFIR.Authorization.Users;
using UMFIR.Editions;
using UMFIR.Entidades.AntecedentePersonalNoPatologicoNs;
using UMFIR.Entidades.AntecedentePersonalNoPatologicoNs.Dto;
using UMFIR.Entidades.AntecedentePersonalPatologicoNs;
using UMFIR.Entidades.AntecedentePersonalPatologicoNs.Dto;
using UMFIR.Entidades.AntecedentHeredoFamiliarNs;
using UMFIR.Entidades.AutorizacionMedicaNs;
using UMFIR.Entidades.DesarrolloPsicomotorNs;
using UMFIR.Entidades.DiagnosticoNs;
using UMFIR.Entidades.DiagnosticoNs.Dto;
using UMFIR.Entidades.HabitosToxicoNs.Dto;
using UMFIR.Entidades.HistorialClinicoActualNs;
using UMFIR.Entidades.HistorialClinicoActualNs.Dto;
using UMFIR.Entidades.ListaValoresNs;
using UMFIR.Entidades.PacienteNs;
using UMFIR.Entidades.PacienteNs.Dto;
using UMFIR.Entidades.SeguroNs.Dto;
using UMFIR.MultiTenancy;
using UMFIR.MultiTenancy.Dto;
using UMFIR.Shared;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static UMFIR.Authorization.Roles.StaticRoleNames;

namespace UMFIR.Entidades.HabitosToxicoNs
{
    [AbpAuthorize(PermissionNames.Pages_Pacientes)]
    public class DiagnosticoAppService : AsyncCrudAppService<Diagnostico, DiagnosticoDto, int, PagedDiagnosticoResultRequestDto, DiagnosticoDto, DiagnosticoDto>, IDiagnosticoAppService

    {

        private readonly IRepository<Diagnostico> _appRepository;
        private readonly ListaValoresAppService _listRepository;
        private readonly AutorizacionMedicaAppService _autRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public DiagnosticoAppService(  
            IRepository<Diagnostico> appRepositorys,
            AutorizacionMedicaAppService autRepository,
            ListaValoresAppService listRepository,
            IAbpSession abpSession,
           LogInManager logInManager
            ) : base(appRepositorys)
        {
            _appRepository = appRepositorys;
            _abpSession = abpSession; 
            _logInManager = logInManager;
            _autRepository = autRepository;
            _listRepository = listRepository;
        }

        public async Task<Diagnostico> Registrar(Diagnostico entity)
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
            ent.Diagnosticos = entity.Diagnosticos;
            ent.Procedimiento = entity.Procedimiento;
            ent.PlanAseguir = entity.PlanAseguir;
            ent.FechaInicioTerapia = entity.FechaInicioTerapia;
            ent.HoraTerapia = entity.HoraTerapia;
            ent.MinutoTerapia = entity.MinutoTerapia;
            ent.CantidadTerapia = entity.CantidadTerapia;
            ent.IntervaloTerapia = entity.IntervaloTerapia; 
            ent.TenantId = _abpSession.TenantId.Value;  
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

        
        public   Task<PagedResultDto<DiagnosticoDto>> getDiagnostico(PagedDiagnosticoResultRequestDto input)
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
                var query = _appRepository.GetAll()
                                           .Where(x => x.IdPaciente == idPaciente )
                                           .AsNoTracking()
                                           .OrderByDescending(x => x.Id)
                                           .AsQueryable();

                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<Diagnostico> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                 var result = new PagedResultDto<DiagnosticoDto>(query.Count(), ObjectMapper.Map<List<DiagnosticoDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<DiagnosticoDto>(0, new List<DiagnosticoDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<DiagnosticoDto>> GetConsulta(PagedDiagnosticoResultRequestDto input)
        {
            int nIdpaciente = 0;
            if (input.Keyword == null || input.Keyword == "null")
            {
                nIdpaciente = 0;
            }
            else {
                nIdpaciente = Convert.ToInt32(input.Keyword );
            }
            try
            {

                var query = _appRepository.GetAll()
                                                           .Where(x => x.IdPaciente == nIdpaciente).ToList(); 




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                /*ConsultaDiagnosticoDto cp = new();
                List<ConsultaDiagnosticoDto> listadoPaciente = new();*/
                List<Diagnostico> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();
              /*  foreach (var item in lista)
                {
                    cp = new();
                    cp.Id = item.Id;
                    cp.IdPaciente = item.IdPaciente;
                    cp.CantidadTerapia = item.CantidadTerapia;
                    cp.FechaCreacion =item.FechaCreacion;
                    cp.Diagnosticos = item.Diagnosticos;
                    cp.Procedimiento = item.Procedimiento;
                    cp.PlanAseguir = item.PlanAseguir; 
                    listadoPaciente.Add(cp);
                }
                 */


                var result = new PagedResultDto<DiagnosticoDto>(query.Count(), ObjectMapper.Map<List<DiagnosticoDto>>(lista));
                return Task.FromResult(result); 
            }
            catch (Exception e)
            {
                
                var result = new PagedResultDto<DiagnosticoDto>(0, new List<DiagnosticoDto>());
                return Task.FromResult(result);
            }
        }

        public Task<Diagnostico> ObtenerId(int id)
        {
            var result = new Diagnostico();
            if (id>0)
            {
                result = _appRepository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public Task<DiagnosticoDto> CopyId(int id)
        {
            var result = new DiagnosticoDto();
            if (id > 0)
            {
               var data= _appRepository.GetAll()
                                           .Where(x => x.Id == id).FirstOrDefault();
                DiagnosticoDto ent = new DiagnosticoDto();

                ent.IdPaciente = data.IdPaciente;
                ent.Diagnosticos = data.Diagnosticos;
                ent.Procedimiento = data.Procedimiento;
                ent.PlanAseguir = data.PlanAseguir;
                ent.FechaInicioTerapia = data.FechaInicioTerapia;
                ent.HoraTerapia = data.HoraTerapia;
                ent.MinutoTerapia = data.MinutoTerapia;
                ent.CantidadTerapia = data.CantidadTerapia;
                ent.IntervaloTerapia = data.IntervaloTerapia;
                ent.IsActive = true;
                ent.FechaCreacion = DateTime.Now;

                return CreateAsync(ent);
            }

            return Task.FromResult(result);
        }

        
        public override async Task<DiagnosticoDto> CreateAsync(DiagnosticoDto input)
        {
            CheckCreatePermission();
            var ent = ObjectMapper.Map<Diagnostico>(input);
            ent.IdPaciente = input.IdPaciente; 
            ent.Diagnosticos = input.Diagnosticos;
            ent.Procedimiento = input.Procedimiento;
            ent.PlanAseguir = input.PlanAseguir;
            ent.FechaInicioTerapia = input.FechaInicioTerapia;
            ent.HoraTerapia = input.HoraTerapia;
            ent.MinutoTerapia = input.MinutoTerapia;
            ent.CantidadTerapia = input.CantidadTerapia;
            ent.IntervaloTerapia = input.IntervaloTerapia;
            ent.TenantId = 0;
            ent.UserName = _abpSession.GetUserId().ToString();
            ent.IsActive = true;
            ent.FechaCreacion = DateTime.Now;
            var result = await _appRepository.InsertAsync(ent);
            var lista = new List<Diagnostico>();
             
            return MapToEntityDto(result);
        }

        public  async Task<DiagnosticoDto> CreateConAutorizacionAsync(DiagnosticoDto input)
        {
            CheckCreatePermission();
            var ent = ObjectMapper.Map<Diagnostico>(input);
            ent.IdPaciente = input.IdPaciente;
            ent.Diagnosticos = input.Diagnosticos;
            ent.Procedimiento = input.Procedimiento;
            ent.PlanAseguir = input.PlanAseguir;
            DateTime fechaActual = input.FechaInicioTerapia;
            fechaActual = _autRepository.MoverAlProximoDiaHabil(fechaActual);
            ent.FechaInicioTerapia = fechaActual;
            ent.HoraTerapia = input.HoraTerapia;
            ent.MinutoTerapia = input.MinutoTerapia;
            ent.CantidadTerapia = input.CantidadTerapia;
            ent.IntervaloTerapia = input.IntervaloTerapia;
            ent.TenantId = 1;  
            ent.UserName = _abpSession.GetUserId().ToString();
            ent.IsActive = true;
            ent.FechaCreacion = DateTime.Now;
            var result = await _appRepository.InsertAsync(ent);
            var lista = new List<Diagnostico>();

            await CurrentUnitOfWork.SaveChangesAsync();
            var maxId = _appRepository.GetAll()
                          .Where(x => x.IdPaciente == input.IdPaciente)
                          .Select(x => x.Id)  // Suponiendo que la propiedad para el ID sea "Id"
                          .DefaultIfEmpty()
                          .Max();
            AutorizacionMedicaDto aut = new AutorizacionMedicaDto();
            aut.IdPaciente = input.IdPaciente;
            aut.IdDiagnostico = maxId;
            aut.FechaCreacion = DateTime.Now;
            aut.TenantId = ent.TenantId;
            aut.UserName = _abpSession.GetUserId().ToString();
            aut.IsActive = true;
            aut.Descripcion = ent.PlanAseguir;
            aut.IdAutorizacion = 0;  
            aut.FechaTerapia= fechaActual;
            aut.cantidadTerapia = ent.CantidadTerapia;
            aut.HoraTerapia = input.HoraTerapia;
            aut.MinutoTerapia = input.MinutoTerapia;
            aut.Tipomotivo = "CONSULTA";
            aut.NoAutorizacion = "0";
            var valor = _listRepository.GetTipoMotoAsync("LPROCPACIENTE", aut.Tipomotivo);
            int nNumber = int.TryParse(valor.Result + "", out nNumber) ? nNumber : 0;
            aut.Monto = nNumber;
            await _autRepository.CreateAsync(aut);
          
            for (int i = 0; i <= input.CantidadTerapia; i++) {
                aut = new AutorizacionMedicaDto();
                aut.IdPaciente = input.IdPaciente;
                aut.IdDiagnostico = maxId;
                  aut.FechaCreacion = DateTime.Now;
                aut.TenantId = ent.TenantId;
                aut.UserName = _abpSession.GetUserId().ToString();
                aut.IsActive = true;
                aut.Descripcion = ent.PlanAseguir;
                aut.Tipomotivo = "TERAPIA";
                aut.IdAutorizacion = i + 1;
                aut.cantidadTerapia = ent.CantidadTerapia;
                aut.HoraTerapia= input.HoraTerapia;
                aut.MinutoTerapia = input.MinutoTerapia;
                DateTime nuevaFecha = SumarDiasAFecha(fechaActual, input.IntervaloTerapia);
                 aut.FechaTerapia = nuevaFecha;
                fechaActual = _autRepository.MoverAlProximoDiaHabil(fechaActual);
                fechaActual = nuevaFecha;

                valor = _listRepository.GetTipoMotoAsync("LPROCPACIENTE", aut.Tipomotivo);
                nNumber = int.TryParse(valor.Result + "", out nNumber) ? nNumber : 0;
                await _autRepository.CreateAsync(aut);
            }

            
            return MapToEntityDto(result);
        }
        public DateTime SumarDiasAFecha(DateTime fechaOriginal, int diasASumar)
        {
            // Utiliza el método AddDays de la clase DateTime para sumar días a la fecha original
            DateTime nuevaFecha = fechaOriginal.AddDays(diasASumar);
            return nuevaFecha;
        }
        public void ObtenerHoraYSegundo(DateTime fecha, out int hora, out int segundo)
        {
            // Utiliza las propiedades Hour y Second de la clase DateTime para obtener la hora y los segundos
            hora = fecha.Hour;
            segundo = fecha.Second;
        }
        public override async Task<DiagnosticoDto> UpdateAsync(DiagnosticoDto input)
        {
            CheckUpdatePermission();
            var ent = await _appRepository.GetAsync(input.Id);
            MapToEntity(input, ent);

          var result = await _appRepository.UpdateAsync(ent);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ent);
        }
        public override Task<PagedResultDto<DiagnosticoDto>> GetAllAsync(PagedDiagnosticoResultRequestDto input)
        {
              
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {

            
            var query= _appRepository.GetAll()
                                .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.Diagnosticos.Contains(input.Keyword)  
                                                                                 || x.Procedimiento.Contains(input.Keyword)
                                                                                 || x.PlanAseguir.Contains(input.Keyword)).ToList();

                 

              

                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<Diagnostico> lista = query
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToList();
           
            
            var  result = new PagedResultDto<DiagnosticoDto>(query.Count(), ObjectMapper.Map<List<DiagnosticoDto>>(lista));
            return Task.FromResult(result);
        }
            catch (Exception e)
            {
                var result = new PagedResultDto<DiagnosticoDto>(0, new List<DiagnosticoDto>());
                return Task.FromResult(result);
            }
        }
        public Task<DiagnosticoDto> ObtenerDiagnostico(int nId)
        {
            var result = new Diagnostico();
            if (nId > 0)
            {
                result = _appRepository.GetAll()
                                           .Where(x => x.Id == nId)
                                           .FirstOrDefault();

            }
            var result1 = new DiagnosticoDto();
            result1.Id = result.Id;
            result1.IdPaciente = result.IdPaciente;
            result1.Diagnosticos = result.Diagnosticos;
            result1.Procedimiento = result.Procedimiento;
            result1.PlanAseguir = result.PlanAseguir;
            result1.FechaInicioTerapia = result.FechaInicioTerapia;
            result1.HoraTerapia = result.HoraTerapia;
            result1.MinutoTerapia = result.MinutoTerapia;
            result1.CantidadTerapia = result.CantidadTerapia;
            result1.IntervaloTerapia = result.IntervaloTerapia;
            result1.TenantId = result.TenantId;
            result1.UserName = result.UserName;
            result1.IsActive = result.IsActive;
            result1.FechaCreacion = result.FechaCreacion;

            return Task.FromResult(result1);
        }



        protected override void MapToEntity(DiagnosticoDto updateInput, Diagnostico ent)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            ent.IdPaciente = updateInput.IdPaciente;
            ent.Diagnosticos = updateInput.Diagnosticos;
            ent.Procedimiento = updateInput.Procedimiento;
            ent.PlanAseguir = updateInput.PlanAseguir;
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
