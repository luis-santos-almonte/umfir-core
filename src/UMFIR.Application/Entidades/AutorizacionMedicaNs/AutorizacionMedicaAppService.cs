using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.AutoMapper;
using Abp.Collections.Extensions;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore;
using Abp.EntityFrameworkCore.Uow;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Abp.UI;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.AutorizacionMedicaNs.Dto;
using UMFIR.Entidades.PacienteNs;
using UMFIR.Entidades.PacienteNs.Dto;
using UMFIR.Entidades.SeguroNs;
using UMFIR.Shared;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UMFIR.Entidades.AutorizacionMedicaNs
{
    [AbpAuthorize(PermissionNames.Pages_Pacientes)] 
    public class AutorizacionMedicaAppService : AsyncCrudAppService<AutorizacionMedica, AutorizacionMedicaDto, int, PagedAutorizarResultRequestDto, AutorizacionMedicaDto, AutorizacionMedicaDto>, IAutorizacionMedicaAppService

    {

        private readonly IRepository<Paciente> _pacienteRepository;
        private readonly IRepository<AutorizacionMedica> _autorizarRepository;
        private readonly IRepository<Seguros> _seguroRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;



        public AutorizacionMedicaAppService(
            IRepository<AutorizacionMedica> autorizarRepository,
           IRepository<Paciente> pacienteRepository,
           IRepository<Seguros> seguroRepository,
          IAbpSession abpSession,
           LogInManager logInManager) : base(autorizarRepository)

        {
            _seguroRepository = seguroRepository;
            _autorizarRepository = autorizarRepository;
            _pacienteRepository = pacienteRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public Task<PagedResultDto<ConsultaAutorizacionDto>> GetConsulta(PagedAutorizarResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                List<ConsultaAutorizacionDto> query = new List<ConsultaAutorizacionDto>();
                if (input.idPaciente == 0 || input.idPaciente == null)
                {
                    query = (from autorizacion in _autorizarRepository.GetAll()
                             join paciente in _pacienteRepository.GetAll()
                             on autorizacion.IdPaciente equals paciente.Id
                             into pacienteGroup
                             from paciente in pacienteGroup.DefaultIfEmpty()
                             join seguro in _seguroRepository.GetAll()
                             on paciente.IdSeguro equals seguro.Id
                             into seguroGroup
                             from seguro in seguroGroup.DefaultIfEmpty()
                             where autorizacion.FechaTerapia.Date >= input.fecha.Value.Date
                                && autorizacion.FechaTerapia.Date <= input.fechaFin.Value.Date
                                && seguro.RNC != "0" && seguro.RNC != null
                                && ((!string.IsNullOrEmpty(input.Keyword) && autorizacion.NoAutorizacion.Equals(input.Keyword))
                               || (autorizacion.NoAutorizacion != null && autorizacion.NoAutorizacion != ""))
                             select new ConsultaAutorizacionDto
                             {
                                 Id = autorizacion.Id,
                                 Identificacion = paciente.Identificacion,
                                 NombresCompleto = paciente.NombresCompleto,
                                 IdPaciente = paciente.Id,
                                 IdDiagnostico = autorizacion.IdDiagnostico,
                                 IdSeguro = seguro.Id,
                                 NoAutorizacion = autorizacion.NoAutorizacion,
                                 Tipomotivo = autorizacion.Tipomotivo,
                                 FechaTerapia = autorizacion.FechaTerapia,
                                 IdAutorizacion = autorizacion.IdAutorizacion,
                                 NombreSeguro = seguro.Descripcion,
                                 Monto = autorizacion.Monto,
                                 Estado = autorizacion.Estado,
                                 numeroAfiliado = paciente.numeroAfiliado,
                                 Nss = paciente.Nss,
                                  tipoEvento = autorizacion.tipoEvento,
                                esEventoLaboral = autorizacion.esEventoLaboral,
                                idSeguroCobertura = autorizacion.idSeguroCobertura,
                                numeroEventoLaboral = autorizacion.numeroEventoLaboral ,
                                empleadorNombre = autorizacion.empleadorNombre,
                                empleadorRNC = autorizacion.empleadorRNC,
                                fechaEvento = autorizacion.fechaEvento ,
                                descripcionEvento = autorizacion.descripcionEvento,
                                autorizadoPorSRL = autorizacion.autorizadoPorSRL
                              }).OrderByDescending(e => e.Tipomotivo).OrderByDescending(e => e.FechaTerapia).ToList();
                }
                else
                {

                    query = (from autorizacion in _autorizarRepository.GetAll()
                             join paciente in _pacienteRepository.GetAll()
                             on autorizacion.IdPaciente equals paciente.Id
                             into pacienteGroup
                             from paciente in pacienteGroup.DefaultIfEmpty()
                             join seguro in _seguroRepository.GetAll()
                             on paciente.IdSeguro equals seguro.Id
                             into seguroGroup
                             from seguro in seguroGroup.DefaultIfEmpty()
                             where paciente.Id.Equals(input.idPaciente)
                               && autorizacion.FechaTerapia.Date >= input.fecha.Value.Date
                               && autorizacion.FechaTerapia.Date <= input.fechaFin.Value.Date
                               //&& ((!string.IsNullOrEmpty(input.Keyword)  && autorizacion.NoAutorizacion.Equals(input.Keyword))
                               //|| (autorizacion.NoAutorizacion != null && autorizacion.NoAutorizacion != ""))
                             select new ConsultaAutorizacionDto
                             {
                                 Id = autorizacion.Id,
                                 Identificacion = paciente.Identificacion,
                                 NombresCompleto = paciente.NombresCompleto,
                                 IdPaciente = paciente.Id,
                                 IdDiagnostico = autorizacion.IdDiagnostico,
                                 IdSeguro = seguro.Id,
                                 NoAutorizacion = autorizacion.NoAutorizacion,
                                 Tipomotivo = autorizacion.Tipomotivo,
                                 FechaTerapia = autorizacion.FechaTerapia,
                                 IdAutorizacion = autorizacion.IdAutorizacion,
                                 NombreSeguro = seguro.Descripcion,
                                 Monto = autorizacion.Monto,
                                 Estado = autorizacion.Estado,
                                 numeroAfiliado = paciente.numeroAfiliado,
                                 Nss = paciente.Nss,
                                 tipoEvento = autorizacion.tipoEvento,
                                 esEventoLaboral = autorizacion.esEventoLaboral,
                                 idSeguroCobertura = autorizacion.idSeguroCobertura,
                                 numeroEventoLaboral = autorizacion.numeroEventoLaboral,
                                 empleadorNombre = autorizacion.empleadorNombre,
                                 empleadorRNC = autorizacion.empleadorRNC,
                                 fechaEvento = autorizacion.fechaEvento,
                                 descripcionEvento = autorizacion.descripcionEvento,
                                 autorizadoPorSRL = autorizacion.autorizadoPorSRL
                             }).OrderByDescending(e => e.Tipomotivo).OrderByDescending(e=> e.FechaTerapia).ToList();
                }
                var listadoAutorizacion = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result = new PagedResultDto<ConsultaAutorizacionDto>(query.Count(), ObjectMapper.Map<List<ConsultaAutorizacionDto>>(listadoAutorizacion));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                // Log error si es necesario
                List<ConsultaAutorizacionDto> listadoAutorizacion = new();
                var result = new PagedResultDto<ConsultaAutorizacionDto>(0, new List<ConsultaAutorizacionDto>());
                return Task.FromResult(result);
            }

        }
        public Task<PagedResultDto<ConsultaAutorizacionDto>> GetCierrConsulta(PagedCierreAutorizarResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                List<ConsultaAutorizacionDto> query = new List<ConsultaAutorizacionDto>();
                if (input.idSeguro > 0)
                {
                    query = (from autorizacion in _autorizarRepository.GetAll()
                             join paciente in _pacienteRepository.GetAll()
                             on autorizacion.IdPaciente equals paciente.Id
                             into pacienteGroup
                             from paciente in pacienteGroup.DefaultIfEmpty()
                             join seguro in _seguroRepository.GetAll()
                             on paciente.IdSeguro equals seguro.Id
                             into seguroGroup
                             from seguro in seguroGroup.DefaultIfEmpty()
                             where autorizacion.FechaTerapia.Date >= input.fecha.Value.Date
                                && autorizacion.FechaTerapia.Date <= input.fechaFin.Value.Date
                                && seguro.RNC != "0" && seguro.RNC != null
                                && autorizacion.IdSeguro == input.idSeguro
                             select new ConsultaAutorizacionDto
                             {
                                 Id = autorizacion.Id,
                                 Identificacion = paciente.Identificacion,
                                 NombresCompleto = paciente.NombresCompleto,
                                 IdPaciente = paciente.Id,
                                 IdDiagnostico = autorizacion.IdDiagnostico,
                                 IdSeguro = seguro.Id,
                                 NoAutorizacion = autorizacion.NoAutorizacion,
                                 Tipomotivo = autorizacion.Tipomotivo,
                                 FechaTerapia = autorizacion.FechaTerapia,
                                 IdAutorizacion = autorizacion.IdAutorizacion,
                                 NombreSeguro = seguro.Descripcion,
                                 Monto = autorizacion.Monto,
                                 Estado = autorizacion.Estado,
                                 Lote = autorizacion.Lote ,
                                 Ncf=autorizacion.Ncf,
                                 IndSel=autorizacion.IndSel,
                                 tipoEvento = autorizacion.tipoEvento,
                                 esEventoLaboral = autorizacion.esEventoLaboral,
                                 idSeguroCobertura = autorizacion.idSeguroCobertura,
                                 numeroEventoLaboral = autorizacion.numeroEventoLaboral,
                                 empleadorNombre = autorizacion.empleadorNombre,
                                 empleadorRNC = autorizacion.empleadorRNC,
                                 fechaEvento = autorizacion.fechaEvento,
                                 descripcionEvento = autorizacion.descripcionEvento,
                                 autorizadoPorSRL = autorizacion.autorizadoPorSRL


                             }).ToList();
                }
                else {
                    query = (from autorizacion in _autorizarRepository.GetAll()
                             join paciente in _pacienteRepository.GetAll()
                             on autorizacion.IdPaciente equals paciente.Id
                             into pacienteGroup
                             from paciente in pacienteGroup.DefaultIfEmpty()
                             join seguro in _seguroRepository.GetAll()
                             on paciente.IdSeguro equals seguro.Id
                             into seguroGroup
                             from seguro in seguroGroup.DefaultIfEmpty()
                             where autorizacion.FechaTerapia.Date >= input.fecha.Value.Date
                                && autorizacion.FechaTerapia.Date <= input.fechaFin.Value.Date
                                && seguro.RNC != "0" && seguro.RNC != null 
                             select new ConsultaAutorizacionDto
                             {
                                 Id = autorizacion.Id,
                                 Identificacion = paciente.Identificacion,
                                 NombresCompleto = paciente.NombresCompleto,
                                 IdPaciente = paciente.Id,
                                 IdDiagnostico = autorizacion.IdDiagnostico,
                                 IdSeguro = seguro.Id,
                                 NoAutorizacion = autorizacion.NoAutorizacion,
                                 Tipomotivo = autorizacion.Tipomotivo,
                                 FechaTerapia = autorizacion.FechaTerapia,
                                 IdAutorizacion = autorizacion.IdAutorizacion,
                                 NombreSeguro = seguro.Descripcion,
                                 Monto = autorizacion.Monto, 
                                 Estado = autorizacion.Estado,
                                 Lote = autorizacion.Lote,
                                 Ncf = autorizacion.Ncf,
                                 IndSel = autorizacion.IndSel,
                                 tipoEvento = autorizacion.tipoEvento,
                                 esEventoLaboral = autorizacion.esEventoLaboral,
                                 idSeguroCobertura = autorizacion.idSeguroCobertura,
                                 numeroEventoLaboral = autorizacion.numeroEventoLaboral,
                                 empleadorNombre = autorizacion.empleadorNombre,
                                 empleadorRNC = autorizacion.empleadorRNC,
                                 fechaEvento = autorizacion.fechaEvento,
                                 descripcionEvento = autorizacion.descripcionEvento,
                                 autorizadoPorSRL = autorizacion.autorizadoPorSRL

                             }).ToList();
                }
                    var listadoAutorizacion = query
                        .Skip(input.SkipCount)
                        .Take(input.MaxResultCount)
                        .ToList();

                var result = new PagedResultDto<ConsultaAutorizacionDto>(query.Count(), ObjectMapper.Map<List<ConsultaAutorizacionDto>>(listadoAutorizacion));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                // Log error si es necesario
                List<ConsultaAutorizacionDto> listadoAutorizacion = new();
                var result = new PagedResultDto<ConsultaAutorizacionDto>(0, new List<ConsultaAutorizacionDto>());
                return Task.FromResult(result);
            }

        }

        public async Task<AutorizacionMedica> Registrar(AutorizacionMedica entity)
        {


            var hca = _autorizarRepository.GetAll()
                                            .Where(x => x.IdPaciente == entity.IdPaciente)
                                            .AsNoTracking()
                                            .FirstOrDefault();

            if (hca.Id != entity.Id && (hca != null && hca.Id > 0))
            {
                throw new UserFriendlyException("Historial Médico existe", "Este código del historial médico  ya esta en uso");
            }

            hca.IdPaciente = entity.IdPaciente;
            hca.IdSeguro = entity.IdSeguro;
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
            hca.FechaTerapia = entity.FechaTerapia;
            hca.tipoEvento = entity.tipoEvento;
            hca.esEventoLaboral = entity.esEventoLaboral;
            hca.idSeguroCobertura = entity.idSeguroCobertura;
            hca.numeroEventoLaboral = entity.numeroEventoLaboral;
            hca.empleadorNombre = entity.empleadorNombre;
            hca.empleadorRNC = entity.empleadorRNC;
            hca.fechaEvento = entity.fechaEvento;
            hca.descripcionEvento = entity.descripcionEvento;
            hca.autorizadoPorSRL = entity.autorizadoPorSRL;

            await _autorizarRepository.InsertOrUpdateAsync(hca);
            hca = _autorizarRepository.GetAll()
                                          .Where(x => x.IdPaciente == entity.IdPaciente)
                                          .AsNoTracking()
                                          .FirstOrDefault();



            return hca;
        }


        public Task<PagedResultDto<AutorizacionMedicaDto>> getAutorizacionMedica(PagedAutorizarResultRequestDto input)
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
                var query = _autorizarRepository.GetAll()
                                           .Where(x => x.IdPaciente == idPaciente)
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
            if (id > 0)
            {
                result = _autorizarRepository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public Task<PagedResultDto<AutorizacionMedicaDto>> ObtenerDiagnosticoPaciente(int nIdPaciente, int nDiagnostico, int SkipCount, int MaxResultCount)
        {
            //que error retorna si no es numerica

            try
            {
                var result = new PagedResultDto<AutorizacionMedicaDto>(0, new List<AutorizacionMedicaDto>());
                if (nDiagnostico > 0)
                {
                    var query = _autorizarRepository.GetAll()
                                               .Where(x => x.IdDiagnostico == nDiagnostico && x.IdPaciente == nIdPaciente)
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
                else if (nIdPaciente > 0)
                {
                    var query = _autorizarRepository.GetAll()
                                               .Where(x => x.IdPaciente == nIdPaciente)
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
            try
            {

           
            var entity = ObjectMapper.Map<AutorizacionMedica>(input);
            entity.Estado = Estado.PENDIENTE.ToString();
            entity.IdPaciente = input.IdPaciente;
            entity.IdSeguro = entity.IdSeguro;
            entity.NoAutorizacion = input.NoAutorizacion;
            entity.Tipomotivo = input.Tipomotivo;
            entity.Descripcion = input.Descripcion +"";
            entity.Monto = input.Monto;
            entity.FechaCreacion = DateTime.Now;
            entity.IdDiagnostico = input.IdDiagnostico;
            entity.IdAutorizacion = input.IdAutorizacion;
            entity.HoraTerapia = input.HoraTerapia;
            entity.MinutoTerapia = input.MinutoTerapia;
            entity.cantidadTerapia = input.cantidadTerapia;
            entity.FechaTerapia = input.FechaTerapia;
            entity.tipoEvento = input.tipoEvento;
            entity.esEventoLaboral = input.esEventoLaboral;
            entity.idSeguroCobertura = input.idSeguroCobertura;
            entity.numeroEventoLaboral = input.numeroEventoLaboral;
            entity.empleadorNombre = input.empleadorNombre;
            entity.empleadorRNC = input.empleadorRNC;
            entity.fechaEvento = input.fechaEvento;
            entity.descripcionEvento = input.descripcionEvento;
            entity.autorizadoPorSRL = input.autorizadoPorSRL;
                var result = await _autorizarRepository.InsertAsync(entity);
            var lista = new List<AutorizacionMedica>();

            await CurrentUnitOfWork.SaveChangesAsync();
            return  input;
            }
            catch (Exception ex)
            {

                throw new UserFriendlyException("No se pudo realizar la autorización");
            }
        }

        public override async Task<AutorizacionMedicaDto> UpdateAsync(AutorizacionMedicaDto input)
        {
            CheckUpdatePermission();
            var entity = await _autorizarRepository.GetAsync(input.Id);

          //  AutorizacionMedica entity = new AutorizacionMedica();
                // Manually mapped since TenantDto contains non-editable properties too.
                entity.IdPaciente = input.IdPaciente;
                entity.IdSeguro = entity.IdSeguro;
                entity.NoAutorizacion = input.NoAutorizacion;
                entity.Tipomotivo = input.Tipomotivo;
                entity.Descripcion = input.Descripcion +"";
                entity.Monto = input.Monto;
                entity.FechaTerapia = input.FechaTerapia;
                entity.IsActive = input.IsActive;
                entity.tipoEvento = input.tipoEvento;
                entity.esEventoLaboral = input.esEventoLaboral;
                entity.idSeguroCobertura = input.idSeguroCobertura;
                entity.numeroEventoLaboral = input.numeroEventoLaboral;
                entity.empleadorNombre = input.empleadorNombre;
                entity.empleadorRNC = input.empleadorRNC;
                entity.fechaEvento = input.fechaEvento;
                entity.descripcionEvento = input.descripcionEvento;
                entity.autorizadoPorSRL = input.autorizadoPorSRL;

            var result = await _autorizarRepository.UpdateAsync(entity);

            await CurrentUnitOfWork.SaveChangesAsync();
            return input;
        }
        public async Task UpdateCierre(PagedCierreAutorizarResultRequestDto input)
        {
            CheckCreatePermission();

            // Obtener todas las entidades primero (fuera del loop de actualización)
            var entidadesSeleccionadas = input.lAutorizacionMedica.Where(x => x.IndSel == true).ToList();

            if (!entidadesSeleccionadas.Any())
                return;

            try
            {
                // Procesar en lotes para evitar transacciones muy largas
                var batchSize = 50; // Ajustar según necesidad
                int nLote = Secuencia_Movimiento.Generate();
          
                for (int i = 0; i < entidadesSeleccionadas.Count; i += batchSize)
                {
                    var batch = entidadesSeleccionadas.Skip(i).Take(batchSize);

                    foreach (var autoriza in batch)
                    {
                        var entity = await _autorizarRepository.GetAsync(autoriza.Id);

                        // Actualizar propiedades
                        autoriza.Estado = "GENERAR";
                        autoriza.Lote = nLote;

                        entity.IdPaciente = autoriza.IdPaciente;
                        entity.IdDiagnostico = autoriza.IdDiagnostico;
                        entity.IdSeguro = autoriza.IdSeguro;
                        entity.NoAutorizacion = autoriza.NoAutorizacion;
                        entity.Tipomotivo = autoriza.Tipomotivo;
                        entity.Descripcion = autoriza.Descripcion;
                        entity.Monto = autoriza.Monto;
                        entity.FechaTerapia = autoriza.FechaTerapia;
                        entity.IdAutorizacion = autoriza.IdAutorizacion;
                        entity.cantidadTerapia = autoriza.cantidadTerapia;
                        entity.HoraTerapia = autoriza.HoraTerapia;
                        entity.MinutoTerapia = autoriza.MinutoTerapia;
                        entity.FechaCreacion = autoriza.FechaCreacion;
                        entity.TenantId = autoriza.TenantId;
                        entity.IsActive = autoriza.IsActive;
                        entity.IndSel = autoriza.IndSel;
                        entity.Lote = autoriza.Lote;
                        entity.Estado = autoriza.Estado;
                        entity.tipoEvento = autoriza.tipoEvento;
                        entity.esEventoLaboral = autoriza.esEventoLaboral;
                        entity.idSeguroCobertura = autoriza.idSeguroCobertura;
                        entity.numeroEventoLaboral = autoriza.numeroEventoLaboral;
                        entity.empleadorNombre = autoriza.empleadorNombre;
                        entity.empleadorRNC = autoriza.empleadorRNC;
                        entity.fechaEvento = autoriza.fechaEvento;
                        entity.descripcionEvento = autoriza.descripcionEvento;
                        entity.autorizadoPorSRL = autoriza.autorizadoPorSRL;

                        await _autorizarRepository.UpdateAsync(entity);
                    }

                    // Guardar cambios por lote
                    await CurrentUnitOfWork.SaveChangesAsync();
                }
            }
            catch (DbUpdateException ex)
            {
                await HandleDbUpdateException(ex);
                throw;
            }
            catch (Exception ex)
            {
                // Log del error
                Logger.Error("Error en UpdateCierre", ex);
                throw;
            }
        }

        private async Task HandleDbUpdateException(DbUpdateException ex)
        {
            if (ex.InnerException != null)
            {
                var innerMessage = ex.InnerException.Message;

                if (innerMessage.Contains("UNIQUE constraint") ||
                    innerMessage.Contains("Duplicate entry"))
                {
                    throw new UserFriendlyException("El registro ya existe");
                }
                else if (innerMessage.Contains("FOREIGN KEY constraint"))
                {
                    throw new UserFriendlyException("Referencia inválida");
                }
                else if (innerMessage.Contains("NOT NULL constraint"))
                {
                    throw new UserFriendlyException("Faltan campos obligatorios");
                }
            }
        }
        public override Task<PagedResultDto<AutorizacionMedicaDto>> GetAllAsync(PagedAutorizarResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _autorizarRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NoAutorizacion.Contains(input.Keyword)
                                                                                          || x.Tipomotivo.Contains(input.Keyword)
                                                                                          || x.Descripcion.Contains(input.Keyword)).ToList();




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



        protected override void MapToEntity(AutorizacionMedicaDto input, AutorizacionMedica entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.IdPaciente = input.IdPaciente;
            entity.IdSeguro = entity.IdSeguro;
            entity.NoAutorizacion = input.NoAutorizacion;
            entity.Tipomotivo = input.Tipomotivo;
            entity.Descripcion = input.Descripcion;
            entity.Monto = input.Monto;
            entity.FechaTerapia = input.FechaTerapia;
            entity.IsActive = input.IsActive;
            entity.IndSel = input.IndSel;
            entity.Lote = input.Lote;
                }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var hist = await _autorizarRepository.GetAsync(input.Id);
            await _autorizarRepository.DeleteAsync(hist);
            var hca = await _autorizarRepository.GetAsync(input.Id);
            await _autorizarRepository.DeleteAsync(hca);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    
         
    }
}
