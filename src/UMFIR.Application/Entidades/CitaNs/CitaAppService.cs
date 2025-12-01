using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Abp.UI;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.AutorizacionMedicaNs;
using UMFIR.Entidades.CitaNs.Dto;
using UMFIR.Entidades.Comprobante;
using UMFIR.Entidades.ContabilidadNs;
using UMFIR.Entidades.CuentaPorCobrarSeguroNs;
using UMFIR.Entidades.DiagnosticoNs;
using UMFIR.Entidades.DiagnosticoNs.Dto;
using UMFIR.Entidades.PacienteNs;
using UMFIR.Entidades.SeguroNs;
using UMFIR.Shared;

namespace UMFIR.Entidades.CitaNs
{
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_Citas, PermissionNames.Pages_GrupoPacientes)]
     
    public class CitaAppService : AsyncCrudAppService<Cita, CitaDto, int, PagedCitaResultRequestDto, CitaDto, CitaDto>, ICitappService
    {
        private readonly OllamaStreamingClient ollama;
        private readonly IRepository<Cita, int> _repository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        private readonly IRepository<Paciente> _pacienteRepository;
        private readonly IRepository<Diagnostico> _appRepository;
        private readonly IRepository<AutorizacionMedica, int> _appAutRepositorys;
        private readonly IRepository<Seguros> _segurosRepository;
        private readonly AutorizacionMedicaAppService _autRepository;
        private readonly IContabilidadIntegracionService _contabilidadService;

        public CitaAppService(
              IRepository<Cita, int> repository,
              IRepository<Paciente> pacientRepository,
              IAbpSession abpSession,
              IRepository<Diagnostico> appRepositorys,
              IRepository<Seguros> segurosRepository,
              IRepository<AutorizacionMedica, int> appAutRepositorys,
              AutorizacionMedicaAppService autRepository,
              IContabilidadIntegracionService contabilidadService,
        LogInManager logInManager) : base(repository)
        {
            ollama = new OllamaStreamingClient();
            _repository = repository;
            _abpSession = abpSession;
            _logInManager = logInManager;
            _pacienteRepository = pacientRepository;
            _appRepository = appRepositorys;
            _appAutRepositorys = appAutRepositorys;
            _autRepository = autRepository;
            _segurosRepository = segurosRepository;
            _contabilidadService = contabilidadService;

           }


        public override async Task<CitaDto> CreateAsync(CitaDto input)
        {
            CheckCreatePermission();
            try
            {

                var tenantId = _abpSession.TenantId ?? AbpSession.GetTenantId(); // o un valor por defecto
                                                                                 // O simplemente no validar si es null y asignar un tenant por defecto
                if (_abpSession.TenantId == null)
                {
                    // Usar tenant por defecto (por ejemplo, 1) o lanzar un error más descriptivo
                    throw new UserFriendlyException("Debe iniciar sesión con un tenant válido");
                }

                var cita = ObjectMapper.Map<Cita>(input);
                cita.UserName = _abpSession.UserId.Value.ToString();
                cita.NombreApellido = input.NombreApellido;
                cita.Telefono = input.Telefono;
                cita.IsActive = true;
                cita.TenantId = _abpSession.TenantId.Value;
                cita.FechaCreacion = DateTime.Now;
                cita.Fecha = input.Fecha;
                cita.Hora = input.Hora;
                cita.Minuto = input.Minuto;
                cita.TipoCita = input.TipoCita;
                cita.idSeguro = input.idSeguro;
                cita.nss = input.nss;
                cita.Correo = input.Correo;
                cita.identificacion = input.identificacion;
                cita.MontoSeguro = input.MontoSeguro;
                cita.Direccion = input.Direccion;
                cita.NumAutorizacion = input.NumAutorizacion;
                cita.ObservCita = input.ObservCita;
                
                // Riesgo Laboral fields
                cita.EsRiesgoLaboral = input.EsRiesgoLaboral;
                cita.NumeroEventoLaboral = input.NumeroEventoLaboral;
                cita.EmpleadorNombre = input.EmpleadorNombre;
                cita.EmpleadorRNC = input.EmpleadorRNC;
                cita.FechaEventoLaboral = input.FechaEventoLaboral;
                cita.DescripcionEventoLaboral = input.DescripcionEventoLaboral;
                cita.AutorizadoPorSRL = input.AutorizadoPorSRL;
                cita.IdSeguroRiesgoLaboral = input.IdSeguroRiesgoLaboral;
                
                if (input.identificacion.IsNullOrEmpty())
                {
                    cita.Estado = Estado.PENDIENTE.ToString();
                }
                else
                {
                    cita.Estado = Estado.VALIDADO.ToString();
                }
                if (input.FechaCierre.ToString().IsNullOrEmpty())
                {
                    cita.FechaCierre = null;
                }
                else
                {
                    cita.FechaCierre = input.FechaCierre;
                }
                if (input.ObservCita.IsNullOrEmpty())
                {
                    cita.ObservCita = null;
                }
                else
                {
                    cita.ObservCita = input.ObservCita;
                }
                if (input.ObservTerapia.IsNullOrEmpty())
                {
                    cita.ObservTerapia = null;
                }
                else
                {
                    cita.ObservTerapia = input.ObservTerapia;
                }

                int id = await _repository.InsertAndGetIdAsync(cita);
                /*buscar si existe el paciente*/
                if ((!input.identificacion.IsNullOrEmpty()) || (!input.nss.IsNullOrEmpty()))
                {
                    var pac = _pacienteRepository.GetAll().Where(x => x.Identificacion == input.identificacion ).FirstOrDefault();
                    if (pac != null)
                    {
                        input.idPaciente = pac.Id;
                        input.nss = pac.Nss;
                        input.identificacion = pac.Identificacion;
                        if (input.Direccion.IsNullOrEmpty())
                        {
                            input.Direccion = pac.Direccion;
                        }
                        else
                        {
                            input.Direccion = pac.Direccion;
                        }

                        input.Correo = pac.Correo;
                        input.idSeguro = pac.IdSeguro;
                        input.NombreApellido = pac.NombresCompleto;
                        input.Telefono = pac.Telefono;
                        input.Estado = Estado.VALIDADO.ToString();
                    }
                    else
                    {
                        Paciente _paciente = new();
                        _paciente.Identificacion = input.identificacion;
                        _paciente.IdSeguro = (int)input.idSeguro;
                        _paciente.Nss = input.nss;
                        _paciente.NombresCompleto = input.NombreApellido;
                        _paciente.Direccion = input.Direccion;
                        _paciente.Telefono = input.Telefono;
                        _paciente.Correo = input.Correo;
                        _paciente.IsActive = true;
                        _paciente.TenantId = _abpSession.TenantId.Value;
                        _paciente.Fecha = DateTime.Now;
                        _pacienteRepository.Insert(_paciente);
                        await CurrentUnitOfWork.SaveChangesAsync();
                        var pac2 = _pacienteRepository.GetAll().Where(x => x.Identificacion == input.identificacion || x.Nss == input.nss).FirstOrDefault();
                        input.idPaciente = pac2.Id;
                        input.nss = pac2.Nss;
                        input.Estado = Estado.VALIDADO.ToString();
                    }
                }

                await CurrentUnitOfWork.SaveChangesAsync();

                var result = await _repository.GetAsync(id);

                return MapToEntityDto(result);
            }
            catch (Exception e)
            {
                throw new UserFriendlyException("Error generando la cita");
            }
        }
        public override async Task<CitaDto> UpdateAsync(CitaDto input)
        {
            
            
            input.Estado = Estado.PROCESADO.ToString();
            /*buscar si existe el paciente*/
            if ((!input.identificacion.IsNullOrEmpty()) || (!input.nss.IsNullOrEmpty()))
            {
                var pac =   _pacienteRepository.GetAll().Where(x => x.Identificacion == input.identificacion || x.Nss == input.nss).FirstOrDefault();
                if (pac != null)
                {
                    input.idPaciente = pac.Id;
                    input.nss = pac.Nss;
                    input.identificacion = pac.Identificacion;

                    if (input.Direccion.IsNullOrEmpty())
                    {
                        input.Direccion = pac.Direccion;
                    }
                    else
                    {
                        pac.Direccion = input.Direccion;
                        pac.Correo = input.Correo;
                        pac.IdSeguro = (int)input.idSeguro;
                        pac.Nss = input.nss;
                        pac.Telefono = input.Telefono;
                        _pacienteRepository.Update(pac); 
                    }


                    input.Correo = pac.Correo;
                    input.idSeguro = pac.IdSeguro;
                    input.NombreApellido = pac.NombresCompleto;
                    input.Telefono = pac.Telefono;
                    input.Estado = Estado.CONFIRMADO.ToString();

                }
                else
                {
                    Paciente _paciente = new();
                    _paciente.Identificacion = input.identificacion;
                    _paciente.IdSeguro = (int)input.idSeguro;
                    _paciente.Nss = input.nss;
                    _paciente.NombresCompleto = input.NombreApellido;
                    _paciente.Direccion = input.Direccion;
                    _paciente.Telefono = input.Telefono;
                    _paciente.Correo = input.Correo;
                    _paciente.IsActive = true;
                    _paciente.TenantId = _abpSession.TenantId.Value;
                    _paciente.Fecha = DateTime.Now;
                    _pacienteRepository.Insert(_paciente);
                     var pac2 = _pacienteRepository.GetAll().Where(x => x.Identificacion == input.identificacion || x.Nss == input.nss).FirstOrDefault();
                    input.idPaciente = pac2.Id;
                    input.nss = pac2.Nss;
                    input.Estado = Estado.CONFIRMADO.ToString();
                }
            }
            // Riesgo Laboral fields
           
            var cita = await _repository.GetAsync(input.Id);
            MapToEntity(input, cita);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(cita);
        }
        public async Task<CitaDto> PagadoAsync(CitaDto input)
        {
            CheckUpdatePermission();
            try
            {
            var cita = await _repository.GetAsync(input.Id);
            
            // Verificar si es riesgo laboral y cambiar al seguro SRL automáticamente
            if (cita.EsRiesgoLaboral && input.idSeguro != null && input.idSeguro > 1)
            {
                // Buscar el seguro de riesgos laborales (SRL)
                var seguroSRL = _segurosRepository.GetAll()
                    .Where(x => x.esRiesgoLaboral == true && x.IsActive == true)
                    .FirstOrDefault();
                
                if (seguroSRL != null)
                {
                    // Cambiar automáticamente al seguro SRL para riesgo laboral
                    input.idSeguro = seguroSRL.Id;
                    cita.idSeguro = seguroSRL.Id;
                }
                else
                {
                    throw new UserFriendlyException("No se encontró un seguro de riesgos laborales activo en el sistema");
                }
            }

            if (input.idSeguro > 1 && input.NumAutorizacion.IsNullOrEmpty() && input.MontoSeguro < 0)
            {
                throw new UserFriendlyException("El seguro no existe");
            }
            var _seguro = _segurosRepository.GetAll().Where(x => x.Id == input.idSeguro).FirstOrDefault();
             if (input.monto > 0 && input.idSeguro == 1)
            {
                input.Estado = Estado.PAGADO.ToString();
                // Para pagos privados (idSeguro == 1), registrar en cierre de caja
                cita.FechaCierre = DateTime.Now;
                cita.NumMovContab = await GenerarNumeroMovimientoContable();

                // Generar asiento contable para pago en efectivo
                try
                {
                        decimal valorMonto = decimal.Parse(input.monto.ToString());
                    await _contabilidadService.ContabilizarPagoCitaAsync(
                        cita.Id, valorMonto,
                        "EFECTIVO",
                        input.TipoCita,
                        input.NombreApellido);
                }
                catch (Exception exContab)
                {
                    Logger.Warn($"No se pudo generar el asiento contable para la cita {cita.Id}: {exContab.Message}");
                    // No se interrumpe el flujo principal, solo se registra el warning
                }
            }
           if (input.monto > 0 && input.MontoSeguro > 0 && input.idSeguro > 1)
            {
                input.Estado = Estado.PAGADO.ToString();

                // Generar asiento contable para el copago del paciente
                try
                {
                    decimal valorMonto = decimal.Parse(input.monto.ToString());
                    await _contabilidadService.ContabilizarPagoCitaAsync(
                        cita.Id,
                        valorMonto,
                        "EFECTIVO",
                        input.TipoCita,
                        input.NombreApellido);
                }
                catch (Exception exContab)
                {
                    Logger.Warn($"No se pudo generar el asiento contable para el copago de la cita {cita.Id}: {exContab.Message}");
                }
            }
            else
            {
                input.Estado = Estado.AUTORIZADO.ToString();
            }
            cita.ObservCita = input.ObservCita;
            MapToEntity(input, cita);


            if (input.idSeguro > 1 && input.MontoSeguro > 0)
            {
                var maxId = _appRepository.GetAll()
                         .Where(x => x.IdPaciente == Convert.ToInt32(input.idPaciente))
                         .Select(x => x.Id)
                         .DefaultIfEmpty()
                         .Max();
                 
                var diagnostico = _appRepository.GetAll()
                          .Where(x => x.Id == maxId).FirstOrDefault();

                var maxIdAu = _appAutRepositorys.GetAll()
                       .Where(x => x.IdPaciente == Convert.ToInt32(input.idPaciente) && x.IdDiagnostico == maxId)
                       .Select(x => x.IdAutorizacion)  // Suponiendo que la propiedad para el ID sea "Id"
                       .DefaultIfEmpty().Max();
                AutorizacionMedica aut;
                aut = new AutorizacionMedica();
                aut.IdPaciente = Convert.ToInt32(input.idPaciente);
                aut.IdDiagnostico = maxId;
                aut.IdSeguro = (int)(input.idSeguro != null ? input.idSeguro : 0);
                aut.FechaCreacion = DateTime.Now;
                aut.TenantId = input.TenantId;
                aut.UserName = _abpSession.GetUserId().ToString();
                aut.IsActive = true;
                if (diagnostico == null)
                {
                    aut.Descripcion = null;
                }
                else if (!String.IsNullOrEmpty(diagnostico.Diagnosticos))
                {
                    aut.Descripcion = diagnostico.Diagnosticos;
                }
                else
                {
                    aut.Descripcion = null;
                }
                if (input.TipoCita == TipoMovimiento.CONSULTA.ToString())
                {
                    aut.Tipomotivo = TipoMovimiento.CONSULTA.ToString();
                }
                else if (input.TipoCita == TipoMovimiento.TERAPIA.ToString())
                {
                    aut.Tipomotivo = TipoMovimiento.TERAPIA.ToString();
                }
                else if (input.TipoCita == TipoMovimiento.PROCEDIMIENTO.ToString())
                {
                    aut.Tipomotivo = TipoMovimiento.PROCEDIMIENTO.ToString();
                }
                if (maxIdAu > 0)
                {
                    aut.IdAutorizacion = maxIdAu + 1;
                }
                else
                {
                    aut.IdAutorizacion = 0;
                }
                aut.cantidadTerapia = 1;
                aut.HoraTerapia = 0;
                aut.MinutoTerapia = 0;
                aut.FechaTerapia = input.Fecha;
                aut.Monto = Convert.ToInt32(input.MontoSeguro);
                aut.NoAutorizacion = input.NumAutorizacion;
                aut.Estado = Estado.PENDIENTE.ToString();
                
                // Si es riesgo laboral, agregar información adicional a la autorización
                if (cita.EsRiesgoLaboral)
                {
                    aut.esEventoLaboral = true;
                    aut.numeroEventoLaboral = cita.NumeroEventoLaboral;
                    aut.empleadorNombre = cita.EmpleadorNombre;
                    aut.empleadorRNC = cita.EmpleadorRNC;
                    aut.fechaEvento = cita.FechaEventoLaboral;
                    aut.descripcionEvento = cita.DescripcionEventoLaboral;
                    aut.autorizadoPorSRL = cita.AutorizadoPorSRL ?? false;
                    aut.tipoEvento = "LABORAL";
                }
                
                int autorizacionId = await _appAutRepositorys.InsertAndGetIdAsync(aut);
                await CurrentUnitOfWork.SaveChangesAsync();

                // Crear cuenta por cobrar automáticamente para servicios con seguro
                await CrearCuentaPorCobrar(aut);

                // Generar asiento contable para autorización de seguro
                try
                {
                    var seguroNombre = _seguro?.Nombre ?? "Seguro";
                    decimal valorMontoSeguros= decimal.Parse(input.MontoSeguro.ToString());
                    await _contabilidadService.ContabilizarAutorizacionSeguroAsync(
                        autorizacionId,
                        (int)input.idSeguro,
                        seguroNombre,
                        valorMontoSeguros,
                        input.TipoCita,
                        cita.EsRiesgoLaboral);
                }
                catch (Exception exContab)
                {
                    Logger.Warn($"No se pudo generar el asiento contable para la autorización {autorizacionId}: {exContab.Message}");
                }
            }

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(cita);
            }
            catch (Exception ex)
            {

                throw new UserFriendlyException("No se pudo realizar la actualización");

            }
        }
        public async Task<CitaDto> TerapiaAsync(CitaDto input)
        {
            CheckUpdatePermission();
            try
            {

            var cita = await _repository.GetAsync(input.Id);

            var _seguro = _segurosRepository.GetAll().Where(x => x.Id == input.idSeguro).FirstOrDefault();
            if (_seguro.PagoDiferencia == 1)
            {
                input.Estado = Estado.PAGADO.ToString();
            }
            else
            {
                input.Estado = Estado.PROCESADO.ToString();
            }
            cita.ObservTerapia = input.ObservTerapia;
            MapToEntity(input, cita);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(cita);

            }
            catch (Exception ex)
            {

                throw new UserFriendlyException("No se pudo realizar la actualización");

            }
        }
        public async Task<CitaDto> AnuladoAsync(CitaDto input)
        {
            CheckUpdatePermission();
            try
            {

           
            if (input.ObservTerapia.IsNullOrEmpty())
            {
                throw new EntityNotFoundException(typeof(Cita), input.ObservTerapia);
            }
            var cita = await _repository.GetAsync(input.Id);
            input.Estado = Estado.ANULADO.ToString();
            cita.ObservCita = input.ObservCita;
            MapToEntity(input, cita);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(cita);

            }
            catch (Exception ex)
            {

                throw new UserFriendlyException("No se pudo realizar la anulación");

            }
        }
        public async Task<CitaDto> RecibidoAsync(CitaDto input)
        {
            CheckUpdatePermission();
            try
            {

            
            var cita = await _repository.GetAsync(input.Id);
            if (input.Estado == Estado.PAGADO.ToString() && (input.monto > 0 || input.MontoSeguro > 0))
            {
                input.Estado = Estado.CERRADO.ToString();
            }
            else
            {
                input.Estado = Estado.ANULADO.ToString();
            }
            cita.ObservCita = input.ObservCita;

            MapToEntity(input, cita);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(cita);

            }
            catch (Exception ex)
            {

                throw new UserFriendlyException("No se pudo realizar la recibo");

            }
        }

        public Task<PagedResultDto<CitaDto>> GetAll1Async(PagedCitaResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = _repository.GetAll()
                             .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                             {
                                 DateTime parsedDate;
                                 // Intentar convertir el Keyword a DateTime
                                 if (DateTime.TryParse(input.Keyword, out parsedDate))
                                 {
                                     // Comparar solo las fechas ignorando la hora
                                     return x.Fecha.Date == parsedDate.Date;
                                 }
                                 else
                                 {
                                     // Si no es una fecha válida, buscar en los otros campos
                                     return x.NombreApellido.Contains(input.Keyword) || x.Telefono.Contains(input.Keyword);
                                 }
                             })
                             .WhereIf(input.IsActive.HasValue, x => x.IsActive == input.IsActive)
                             .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                             .OrderByDescending(x => x.Fecha)
                             .ToList();

                List<Cita> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<CitaDto>(query.Count(), ObjectMapper.Map<List<CitaDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<CitaDto>(0, new List<CitaDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(CitaDto updateInput, Cita entity)
        {
            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(Comprobantes), updateInput.Id);
            }
            entity.NombreApellido = updateInput.NombreApellido;
            entity.Telefono = updateInput.Telefono;
            entity.IsActive = true;
            entity.TenantId = _abpSession.TenantId.Value;
            entity.FechaCreacion = DateTime.Now;
            entity.Fecha = updateInput.Fecha;
            entity.Hora = updateInput.Hora;
            entity.Minuto = updateInput.Minuto;
            entity.TipoCita = updateInput.TipoCita;
            entity.idSeguro = updateInput.idSeguro;
            entity.Correo = updateInput.Correo;
            entity.identificacion = updateInput.identificacion;
            entity.idPaciente = updateInput.idPaciente;
            if (!updateInput.UserTerapista.IsNullOrEmpty()) {
                entity.UserTerapista = updateInput.UserTerapista;
            }
            entity.nss = updateInput.nss;
            entity.Estado = updateInput.Estado;
            entity.monto = !String.IsNullOrEmpty(updateInput.monto.ToString()) ? updateInput.monto : 0;
            entity.MontoSeguro = !String.IsNullOrEmpty(updateInput.MontoSeguro.ToString()) ? updateInput.MontoSeguro : 0;
            entity.Direccion = updateInput.Direccion;
            entity.NumAutorizacion = updateInput.NumAutorizacion;
            entity.ObservCita = updateInput.ObservCita;
            entity.ObservTerapia = updateInput.ObservTerapia;
            // Riesgo Laboral fields
            entity.EsRiesgoLaboral = updateInput.EsRiesgoLaboral;
            entity.NumeroEventoLaboral = updateInput.NumeroEventoLaboral;
            entity.EmpleadorNombre = updateInput.EmpleadorNombre;
            entity.EmpleadorRNC = updateInput.EmpleadorRNC;
            entity.FechaEventoLaboral = updateInput.FechaEventoLaboral;
            entity.DescripcionEventoLaboral = updateInput.DescripcionEventoLaboral;
            entity.AutorizadoPorSRL = updateInput.AutorizadoPorSRL;
            entity.IdSeguroRiesgoLaboral = updateInput.IdSeguroRiesgoLaboral;


        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var cita = await _repository.GetAsync(input.Id);

            cita.ObservCita += "cerrado por el usuario " + _abpSession.GetUserId().ToString();


            //await _comprobanteRepository.DeleteAsync(comprobante);
            cita.IsActive = false;
            await _repository.UpdateAsync(cita);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
        public override Task<PagedResultDto<CitaDto>> GetAllAsync(PagedCitaResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {

                var query = _repository.GetAll()
                 .WhereIf(!input.fecha.ToString().IsNullOrWhiteSpace(), x => x.Fecha.Date.ToString("dd/MM/yyyy") == input.fecha.Value.ToString("dd/MM/yyyy"))
                 .WhereIf(input.IsActive.HasValue, x => x.IsActive == input.IsActive)
                 .WhereIf(!input.Keyword.IsNullOrEmpty(), x => x.TipoCita == input.Keyword || input.Keyword == "")
                 .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                 .OrderByDescending(x => x.Fecha)
                .ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<Cita> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<CitaDto>(query.Count(), ObjectMapper.Map<List<CitaDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
               
                var result = new PagedResultDto<CitaDto>(0, new List<CitaDto>());
                return Task.FromResult(result);
            }
        }

        public Task<List<ConsultaCitaDto>> GetConsulta(PagedCitaResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = Repository.GetAll()
                                          .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NombreApellido.Contains(input.Keyword) || x.identificacion.Contains(input.Keyword) || x.Correo.Contains(input.Keyword) || x.Telefono.Contains(input.Keyword) || x.TipoCita.Contains(input.Keyword))
                                          .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                                          .OrderByDescending(x => x.Id)
                                         .ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                ConsultaCitaDto cp = new();
                List<ConsultaCitaDto> listadoCita = new();
                List<Cita> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();
                foreach (var item in lista)
                {
                    cp = new();
                    cp.Id = item.Id;
                    cp.identificacion = item.identificacion;
                    cp.NombreApellido = item.NombreApellido;
                    cp.Telefono = item.Telefono;
                    cp.Correo = item.Correo;
                    cp.Fecha = item.Fecha;
                    cp.Hora = item.Hora;
                    cp.Minuto = item.Minuto;
                    cp.TipoCita = item.TipoCita;
                    cp.IdSeguro = item.idSeguro;
                    cp.idPaciente = item.idPaciente;
                    cp.nss = item.nss;
                    cp.monto = item.monto;
                    // Riesgo Laboral fields
                    cp.EsRiesgoLaboral = item.EsRiesgoLaboral;
                    cp.NumeroEventoLaboral = item.NumeroEventoLaboral;
                    cp.EmpleadorNombre = item.EmpleadorNombre;
                    cp.EmpleadorRNC = item.EmpleadorRNC;
                    cp.FechaEventoLaboral = item.FechaEventoLaboral;
                    cp.DescripcionEventoLaboral = item.DescripcionEventoLaboral;
                    cp.AutorizadoPorSRL = item.AutorizadoPorSRL;
                    cp.IdSeguroRiesgoLaboral = item.IdSeguroRiesgoLaboral;

                    listadoCita.Add(cp);

                }

                return Task.FromResult(listadoCita);
            }
            catch (Exception e)
            {
                ConsultaCitaDto cp = new();
                List<ConsultaCitaDto> listadoCitas = new();
                return Task.FromResult(listadoCitas);
            }
        }

        protected override IQueryable<Cita> CreateFilteredQuery(PagedCitaResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                return (IQueryable<Cita>)Repository.GetAll()
                                          .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NombreApellido.Contains(input.Keyword) || x.identificacion.Contains(input.Keyword) || x.Correo.Contains(input.Keyword) || x.Telefono.Contains(input.Keyword) || x.TipoCita.Contains(input.Keyword))
                                            .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                                       .OrderByDescending(x => x.Id);


                // return (IQueryable<Paciente>)result.ToList();
            }
            catch (Exception e)
            {
                Cita _pac = new();

                return (IQueryable<Cita>)_pac;
            }


        }
        public IQueryable<Cita> filtroCita(Int32 nIdPaciente)
        {

            try
            {
                return Repository.GetAll()
                                .WhereIf(!nIdPaciente.ToString().IsNullOrWhiteSpace(), x => x.idPaciente.Equals(nIdPaciente))
                                .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                                 .OrderByDescending(x => x.Id)
                                .AsQueryable();
            }
            catch (Exception e)
            {
                return new List<Cita>().AsQueryable();
            }

        }
        public IQueryable<Cita> filtroCitas(int nIdPaciente, DateTime dfecha, string identificacion, Int32 monto)
        {

            try
            {
                return Repository.GetAll()
                                .WhereIf(!nIdPaciente.ToString().IsNullOrWhiteSpace(), x => x.idPaciente.Equals(nIdPaciente))
                                .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                                .WhereIf(!dfecha.Date.ToString().IsNullOrWhiteSpace(), x => x.Fecha.Date.ToString("dd/MM/yyyy") == dfecha.Date.ToString("dd/MM/yyyy"))
                                .OrderByDescending(x => x.Id)
                                .AsQueryable();
            }
            catch (Exception e)
            {
                return new List<Cita>().AsQueryable();
            }

        }

        public List<HorarioTerapiaDto>  GetAllAFecha(DateTime fecha, int hora, int minuto) 
            {
            try
            {
                var query = _repository.GetAll()
                    .WhereIf(fecha != DateTime.MinValue, x => x.Fecha.Date.Day==fecha.Date.Day && x.Fecha.Date.Month == fecha.Date.Month && x.Fecha.Date.Year == fecha.Date.Year)
                    .WhereIf(!string.IsNullOrWhiteSpace(hora.ToString()), x => x.Hora == hora)
                    .WhereIf(!string.IsNullOrWhiteSpace(minuto.ToString()), x => x.Minuto == minuto)
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId == _abpSession.TenantId)
                     .ToList();
                List<HorarioTerapiaDto> lHorario= new List<HorarioTerapiaDto>();
                HorarioTerapiaDto horario = new HorarioTerapiaDto();
                foreach (var item in query)
                {
                    horario = new();
                    horario.Minuto = item.Minuto;
                    horario.Hora=item.Hora;
                    horario.Fecha=item.Fecha;
                    horario.UserTerapista=item.UserTerapista;
                    lHorario.Add(horario);
                 }
                 
                // El método probablemente no debería llamar a ToList() si va a devolver IQueryable
                // La línea comentada y "lista" no son necesarias y hay un error en "query.se.ToList()"


                return lHorario;
            }
            catch (Exception e)
            {
                List<HorarioTerapiaDto> lHorario = new List<HorarioTerapiaDto>();
                // El tipo de retorno del método es IQueryable<HorarioTerapiaDto>, 
                // pero se está intentando devolver un Task<PagedResultDto<CitaDto>>
                return lHorario;
            }
        }

        public async Task CrearcitasAsync(DiagnosticoDto input, Paciente pac)
        {
            Diagnostico _diagnostico = new();
            DateTime fechaActual = input.FechaInicioTerapia;
            fechaActual  =utilitario.MoverAlProximoDiaHabil(fechaActual);
            DateTime nuevaFecha= fechaActual;
           
           // AutorizacionMedicaDto aut;
           int nNumber = 0;
            int maxId = 0;
            try
            { 
              //  var pac = _pacienteRepository.Obtener(input.IdPaciente).Result;
                
                CitaDto cta;
                
                for (int i = 0; i <= input.CantidadTerapia - 1; i++)
                {
                    maxId = _appRepository.GetAll()
                                          .Where(x => x.IdPaciente == input.IdPaciente)
                                          .Select(x => x.Id)  // Suponiendo que la propiedad para el ID sea "Id"
                                          .DefaultIfEmpty()
                                          .Max();

                    cta = new();
                    cta.idPaciente = pac.Id;
                    cta.identificacion = pac.Identificacion;
                    cta.NombreApellido = pac.NombresCompleto;
                    cta.idSeguro = pac.IdSeguro;
                    cta.nss = pac.Nss;
                    cta.NumDiagTerapia = (maxId | 0) + 1;
                    cta.Correo = pac.Correo;
                    cta.Direccion = pac.Direccion;
                    cta.Hora = input.HoraTerapia;
                    cta.Minuto = input.MinutoTerapia;
                    cta.Fecha = fechaActual;
                    cta.FechaCreacion = fechaActual;
                    cta.TipoCita = TipoMovimiento.TERAPIA.ToString();
                    cta.TenantId = _abpSession.GetTenantId();
                    cta.UserName = _abpSession.GetUserId().ToString();
                    cta.UserTerapista = string.IsNullOrEmpty(input.UserTerapista) ? _abpSession.GetUserId().ToString() : input.UserTerapista;
                    cta.Telefono = pac.Telefono;
                   
                    if (!pac.Nss.IsNullOrEmpty())
                    {
                        cta.MontoSeguro = nNumber;
                    }
                    else
                    {
                        cta.MontoSeguro = 0;
                    }
                    var cita1 = this.filtroCitas(input.IdPaciente, fechaActual, pac.Identificacion, 0).ToList();
                    if (cita1.Count() > 0)
                    {
                        cta.Id = cita1[0].Id;
                        await this.UpdateAsync(cta);
                    }
                    else
                    {
                        await this.CreateAsync(cta);
                    }
                    await CurrentUnitOfWork.SaveChangesAsync();
                    nuevaFecha = utilitario.SumarDiasAFecha(fechaActual, input.IntervaloTerapia);
                    fechaActual = nuevaFecha;
                }
             
            }
            catch (Exception ex)
            {

                throw;
            }

        }
      


        /**********************************************/
        public async Task<String> ProcesarConsultaCitaAsync(string consultaUsuario)
        {
            Console.WriteLine($"Usuario: {consultaUsuario}");
            Console.WriteLine("Procesando consulta...\n");

            try
            {
                // Paso 1: Usar Ollama para extraer información de la consulta
                var criteriosBusqueda = await ExtraerCriteriosBusquedaAsync(consultaUsuario);
                Console.WriteLine($"Criterios extraídos: {criteriosBusqueda}");

                // Paso 2: Buscar en la base de datos
                var citas = Repository.GetAll()
                                      .WhereIf(!consultaUsuario.IsNullOrWhiteSpace(), x => x.NombreApellido.Contains(consultaUsuario))//|| x.identificacion.Contains(consultaUsuario) || x.Correo.Contains(consultaUsuario) || x.Telefono.Contains(consultaUsuario) || x.TipoCita.Contains(consultaUsuario))
                                       .OrderByDescending(x => x.Id)
                                         .ToList();

                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                ConsultaCitaDto cp = new();
                List<ConsultaCitaDto> listadoCita = new();
                List<Cita> lista = citas.ToList();
                foreach (var item in lista)
                {
                    cp = new();
                    cp.Id = item.Id;
                    cp.identificacion = item.identificacion;
                    cp.NombreApellido = item.NombreApellido;
                    cp.Telefono = item.Telefono;
                    cp.Correo = item.Correo;
                    cp.Fecha = item.Fecha;
                    cp.Hora = item.Hora;
                    cp.Minuto = item.Minuto;
                    cp.TipoCita = item.TipoCita;
                    cp.IdSeguro = item.idSeguro;
                    cp.idPaciente = item.idPaciente;
                    cp.nss = item.nss;
                    cp.monto = item.monto;
                    listadoCita.Add(cp);

                }

                Console.WriteLine($"Se encontraron {lista.Count()} citas");

                // Paso 3: Formatear la información para Ollama
                var informacionCitas = FormatearCitasParaIA(lista);

                // Paso 4: Usar Ollama para generar una respuesta natural
                var valor = await GenerarRespuestaNaturalAsync(consultaUsuario, informacionCitas);
                this.Dispose();
                return informacionCitas + " Toke: " + valor;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error procesando la consulta: {ex.Message}");
                return ex.Message;
            }

        }

        private async Task<string> ExtraerCriteriosBusquedaAsync(string consulta)
        {
            var messages = new[]
            {
            new Message
            {
                Role = "system",
                Content = @"Eres un asistente médico. Tu trabajo es extraer el nombre del paciente, cédula, o cualquier información identificativa de una consulta sobre citas médicas. 
                
                Ejemplos:
                - 'Busca las citas de Juan Pérez' -> 'Juan Pérez'
                - 'Quiero ver las citas del paciente con cédula 001-1234567-8' -> '001-1234567-8'
                - 'Mostrar citas de María' -> 'María'
                
                Solo responde con el criterio de búsqueda extraído, sin explicaciones adicionales."
            },
            new Message { Role = "user", Content = consulta }
        };

            var criterio = new StringBuilder();
            string ctoken = string.Empty;
            await ollama.ChatStreamAsync("fisiatra-model:latest", messages, token =>
            {
                criterio.Append(token);
                ctoken = token;
            });

            return criterio.ToString().Trim();
        }

        private string FormatearCitasParaIA(List<Cita> citas)
        {
            if (citas.Count == 0)
            {
                return "No se encontraron citas para los criterios especificados.";
            }

            var sb = new StringBuilder();
            sb.AppendLine($"Se encontraron {citas.Count} cita(s):");

            foreach (var cita in citas)
            {
                sb.AppendLine($"""
                - Cita ID: {cita.Id}
                  Paciente: {cita.NombreApellido}
                  Fecha: {cita.Fecha:dd/MM/yyyy HH:mm}v 
                  Estado: {cita.Estado}
                  Observaciones: {cita.ObservCita}
                  ObservTerapia:{cita.ObservTerapia}
                """);
            }

            return sb.ToString();
        }

        private async Task<String> GenerarRespuestaNaturalAsync(string consultaOriginal, string informacionCitas)
        {
            var messages = new[]
            {
            new Message
            {
                Role = "system",
                Content = @"Eres un asistente médico profesional y amigable. Tu trabajo es presentar información de citas médicas de manera clara y organizada.
                
                Instrucciones:
                - Presenta la información de forma estructurada y fácil de leer
                - Si hay múltiples citas, organízalas por fecha
                - Destaca información importante como citas próximas o estados especiales
                - Usa un tono profesional pero cálido
                - Si no hay citas, sugiere alternativas como verificar la información del paciente"
            },
            new Message
            {
                Role = "user",
                Content = $"Consulta original: {consultaOriginal}\n\nInformación encontrada:\n{informacionCitas}"
            }
        };
            String valor = "";
            Console.WriteLine("Asistente: ");
            await ollama.ChatStreamAsync("fisiatra-model:latest", messages, token =>
            {
                Console.WriteLine(token);
                valor = token;
            });
            Console.WriteLine("\n");
            return valor;
        }

        public void Dispose()
        {
            ollama?.Dispose();
        }

        /// <summary>
        /// Genera un número de movimiento contable único para transacciones de caja
        /// </summary>
        private async Task<int> GenerarNumeroMovimientoContable()
        {
            try
            {
                // Obtener el último número de movimiento contable del día
                var fechaHoy = DateTime.Today;
                var ultimoNumero = await _repository.GetAll()
                    .Where(x => x.FechaCierre.HasValue && 
                               x.FechaCierre.Value.Date == fechaHoy &&
                               x.NumMovContab.HasValue)
                    .Select(x => x.NumMovContab.Value)
                    .DefaultIfEmpty(0)
                    .MaxAsync();

                return ultimoNumero + 1;
            }
            catch
            {
                return 1;
            }
        }

        /// <summary>
        /// Crea automáticamente una cuenta por cobrar basada en una autorización médica
        /// </summary>
        private async Task CrearCuentaPorCobrar(AutorizacionMedica autorizacion)
        {
            try
            {
                // Nota: La cuenta por cobrar se registra automáticamente al crear la autorización
                // ya que ambas están vinculadas a través del IdAutorizacion.
                // El sistema de cuentas por cobrar consulta directamente las autorizaciones
                // para calcular los saldos pendientes.

             }
            catch (Exception ex)
            {
                Logger.Error($"Error al crear cuenta por cobrar para autorización ID {autorizacion.Id}: {ex.Message}", ex);
                throw new UserFriendlyException($"Error al registrar la cuenta por cobrar: {ex.Message}");
            }
        }

    }
}

