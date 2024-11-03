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
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.HistorialClinicoActualNs;
using UMFIR.Entidades.PacienteNs.Dto;

namespace UMFIR.Entidades.PacienteNs
{
    [AbpAuthorize(PermissionNames.Pages_Pacientes)]
    public class PacienteAppService : AsyncCrudAppService<Paciente, PacienteDto, int, PagedPacientetResultRequestDto, PacienteDto, PacienteDto>, IPacienteAppService
    {

        private readonly IRepository<Paciente> _pacienteRepository;
        private readonly IRepository<HistorialClinicoActual> _historialRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public PacienteAppService(
            IRepository<Paciente, int> pacienteRepository,
            IRepository<Paciente> pacientRepository,
            IRepository<HistorialClinicoActual> historialRepository,
            IAbpSession abpSession,
           LogInManager logInManager) : base(pacienteRepository)
        {
            _pacienteRepository = pacientRepository;
            _abpSession = abpSession;
            _historialRepository = historialRepository;
            _logInManager = logInManager;
        }

        public async Task<Paciente> Registrar(Paciente entity)
        {


            var paciente = _pacienteRepository.GetAll()
                                            .Where(x => x.Identificacion == entity.Identificacion)
                                            .AsNoTracking()
                                            .FirstOrDefault();

            if (paciente.Id != entity.Id && (paciente != null && paciente.Id > 0))
            {
                throw new UserFriendlyException("Paciente existe", "Este código de paciente ya esta en uso");
            }

            paciente.TenantId = _abpSession.TenantId.Value;
            paciente.UserName = _abpSession.UserId.ToString();
            paciente.IsActive = true;
            paciente.Fecha = DateTime.Now;
            await _pacienteRepository.InsertOrUpdateAsync(entity);
            paciente = _pacienteRepository.GetAll()
                                          .Where(x => x.Identificacion == entity.Identificacion)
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


            return paciente;
        }

        public Task<Paciente> getIdentificacion(string cIdentificacion)

        {
            var result = new Paciente();
            if (!String.IsNullOrEmpty(cIdentificacion))
            {
                result = Repository.GetAll()
                                          .Where(x => x.Identificacion == cIdentificacion)
                                          .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public Task<Paciente> Obtener(int id)
        {
            var result = new Paciente();
            if (id > 0)
            {
                //var listaHistorialClinicoActual = _historialRepository.GetAll()
                //               .Where(x => x.IdPaciente == id)
                //               .ToList();
                result = Repository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();
                //result.ListaHistClinicaActuals= listaHistorialClinicoActual;
            }

            return Task.FromResult(result);
        }
        public override async Task<PacienteDto> CreateAsync(PacienteDto input)
        {
            CheckCreatePermission();
            try
            {
                var paciente = ObjectMapper.Map<Paciente>(input);
                var tenantId = _abpSession.TenantId;
                if (tenantId == null)
                { paciente.TenantId = 0; }
                else
                { paciente.TenantId = tenantId.Value; }
                paciente.UserName = _abpSession.GetUserId().ToString();
                paciente.IsActive = true;
                paciente.Fecha = DateTime.Now;
                paciente.IdSeguro = input.IdSeguro;
                paciente.Direccion = input.Direccion;
                paciente.Nss = input.Nss;
                paciente.Sexo = input.Sexo;
                paciente.Tutor = input.Tutor;
                paciente.numeroAfiliado = input.numeroAfiliado;
                var result = await _pacienteRepository.InsertAsync(paciente);


                //result.ListaHistClinicaActuals = lista;
                await CurrentUnitOfWork.SaveChangesAsync();
                return MapToEntityDto(result);
            }
            catch (Exception ex)
            {

                throw;
            }

        }


        public override async Task<PacienteDto> UpdateAsync(PacienteDto input)
        {
            CheckUpdatePermission();
            var paciente = await _pacienteRepository.GetAsync(input.Id);
            MapToEntity(input, paciente);


            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(paciente);
        }
        public override Task<PagedResultDto<PacienteDto>> GetAllAsync(PagedPacientetResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _pacienteRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NombresCompleto.Contains(input.Keyword)
                                                                                     || x.Identificacion.Contains(input.Keyword))
                                     .ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<Paciente> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<PacienteDto>(query.Count(), ObjectMapper.Map<List<PacienteDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<PacienteDto>(0, new List<PacienteDto>());
                return Task.FromResult(result);
            }
        }

        public Task<List<ConsultaPacienteDto>> GetConsulta(PagedPacientetResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _pacienteRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NombresCompleto.Contains(input.Keyword)
                                                                                     || x.Identificacion.Contains(input.Keyword))
                                     .ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                ConsultaPacienteDto cp = new();
                List<ConsultaPacienteDto> listadoPaciente = new();
                List<Paciente> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();
                foreach (var item in lista)
                {
                    cp = new();
                    cp.Id = item.Id;
                    cp.Identificacion = item.Identificacion;
                    cp.NombresCompleto = item.NombresCompleto;
                    cp.Sexo = item.Sexo == "M" ? "Masculino" : "Femenino";
                    cp.Telefono = item.Telefono;
                    cp.Correo = item.Correo;
                    cp.Nss = item.Nss;
                    listadoPaciente.Add(cp);
                }

                return Task.FromResult(listadoPaciente);
            }
            catch (Exception e)
            {
                ConsultaPacienteDto cp = new();
                List<ConsultaPacienteDto> listadoPaciente = new();
                return Task.FromResult(listadoPaciente);
            }
        }

