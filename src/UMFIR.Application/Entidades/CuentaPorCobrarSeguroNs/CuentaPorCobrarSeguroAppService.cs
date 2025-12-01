using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.CuentaPorCobrarSeguroNs.Dto;
using UMFIR.Entidades.PacienteNs;
using UMFIR.Entidades.ReclamosFacturacionNs;
using UMFIR.Entidades.SeguroNs;

namespace UMFIR.Entidades.CuentaPorCobrarSeguroNs
{
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_CuentasPorCobrar)]
    public class CuentaPorCobrarSeguroAppService : AsyncCrudAppService<CuentaPorCobrarSeguro, CuentaPorCobrarSeguroDto, int, PagedCuentaPorCobrarSeguroResultRequestDto, CreateCuentaPorCobrarSeguroDto, CuentaPorCobrarSeguroDto>, ICuentaPorCobrarSeguroAppService
    {
        private readonly IRepository<CuentaPorCobrarSeguro> _repository;
        private readonly IRepository<Paciente> _pacienteRepository;
        private readonly IRepository<Seguros> _seguroRepository;

        public CuentaPorCobrarSeguroAppService(
            IRepository<CuentaPorCobrarSeguro> repository,
            IRepository<Paciente> pacienteRepository,
            IRepository<Seguros> seguroRepository
        ) : base(repository)
        {
            _repository = repository;
            _pacienteRepository = pacienteRepository;
            _seguroRepository = seguroRepository;
        }

        [HttpGet]
        public async Task<PagedResultDto<CuentaPorCobrarSeguroDto>> GetCuentasConFiltros(PagedCuentaPorCobrarSeguroResultRequestDto input)
        {
            var query = from cuenta in _repository.GetAll()
                        join paciente in _pacienteRepository.GetAll() on cuenta.PacienteId equals paciente.Id into pacientes
                        from paciente in pacientes.DefaultIfEmpty()
                        join seguro in _seguroRepository.GetAll() on cuenta.SeguroId equals seguro.Id into seguros
                        from seguro in seguros.DefaultIfEmpty()
                        where cuenta.IsActive
                        select new CuentaPorCobrarSeguroDto
                        {
                            Id = cuenta.Id,
                            ReclamoSeguroId = cuenta.ReclamoSeguroId,
                            PacienteId = cuenta.PacienteId,
                            SeguroId = cuenta.SeguroId,
                            NumeroFactura = cuenta.NumeroFactura,
                            FechaFactura = cuenta.FechaFactura,
                            FechaVencimiento = cuenta.FechaVencimiento,
                            MontoOriginal = cuenta.MontoOriginal,
                            MontoAdeudado = cuenta.MontoAdeudado,
                            MontoPagado = cuenta.MontoPagado,
                            EstadoCuenta = cuenta.EstadoCuenta,
                            DiasVencimiento = cuenta.DiasVencimiento,
                            RangoAntiguedad = cuenta.RangoAntiguedad,
                            TipoPagador = cuenta.TipoPagador,
                            ContactoCobranza = cuenta.ContactoCobranza,
                            UltimaGestionCobranza = cuenta.UltimaGestionCobranza,
                            AccionCobranza = cuenta.AccionCobranza,
                            ObservacionesCobranza = cuenta.ObservacionesCobranza,
                            EnProcesoLegal = cuenta.EnProcesoLegal,
                            AgenciaCobranza = cuenta.AgenciaCobranza,
                            ComisionCobranza = cuenta.ComisionCobranza,
                            RequiereAtencionEspecial = cuenta.RequiereAtencionEspecial,
                            IsActive = cuenta.IsActive,
                            NombrePaciente = paciente != null ? paciente.NombresCompleto : "",
                            NombreSeguro = seguro != null ? seguro.Descripcion : ""
                        };

            // Aplicar filtros
            if (input.SeguroId.HasValue)
                query = query.Where(x => x.SeguroId == input.SeguroId.Value);

            if (input.PacienteId.HasValue)
                query = query.Where(x => x.PacienteId == input.PacienteId.Value);

            if (!string.IsNullOrWhiteSpace(input.EstadoCuenta))
                query = query.Where(x => x.EstadoCuenta == input.EstadoCuenta);

            if (input.FechaDesde.HasValue)
                query = query.Where(x => x.FechaFactura >= input.FechaDesde.Value);

            if (input.FechaHasta.HasValue)
                query = query.Where(x => x.FechaFactura <= input.FechaHasta.Value);

            if (input.EnProcesoLegal.HasValue)
                query = query.Where(x => x.EnProcesoLegal == input.EnProcesoLegal.Value);

            if (!string.IsNullOrWhiteSpace(input.RangoAntiguedad))
                query = query.Where(x => x.RangoAntiguedad == input.RangoAntiguedad);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.FechaFactura)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            return new PagedResultDto<CuentaPorCobrarSeguroDto>(totalCount, items);
        }

        [HttpPost]
        public async Task ActualizarEstadoCuenta(int id, string nuevoEstado)
        {
            var cuenta = await _repository.GetAsync(id);
            cuenta.EstadoCuenta = nuevoEstado;
            cuenta.ModificadoPor = AbpSession.UserId?.ToString();
            cuenta.FechaModificacion = DateTime.Now;
            await _repository.UpdateAsync(cuenta);
        }

        [HttpPost]
        public async Task RegistrarGestionCobranza(int id, string accion, string observaciones)
        {
            var cuenta = await _repository.GetAsync(id);
            cuenta.AccionCobranza = accion;
            cuenta.ObservacionesCobranza = observaciones;
            cuenta.UltimaGestionCobranza = DateTime.Now;
            cuenta.ModificadoPor = AbpSession.UserId?.ToString();
            cuenta.FechaModificacion = DateTime.Now;
            await _repository.UpdateAsync(cuenta);
        }

        public override async Task<CuentaPorCobrarSeguroDto> CreateAsync(CreateCuentaPorCobrarSeguroDto input)
        {
            var entity = ObjectMapper.Map<CuentaPorCobrarSeguro>(input);
            entity.FechaCreacion = DateTime.Now;
            entity.CreadoPor = AbpSession.UserId?.ToString();
            entity.IsActive = true;
            entity.TenantId = AbpSession.TenantId ?? 0;

            // Calcular dias de vencimiento y rango
            entity.DiasVencimiento = (int)(DateTime.Now - entity.FechaVencimiento).TotalDays;
            entity.RangoAntiguedad = CalcularRangoAntiguedad(entity.DiasVencimiento);

            await _repository.InsertAsync(entity);
            await CurrentUnitOfWork.SaveChangesAsync();

            return ObjectMapper.Map<CuentaPorCobrarSeguroDto>(entity);
        }

        private string CalcularRangoAntiguedad(int dias)
        {
            if (dias <= 30) return "0-30";
            if (dias <= 60) return "31-60";
            if (dias <= 90) return "61-90";
            return "91+";
        }
    }
}
