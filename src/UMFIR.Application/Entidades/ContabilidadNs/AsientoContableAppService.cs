using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.UI;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.ContabilidadNs.Dto;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Servicio de aplicación para gestión de asientos contables
    /// </summary>
    [AbpAuthorize(PermissionNames.Pages_Contabilidad)]
    public class AsientoContableAppService : UMFIRAppServiceBase, IAsientoContableAppService
    {
        private readonly IRepository<AsientoContable> _asientoRepository;
        private readonly IRepository<DetalleAsiento> _detalleRepository;
        private readonly IRepository<CuentaContable> _cuentaRepository;
        private readonly IRepository<PeriodoContable> _periodoRepository;
        private readonly IRepository<ConfiguracionContable> _configRepository;
        private readonly IMapper _mapper;

        public AsientoContableAppService(
            IRepository<AsientoContable> asientoRepository,
            IRepository<DetalleAsiento> detalleRepository,
            IRepository<CuentaContable> cuentaRepository,
            IRepository<PeriodoContable> periodoRepository,
            IRepository<ConfiguracionContable> configRepository,
            IMapper mapper)
        {
            _asientoRepository = asientoRepository;
            _detalleRepository = detalleRepository;
            _cuentaRepository = cuentaRepository;
            _periodoRepository = periodoRepository;
            _configRepository = configRepository;
            _mapper = mapper;
        }

        public async Task<AsientoContableDto> GetAsync(int id)
        {
            var asiento = await _asientoRepository.GetAll()
                .Include(a => a.Detalles).ThenInclude(d => d.CuentaContable)
                .Include(a => a.Detalles).ThenInclude(d => d.CentroCosto)
                .Include(a => a.PeriodoContable)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (asiento == null)
                throw new UserFriendlyException("Asiento contable no encontrado");

            return _mapper.Map<AsientoContableDto>(asiento);
        }

        public async Task<AsientoContableDto> GetByNumeroAsync(string numeroAsiento)
        {
            var asiento = await _asientoRepository.GetAll()
                .Include(a => a.Detalles).ThenInclude(d => d.CuentaContable)
                .Include(a => a.PeriodoContable)
                .FirstOrDefaultAsync(a => a.NumeroAsiento == numeroAsiento && a.IsActive);

            if (asiento == null)
                throw new UserFriendlyException($"Asiento contable {numeroAsiento} no encontrado");

            return _mapper.Map<AsientoContableDto>(asiento);
        }

        public async Task<PagedResultDto<AsientoContableDto>> GetAllAsync(PagedAsientoContableRequestDto input)
        {
            var query = _asientoRepository.GetAll()
                .Include(a => a.PeriodoContable)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Keyword),
                    a => a.NumeroAsiento.Contains(input.Keyword) ||
                         a.Concepto.Contains(input.Keyword) ||
                         a.NumeroDocumento.Contains(input.Keyword))
                .WhereIf(input.FechaDesde.HasValue, a => a.FechaAsiento >= input.FechaDesde.Value)
                .WhereIf(input.FechaHasta.HasValue, a => a.FechaAsiento <= input.FechaHasta.Value)
                .WhereIf(input.Estado.HasValue, a => a.Estado == input.Estado.Value)
                .WhereIf(!string.IsNullOrWhiteSpace(input.TipoDocumento), a => a.TipoDocumento == input.TipoDocumento)
                .WhereIf(!string.IsNullOrWhiteSpace(input.OrigenModulo), a => a.OrigenModulo == input.OrigenModulo)
                .WhereIf(input.PeriodoContableId.HasValue, a => a.PeriodoContableId == input.PeriodoContableId.Value)
                .WhereIf(input.EsAutomatico.HasValue, a => a.EsAutomatico == input.EsAutomatico.Value)
                .WhereIf(input.SoloActivos == true, a => a.IsActive);

            var totalCount = await query.CountAsync();

            var asientos = await query
                .OrderByDescending(a => a.FechaAsiento)
                .ThenByDescending(a => a.NumeroAsiento)
                .PageBy(input)
                .ToListAsync();

            return new PagedResultDto<AsientoContableDto>(
                totalCount,
                _mapper.Map<List<AsientoContableDto>>(asientos));
        }

        [AbpAuthorize(PermissionNames.Pages_Contabilidad_Asientos_Crear)]
        public async Task<AsientoContableDto> CreateAsync(CreateAsientoContableDto input)
        {
            // Validar que el período esté abierto
            var periodo = await ObtenerPeriodoParaFechaAsync(input.FechaAsiento);
            if (periodo == null)
                throw new UserFriendlyException("No existe un período contable para la fecha especificada");

            if (periodo.Estado != EstadoPeriodo.Abierto && periodo.Estado != EstadoPeriodo.Reabierto)
                throw new UserFriendlyException("El período contable está cerrado");

            // Validar que tenga al menos 2 líneas
            if (input.Detalles == null || input.Detalles.Count < 2)
                throw new UserFriendlyException("El asiento debe tener al menos 2 líneas de detalle");

            // Validar que esté cuadrado
            var totalDebito = input.Detalles.Sum(d => d.Debito);
            var totalCredito = input.Detalles.Sum(d => d.Credito);

            if (totalDebito != totalCredito)
                throw new UserFriendlyException($"El asiento no está cuadrado. Débitos: {totalDebito:N2}, Créditos: {totalCredito:N2}");

            // Validar cuentas
            await ValidarCuentasAsync(input.Detalles);

            // Crear asiento
            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = input.FechaAsiento,
                TipoDocumento = input.TipoDocumento,
                NumeroDocumento = input.NumeroDocumento,
                Concepto = input.Concepto,
                OrigenModulo = OrigenModuloContable.Manual,
                TotalDebito = totalDebito,
                TotalCredito = totalCredito,
                Estado = EstadoAsiento.Borrador,
                EsAutomatico = false,
                PeriodoContableId = periodo.Id,
                Observaciones = input.Observaciones,
                TenantId = AbpSession.TenantId,
                IsActive = true
            };

            // Agregar detalles
            int numeroLinea = 1;
            foreach (var detalle in input.Detalles)
            {
                var detalleEntity = _mapper.Map<DetalleAsiento>(detalle);
                detalleEntity.NumeroLinea = numeroLinea++;
                detalleEntity.TenantId = AbpSession.TenantId;
                asiento.Detalles.Add(detalleEntity);
            }

            await _asientoRepository.InsertAsync(asiento);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetAsync(asiento.Id);
        }

        [AbpAuthorize(PermissionNames.Pages_Contabilidad_Asientos_Crear)]
        public async Task<AsientoContableDto> UpdateAsync(UpdateAsientoContableDto input)
        {
            var asiento = await _asientoRepository.GetAll()
                .Include(a => a.Detalles)
                .FirstOrDefaultAsync(a => a.Id == input.Id);

            if (asiento == null)
                throw new UserFriendlyException("Asiento contable no encontrado");

            if (asiento.Estado != EstadoAsiento.Borrador)
                throw new UserFriendlyException("Solo se pueden editar asientos en estado Borrador");

            // Validar cuadre
            var totalDebito = input.Detalles.Sum(d => d.Debito);
            var totalCredito = input.Detalles.Sum(d => d.Credito);

            if (totalDebito != totalCredito)
                throw new UserFriendlyException($"El asiento no está cuadrado. Débitos: {totalDebito:N2}, Créditos: {totalCredito:N2}");

            // Validar cuentas
            await ValidarCuentasAsync(input.Detalles);

            // Actualizar asiento
            asiento.FechaAsiento = input.FechaAsiento;
            asiento.TipoDocumento = input.TipoDocumento;
            asiento.NumeroDocumento = input.NumeroDocumento;
            asiento.Concepto = input.Concepto;
            asiento.Observaciones = input.Observaciones;
            asiento.TotalDebito = totalDebito;
            asiento.TotalCredito = totalCredito;

            // Eliminar detalles anteriores
            foreach (var detalle in asiento.Detalles.ToList())
            {
                await _detalleRepository.DeleteAsync(detalle);
            }
            asiento.Detalles.Clear();

            // Agregar nuevos detalles
            int numeroLinea = 1;
            foreach (var detalle in input.Detalles)
            {
                var detalleEntity = _mapper.Map<DetalleAsiento>(detalle);
                detalleEntity.NumeroLinea = numeroLinea++;
                detalleEntity.AsientoContableId = asiento.Id;
                detalleEntity.TenantId = AbpSession.TenantId;
                asiento.Detalles.Add(detalleEntity);
            }

            await _asientoRepository.UpdateAsync(asiento);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetAsync(asiento.Id);
        }

        public async Task<AsientoContableDto> ContabilizarAsync(int asientoId)
        {
            var asiento = await _asientoRepository.FirstOrDefaultAsync(asientoId);
            if (asiento == null)
                throw new UserFriendlyException("Asiento contable no encontrado");

            if (asiento.Estado != EstadoAsiento.Borrador)
                throw new UserFriendlyException("Solo se pueden contabilizar asientos en estado Borrador");

            if (!asiento.EstaCuadrado)
                throw new UserFriendlyException("El asiento no está cuadrado");

            asiento.Estado = EstadoAsiento.Contabilizado;
            asiento.FechaContabilizacion = DateTime.Now;

            await _asientoRepository.UpdateAsync(asiento);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetAsync(asientoId);
        }

        [AbpAuthorize(PermissionNames.Pages_Contabilidad_Asientos_Aprobar)]
        public async Task<AsientoContableDto> AprobarAsync(AprobarAsientoDto input)
        {
            var asiento = await _asientoRepository.FirstOrDefaultAsync(input.AsientoId);
            if (asiento == null)
                throw new UserFriendlyException("Asiento contable no encontrado");

            if (asiento.Estado != EstadoAsiento.Contabilizado)
                throw new UserFriendlyException("Solo se pueden aprobar asientos contabilizados");

            asiento.Estado = EstadoAsiento.Aprobado;
            asiento.UsuarioAprobacion = AbpSession.UserId?.ToString();
            asiento.FechaAprobacion = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(input.Observaciones))
            {
                asiento.Observaciones = (asiento.Observaciones ?? "") + "\n[Aprobación] " + input.Observaciones;
            }

            await _asientoRepository.UpdateAsync(asiento);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetAsync(input.AsientoId);
        }

        [AbpAuthorize(PermissionNames.Pages_Contabilidad_Asientos_Anular)]
        public async Task<AsientoContableDto> AnularAsync(AnularAsientoDto input)
        {
            var asiento = await _asientoRepository.GetAll()
                .Include(a => a.Detalles).ThenInclude(d => d.CuentaContable)
                .FirstOrDefaultAsync(a => a.Id == input.AsientoId);

            if (asiento == null)
                throw new UserFriendlyException("Asiento contable no encontrado");

            if (asiento.Estado == EstadoAsiento.Anulado)
                throw new UserFriendlyException("El asiento ya está anulado");

            // Anular asiento
            asiento.Estado = EstadoAsiento.Anulado;
            asiento.UsuarioAnulacion = AbpSession.UserId?.ToString();
            asiento.FechaAnulacion = DateTime.Now;
            asiento.MotivoAnulacion = input.MotivoAnulacion;

            // Generar asiento de reversión si se solicita
            if (input.GenerarReversion && asiento.Estado == EstadoAsiento.Contabilizado)
            {
                var reversion = await CrearAsientoReversionAsync(asiento, input.MotivoAnulacion);
                asiento.AsientoReversionId = reversion.Id;
            }

            await _asientoRepository.UpdateAsync(asiento);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetAsync(input.AsientoId);
        }

        private async Task<AsientoContable> CrearAsientoReversionAsync(AsientoContable asientoOriginal, string motivo)
        {
            var reversion = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = DateTime.Today,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Ajuste,
                NumeroDocumento = $"REV-{asientoOriginal.NumeroAsiento}",
                Concepto = $"Reversión de asiento {asientoOriginal.NumeroAsiento}: {motivo}",
                OrigenModulo = asientoOriginal.OrigenModulo,
                OrigenId = asientoOriginal.OrigenId,
                TotalDebito = asientoOriginal.TotalCredito,
                TotalCredito = asientoOriginal.TotalDebito,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = asientoOriginal.PeriodoContableId,
                TenantId = AbpSession.TenantId,
                IsActive = true
            };

            // Invertir débitos y créditos
            int numeroLinea = 1;
            foreach (var detalle in asientoOriginal.Detalles)
            {
                reversion.Detalles.Add(new DetalleAsiento
                {
                    CuentaContableId = detalle.CuentaContableId,
                    NumeroLinea = numeroLinea++,
                    Debito = detalle.Credito,
                    Credito = detalle.Debito,
                    Descripcion = $"Reversión: {detalle.Descripcion}",
                    CentroCostoId = detalle.CentroCostoId,
                    TerceroId = detalle.TerceroId,
                    TipoTercero = detalle.TipoTercero,
                    NombreTercero = detalle.NombreTercero,
                    TenantId = AbpSession.TenantId,
                    IsActive = true
                });
            }

            await _asientoRepository.InsertAsync(reversion);
            return reversion;
        }

        public async Task DeleteAsync(int id)
        {
            var asiento = await _asientoRepository.FirstOrDefaultAsync(id);
            if (asiento == null)
                throw new UserFriendlyException("Asiento contable no encontrado");

            if (asiento.Estado != EstadoAsiento.Borrador)
                throw new UserFriendlyException("Solo se pueden eliminar asientos en estado Borrador");

            asiento.IsActive = false;
            await _asientoRepository.UpdateAsync(asiento);
        }

        public async Task<bool> ValidarCuadradoAsync(int asientoId)
        {
            var asiento = await _asientoRepository.FirstOrDefaultAsync(asientoId);
            return asiento?.EstaCuadrado ?? false;
        }

        public async Task<string> GenerarNumeroAsientoAsync()
        {
            var anio = DateTime.Now.Year;
            var prefijo = $"AS-{anio}-";

            var ultimoNumero = await _asientoRepository.GetAll()
                .Where(a => a.NumeroAsiento.StartsWith(prefijo))
                .OrderByDescending(a => a.NumeroAsiento)
                .Select(a => a.NumeroAsiento)
                .FirstOrDefaultAsync();

            int siguiente = 1;
            if (!string.IsNullOrEmpty(ultimoNumero))
            {
                var partes = ultimoNumero.Split('-');
                if (partes.Length == 3 && int.TryParse(partes[2], out int ultimo))
                {
                    siguiente = ultimo + 1;
                }
            }

            return $"{prefijo}{siguiente:D5}";
        }

        public async Task<PagedResultDto<AsientoContableDto>> GetByOrigenAsync(string origenModulo, int? origenId)
        {
            var query = _asientoRepository.GetAll()
                .Include(a => a.PeriodoContable)
                .Where(a => a.OrigenModulo == origenModulo && a.IsActive)
                .WhereIf(origenId.HasValue, a => a.OrigenId == origenId.Value);

            var asientos = await query
                .OrderByDescending(a => a.FechaAsiento)
                .ToListAsync();

            return new PagedResultDto<AsientoContableDto>(
                asientos.Count,
                _mapper.Map<List<AsientoContableDto>>(asientos));
        }

        private async Task<PeriodoContable> ObtenerPeriodoParaFechaAsync(DateTime fecha)
        {
            return await _periodoRepository.GetAll()
                .FirstOrDefaultAsync(p => p.Anio == fecha.Year &&
                                         p.Mes == fecha.Month &&
                                         p.IsActive);
        }

        private async Task ValidarCuentasAsync(List<CreateDetalleAsientoDto> detalles)
        {
            foreach (var detalle in detalles)
            {
                var cuenta = await _cuentaRepository.FirstOrDefaultAsync(detalle.CuentaContableId);
                if (cuenta == null)
                    throw new UserFriendlyException($"La cuenta con ID {detalle.CuentaContableId} no existe");

                if (!cuenta.PermiteMovimiento)
                    throw new UserFriendlyException($"La cuenta {cuenta.Codigo} - {cuenta.Nombre} no permite movimientos");

                if (!cuenta.IsActive)
                    throw new UserFriendlyException($"La cuenta {cuenta.Codigo} - {cuenta.Nombre} está inactiva");
            }
        }
    }
}
