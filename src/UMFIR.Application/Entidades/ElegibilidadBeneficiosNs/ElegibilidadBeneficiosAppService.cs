using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.ElegibilidadBeneficiosNs.Dto;
using UMFIR.Entidades.PacienteNs;
using UMFIR.Entidades.SeguroNs;

namespace UMFIR.Entidades.ElegibilidadBeneficiosNs
{
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_Pacientes)]
    public class ElegibilidadBeneficiosAppService : AsyncCrudAppService<ElegibilidadBeneficios.ElegibilidadBeneficios, ElegibilidadBeneficiosDto, int, PagedElegibilidadBeneficiosResultRequestDto, CreateElegibilidadBeneficiosDto, ElegibilidadBeneficiosDto>, IElegibilidadBeneficiosAppService
    {
        private readonly IRepository<ElegibilidadBeneficios.ElegibilidadBeneficios> _repository;
        private readonly IRepository<Paciente> _pacienteRepository;
        private readonly IRepository<Seguros> _seguroRepository;

        public ElegibilidadBeneficiosAppService(
            IRepository<ElegibilidadBeneficios.ElegibilidadBeneficios> repository,
            IRepository<Paciente> pacienteRepository,
            IRepository<Seguros> seguroRepository
        ) : base(repository)
        {
            _repository = repository;
            _pacienteRepository = pacienteRepository;
            _seguroRepository = seguroRepository;
        }

        [HttpGet]
        public async Task<PagedResultDto<ElegibilidadBeneficiosDto>> GetElegibilidadConFiltros(PagedElegibilidadBeneficiosResultRequestDto input)
        {
            var query = from elegibilidad in _repository.GetAll()
                        join paciente in _pacienteRepository.GetAll() on elegibilidad.PacienteId equals paciente.Id into pacientes
                        from paciente in pacientes.DefaultIfEmpty()
                        join seguro in _seguroRepository.GetAll() on elegibilidad.SeguroId equals seguro.Id into seguros
                        from seguro in seguros.DefaultIfEmpty()
                        where elegibilidad.IsActive
                        select new ElegibilidadBeneficiosDto
                        {
                            Id = elegibilidad.Id,
                            PacienteId = elegibilidad.PacienteId,
                            SeguroId = elegibilidad.SeguroId,
                            NumeroPoliza = elegibilidad.NumeroPoliza,
                            FechaVerificacion = elegibilidad.FechaVerificacion,
                            EstadoElegibilidad = elegibilidad.EstadoElegibilidad,
                            MontoCobertura = elegibilidad.MontoCobertura,
                            MontoDeducible = elegibilidad.MontoDeducible,
                            MontoCopagoConsulta = elegibilidad.MontoCopagoConsulta,
                            MontoCopagoMedicamentos = elegibilidad.MontoCopagoMedicamentos,
                            PlanCobertura = elegibilidad.PlanCobertura,
                            FechaInicioCobertura = elegibilidad.FechaInicioCobertura,
                            FechaFinCobertura = elegibilidad.FechaFinCobertura,
                            TipoAfiliacion = elegibilidad.TipoAfiliacion,
                            GrupoBeneficiario = elegibilidad.GrupoBeneficiario,
                            ServiciosCubiertos = elegibilidad.ServiciosCubiertos,
                            LimitacionesEspeciales = elegibilidad.LimitacionesEspeciales,
                            ObservacionesElegibilidad = elegibilidad.ObservacionesElegibilidad,
                            RequierePreautorizacion = elegibilidad.RequierePreautorizacion,
                            ProveedorPreferido = elegibilidad.ProveedorPreferido,
                            FechaUltimaActualizacion = elegibilidad.FechaUltimaActualizacion,
                            IsActive = elegibilidad.IsActive,
                            NombrePaciente = paciente != null ? paciente.NombresCompleto : "",
                            NombreSeguro = seguro != null ? seguro.Descripcion : ""
                        };

            // Aplicar filtros
            if (input.PacienteId.HasValue)
                query = query.Where(x => x.PacienteId == input.PacienteId.Value);

            if (input.SeguroId.HasValue)
                query = query.Where(x => x.SeguroId == input.SeguroId.Value);

            if (!string.IsNullOrWhiteSpace(input.EstadoElegibilidad))
                query = query.Where(x => x.EstadoElegibilidad == input.EstadoElegibilidad);

            if (!string.IsNullOrWhiteSpace(input.TipoAfiliacion))
                query = query.Where(x => x.TipoAfiliacion == input.TipoAfiliacion);

            if (input.FechaDesde.HasValue)
                query = query.Where(x => x.FechaVerificacion >= input.FechaDesde.Value);

            if (input.FechaHasta.HasValue)
                query = query.Where(x => x.FechaVerificacion <= input.FechaHasta.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.FechaVerificacion)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            return new PagedResultDto<ElegibilidadBeneficiosDto>(totalCount, items);
        }

        [HttpGet]
        public async Task<ElegibilidadBeneficiosDto> GetElegibilidadPorPaciente(int pacienteId, int seguroId)
        {
            var elegibilidad = await _repository.GetAll()
                .FirstOrDefaultAsync(x => x.PacienteId == pacienteId && x.SeguroId == seguroId && x.IsActive);

            if (elegibilidad == null)
                return null;

            return ObjectMapper.Map<ElegibilidadBeneficiosDto>(elegibilidad);
        }

        [HttpGet]
        public async Task<ElegibilidadBeneficiosDto> VerificarElegibilidad(int pacienteId, int seguroId)
        {
            var elegibilidad = await _repository.GetAll()
                .FirstOrDefaultAsync(x => x.PacienteId == pacienteId && x.SeguroId == seguroId && x.IsActive);

            if (elegibilidad != null)
            {
                // Actualizar fecha de verificacion
                elegibilidad.FechaVerificacion = DateTime.Now;
                elegibilidad.FechaUltimaActualizacion = DateTime.Now;
                elegibilidad.ActualizadoPor = AbpSession.UserId?.ToString();
                await _repository.UpdateAsync(elegibilidad);
            }

            return elegibilidad != null ? ObjectMapper.Map<ElegibilidadBeneficiosDto>(elegibilidad) : null;
        }

        [HttpPost]
        public async Task ActualizarEstadoElegibilidad(int id, string nuevoEstado)
        {
            var elegibilidad = await _repository.GetAsync(id);
            elegibilidad.EstadoElegibilidad = nuevoEstado;
            elegibilidad.FechaUltimaActualizacion = DateTime.Now;
            elegibilidad.ActualizadoPor = AbpSession.UserId?.ToString();
            await _repository.UpdateAsync(elegibilidad);
        }

        public override async Task<ElegibilidadBeneficiosDto> CreateAsync(CreateElegibilidadBeneficiosDto input)
        {
            var entity = ObjectMapper.Map<ElegibilidadBeneficios.ElegibilidadBeneficios>(input);
            entity.FechaVerificacion = DateTime.Now;
            entity.FechaUltimaActualizacion = DateTime.Now;
            entity.ActualizadoPor = AbpSession.UserId?.ToString();
            entity.IsActive = true;
            entity.TenantId = AbpSession.TenantId ?? 0;

            await _repository.InsertAsync(entity);
            await CurrentUnitOfWork.SaveChangesAsync();

            return ObjectMapper.Map<ElegibilidadBeneficiosDto>(entity);
        }
    }
}