        protected override IQueryable<Paciente> CreateFilteredQuery(PagedPacientetResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                return (IQueryable<Paciente>)Repository.GetAll()
                                          .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NombresCompleto.Contains(input.Keyword) || x.Identificacion.Contains(input.Keyword))
                                          ;



                // return (IQueryable<Paciente>)result.ToList();
            }
            catch (Exception e)
            {
                Paciente _pac = new();

                return (IQueryable<Paciente>)_pac;
            }





        }

        protected override void MapToEntity(PacienteDto updateInput, Paciente entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.NombresCompleto = updateInput.NombresCompleto;
            entity.Telefono = updateInput.Telefono;
            entity.Correo = updateInput.Correo;
            entity.FecNac = updateInput.FecNac;
            entity.UserName = _abpSession.UserId.Value.ToString();
            entity.TenantId = 1;// _abpSession.TenantId.Value;
            entity.IsActive = updateInput.IsActive;
            entity.Fecha = DateTime.Now;
            entity.Sexo = updateInput.Sexo;
            entity.IdSeguro = updateInput.IdSeguro;
            entity.Direccion = updateInput.Direccion;
            entity.Tutor = updateInput.Tutor;
            entity.Nss = updateInput.Nss;
            entity.numeroAfiliado = updateInput.numeroAfiliado;
            //if (updateInput.ListaHistClinicaActuals.Count()> 0) { 
            //entity.ListaHistClinicaActuals = updateInput.ListaHistClinicaActuals;
            //}
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var paciente = await _pacienteRepository.GetAsync(input.Id);
            await _pacienteRepository.DeleteAsync(paciente);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }

        public async Task<List<object>> GetPatientDocuments(string patientId)
        {
            string folderPath = Path.Combine("C:\\Desarrollo\\repositorio\\UMFIR\\9.3.0\\aspnet-core\\src\\UMFIR.Web.Host\\wwwroot", "Pacientes", patientId);

            // Si la carpeta no existe, retorna una lista vacía o un mensaje de error como objeto
            if (!Directory.Exists(folderPath))
            {
                return new List<object> { new { Error = "La carpeta no existe." } };
            }

            // Obtener los archivos de la carpeta
            var files = Directory.GetFiles(folderPath)
                .Select(f => new
                {
                    FileName = Path.GetFileName(f),
                    FileType = Path.GetExtension(f),
                    FilePath = $"C:/Desarrollo/repositorio/UMFIR/9.3.0/aspnet-core/src/UMFIR.Web.Host/wwwroot/Pacientes/{patientId}/{Path.GetFileName(f)}"
                })
                .Cast<object>()  // Se debe convertir a object para ajustarse al tipo de retorno
                .ToList();

            return files; // Retorna la lista de archivos
        }

    }

    }
