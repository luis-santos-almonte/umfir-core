using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.UI;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.ContabilidadNs.Dto;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Servicio de aplicación para gestión de cuentas contables
    /// </summary>
    [AbpAuthorize(PermissionNames.Pages_Contabilidad)]
    public class CuentaContableAppService : UMFIRAppServiceBase, ICuentaContableAppService
    {
        private readonly IRepository<CuentaContable> _cuentaRepository;
        private readonly IMapper _mapper;

        public CuentaContableAppService(
            IRepository<CuentaContable> cuentaRepository,
            IMapper mapper)
        {
            _cuentaRepository = cuentaRepository;
            _mapper = mapper;
        }

        public async Task<CuentaContableDto> GetAsync(int id)
        {
            var cuenta = await _cuentaRepository.GetAll()
                .Include(c => c.CuentaPadre)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cuenta == null)
                throw new UserFriendlyException("Cuenta contable no encontrada");

            return _mapper.Map<CuentaContableDto>(cuenta);
        }

        public async Task<CuentaContableDto> GetByCodigoAsync(string codigo)
        {
            var cuenta = await _cuentaRepository.GetAll()
                .Include(c => c.CuentaPadre)
                .FirstOrDefaultAsync(c => c.Codigo == codigo && c.IsActive);

            if (cuenta == null)
                throw new UserFriendlyException($"Cuenta contable con código {codigo} no encontrada");

            return _mapper.Map<CuentaContableDto>(cuenta);
        }

        public async Task<PagedResultDto<CuentaContableDto>> GetAllAsync(PagedCuentaContableRequestDto input)
        {
            var query = _cuentaRepository.GetAll()
                .Include(c => c.CuentaPadre)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Keyword),
                    c => c.Codigo.Contains(input.Keyword) || c.Nombre.Contains(input.Keyword))
                .WhereIf(input.TipoCuenta.HasValue, c => c.TipoCuenta == input.TipoCuenta.Value)
                .WhereIf(input.Nivel.HasValue, c => c.Nivel == input.Nivel.Value)
                .WhereIf(input.PermiteMovimiento.HasValue, c => c.PermiteMovimiento == input.PermiteMovimiento.Value)
                .WhereIf(input.SoloActivas == true, c => c.IsActive);

            var totalCount = await query.CountAsync();

            var cuentas = await query
                .OrderBy(c => c.Codigo)
                .PageBy(input)
                .ToListAsync();

            return new PagedResultDto<CuentaContableDto>(
                totalCount,
                _mapper.Map<List<CuentaContableDto>>(cuentas));
        }

        public async Task<List<CuentaContableDto>> GetCatalogoJerarquicoAsync()
        {
            var cuentas = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.CuentaPadreId == null)
                .OrderBy(c => c.Codigo)
                .ToListAsync();

            var resultado = new List<CuentaContableDto>();

            foreach (var cuenta in cuentas)
            {
                var dto = _mapper.Map<CuentaContableDto>(cuenta);
                dto.CuentasHijas = await GetCuentasHijasRecursivoAsync(cuenta.Id);
                resultado.Add(dto);
            }

            return resultado;
        }

        private async Task<List<CuentaContableDto>> GetCuentasHijasRecursivoAsync(int cuentaPadreId)
        {
            var hijas = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.CuentaPadreId == cuentaPadreId)
                .OrderBy(c => c.Codigo)
                .ToListAsync();

            var resultado = new List<CuentaContableDto>();

            foreach (var hija in hijas)
            {
                var dto = _mapper.Map<CuentaContableDto>(hija);
                dto.CuentasHijas = await GetCuentasHijasRecursivoAsync(hija.Id);
                resultado.Add(dto);
            }

            return resultado;
        }

        public async Task<List<CuentaContableSelectDto>> GetCuentasParaMovimientoAsync()
        {
            var cuentas = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.PermiteMovimiento)
                .OrderBy(c => c.Codigo)
                .ToListAsync();

            return _mapper.Map<List<CuentaContableSelectDto>>(cuentas);
        }

        public async Task<List<CuentaContableSelectDto>> GetCuentasPorTipoAsync(TipoCuenta tipoCuenta)
        {
            var cuentas = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.TipoCuenta == tipoCuenta && c.PermiteMovimiento)
                .OrderBy(c => c.Codigo)
                .ToListAsync();

            return _mapper.Map<List<CuentaContableSelectDto>>(cuentas);
        }

        [AbpAuthorize(PermissionNames.Pages_Contabilidad_CuentasContables)]
        public async Task<CuentaContableDto> CreateAsync(CreateCuentaContableDto input)
        {
            // Validar que el código no exista
            if (await ExisteCodigoAsync(input.Codigo))
                throw new UserFriendlyException($"Ya existe una cuenta con el código {input.Codigo}");

            // Validar cuenta padre si se especifica
            if (input.CuentaPadreId.HasValue)
            {
                var padre = await _cuentaRepository.FirstOrDefaultAsync(input.CuentaPadreId.Value);
                if (padre == null)
                    throw new UserFriendlyException("La cuenta padre especificada no existe");

                if (padre.PermiteMovimiento)
                    throw new UserFriendlyException("No se pueden crear subcuentas de una cuenta que permite movimiento");
            }

            var cuenta = _mapper.Map<CuentaContable>(input);
            cuenta.TenantId = AbpSession.TenantId;

            await _cuentaRepository.InsertAsync(cuenta);
            await CurrentUnitOfWork.SaveChangesAsync();

            return _mapper.Map<CuentaContableDto>(cuenta);
        }

        [AbpAuthorize(PermissionNames.Pages_Contabilidad_CuentasContables)]
        public async Task<CuentaContableDto> UpdateAsync(UpdateCuentaContableDto input)
        {
            var cuenta = await _cuentaRepository.FirstOrDefaultAsync(input.Id);
            if (cuenta == null)
                throw new UserFriendlyException("Cuenta contable no encontrada");

            _mapper.Map(input, cuenta);

            await _cuentaRepository.UpdateAsync(cuenta);
            await CurrentUnitOfWork.SaveChangesAsync();

            return _mapper.Map<CuentaContableDto>(cuenta);
        }

        [AbpAuthorize(PermissionNames.Pages_Contabilidad_CuentasContables)]
        public async Task DeleteAsync(int id)
        {
            var cuenta = await _cuentaRepository.FirstOrDefaultAsync(id);
            if (cuenta == null)
                throw new UserFriendlyException("Cuenta contable no encontrada");

            // Validar que no tenga cuentas hijas
            var tieneHijas = await _cuentaRepository.GetAll()
                .AnyAsync(c => c.CuentaPadreId == id && c.IsActive);

            if (tieneHijas)
                throw new UserFriendlyException("No se puede eliminar una cuenta que tiene subcuentas");

            // Soft delete
            cuenta.IsActive = false;
            await _cuentaRepository.UpdateAsync(cuenta);
        }

        public async Task<bool> ExisteCodigoAsync(string codigo)
        {
            return await _cuentaRepository.GetAll()
                .AnyAsync(c => c.Codigo == codigo && c.IsActive);
        }

        public async Task<List<CuentaContableDto>> GetCuentasHijasAsync(int cuentaPadreId)
        {
            var hijas = await _cuentaRepository.GetAll()
                .Include(c => c.CuentaPadre)
                .Where(c => c.CuentaPadreId == cuentaPadreId && c.IsActive)
                .OrderBy(c => c.Codigo)
                .ToListAsync();

            return _mapper.Map<List<CuentaContableDto>>(hijas);
        }
    }
}
