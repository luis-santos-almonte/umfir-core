using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.ContabilidadNs;
using UMFIR.Entidades.Material;
using UMFIR.Entidades.MovimientoMaterial.Dto;

namespace UMFIR.Entidades.MovimientoMaterial
{
    [AbpAuthorize]
    //[AbpAuthorize(PermissionNames.Pages_MovimientosMateriales)]
    public class MovimientoMaterialAppService : AsyncCrudAppService<MovimientosMateriales, MovimientoMaterialDto, int, PagedMovimientoMaterialResultRequestDto, MovimientoMaterialDto, MovimientoMaterialDto>, IMovimientoMaterialAppService
    {
        private readonly IRepository<MovimientosMateriales, int> _movimientoMaterialRepository;
        private readonly IRepository<Materiales, int> _materialRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        private readonly IContabilidadIntegracionService _contabilidadService;

        public MovimientoMaterialAppService(
            IRepository<MovimientosMateriales, int> movimientosMaterialesRepository,
            IRepository<Materiales, int> materialRepository,
            IAbpSession abpSession,
            IContabilidadIntegracionService contabilidadService,
            LogInManager logInManager) : base(movimientosMaterialesRepository)
        {
            _movimientoMaterialRepository = movimientosMaterialesRepository;
            _materialRepository = materialRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
            _contabilidadService = contabilidadService;
        }

        public override async Task<MovimientoMaterialDto> CreateAsync(MovimientoMaterialDto input)
        {
            CheckCreatePermission();
            var movimientoMaterial = ObjectMapper.Map<MovimientosMateriales>(input);
            var material = await _materialRepository.GetAsync(input.IDMaterial);

            movimientoMaterial.IDMaterial = input.IDMaterial;
            movimientoMaterial.Fecha = DateTime.Now;
            movimientoMaterial.Cantidad = input.Cantidad;
            movimientoMaterial.PrecioUnitario = input.PrecioUnitario;
            movimientoMaterial.Total = Math.Round(input.Cantidad * input.PrecioUnitario);
            movimientoMaterial.TipoMovimiento = input.TipoMovimiento;
            movimientoMaterial.IsActive = input.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(MovimientosMateriales), input.Id);
            }

            movimientoMaterial.TenantId = _abpSession.TenantId.Value;
            movimientoMaterial.CreatedAt = DateTime.Now;
            movimientoMaterial.UpdatedAt = DateTime.Now;

            var result = await _movimientoMaterialRepository.InsertAsync(movimientoMaterial);
            await _materialRepository.UpdateAsync(material);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        public async Task<bool> SumarInventario(int idMaterial, decimal aumento)
        {
            try
            {
                var material = await _materialRepository.GetAsync(idMaterial);

                if (!material.IsActive || material.TenantId != _abpSession.TenantId)
                {
                    throw new EntityNotFoundException(typeof(Materiales), idMaterial);
                }

                material.Stock += aumento;

                var movimiento = new MovimientosMateriales();
                movimiento.IDMaterial = idMaterial;
                movimiento.Fecha = DateTime.Now;
                movimiento.Cantidad = aumento;
                movimiento.PrecioUnitario = material.Precio;
                movimiento.Total = Math.Round(aumento * material.Precio);
                movimiento.TipoMovimiento = "Entrada";
                movimiento.IsActive = true;
                movimiento.TenantId = _abpSession.TenantId.Value;
                movimiento.CreatedAt = DateTime.Now;
                movimiento.UpdatedAt = DateTime.Now;

                var movimientoId = await _movimientoMaterialRepository.InsertAndGetIdAsync(movimiento);
                await _materialRepository.UpdateAsync(material);

                await CurrentUnitOfWork.SaveChangesAsync();

                // Generar asiento contable para la compra de inventario
                try
                {
                    await _contabilidadService.ContabilizarCompraInventarioAsync(
                        movimientoId,
                        material.Nombre ?? material.Codigo ?? $"Material-{idMaterial}",
                        movimiento.Total,
                        null,
                        null,
                        false);
                }
                catch
                {
                    // No se interrumpe el flujo principal
                }

                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> RestarInventario(int idMaterial, decimal disminucion)
        {
            try
            {
                var material = await _materialRepository.GetAsync(idMaterial);

                if (!material.IsActive || material.TenantId != _abpSession.TenantId)
                {
                    throw new EntityNotFoundException(typeof(Materiales), idMaterial);
                }

                material.Stock -= disminucion;

                var movimiento = new MovimientosMateriales();
                movimiento.IDMaterial = idMaterial;
                movimiento.Fecha = DateTime.Now;
                movimiento.Cantidad = disminucion;
                movimiento.PrecioUnitario = material.Precio;
                movimiento.Total = Math.Round(disminucion * material.Precio);
                movimiento.TipoMovimiento = "Salida";
                movimiento.IsActive = true;
                movimiento.TenantId = _abpSession.TenantId.Value;
                movimiento.CreatedAt = DateTime.Now;
                movimiento.UpdatedAt = DateTime.Now;

                var movimientoId = await _movimientoMaterialRepository.InsertAndGetIdAsync(movimiento);
                await _materialRepository.UpdateAsync(material);

                await CurrentUnitOfWork.SaveChangesAsync();

                // Generar asiento contable para el consumo de inventario
                try
                {
                    await _contabilidadService.ContabilizarConsumoInventarioAsync(
                        movimientoId,
                        material.Nombre ?? material.Codigo ?? $"Material-{idMaterial}",
                        movimiento.Total);
                }
                catch
                {
                    // No se interrumpe el flujo principal
                }

                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public override Task<PagedResultDto<MovimientoMaterialDto>> GetAllAsync(PagedMovimientoMaterialResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = (from movimiento in _movimientoMaterialRepository.GetAll()
                             join material in _materialRepository.GetAll() on movimiento.IDMaterial equals material.Id
                             where movimiento.TenantId == _abpSession.TenantId
                             select new MovimientosMateriales()
                             {
                                 Id = movimiento.Id,
                                 Fecha = movimiento.Fecha,
                                 Cantidad = movimiento.Cantidad,
                                 PrecioUnitario = movimiento.PrecioUnitario,
                                 Total = movimiento.Total,
                                 TipoMovimiento = movimiento.TipoMovimiento,
                                 IsActive = movimiento.IsActive,
                                 Material = material
                             }).WhereIf(!input.Keyword.IsNullOrWhiteSpace(),
                        x => (x.Material != null && x.Material.Descripcion != null &&
                              x.Material.Descripcion.ToLower().Contains(input.Keyword.ToLower())) ||
                             (x.Material != null
                              && x.Fecha.Date.ToString().Contains(input.Keyword)
                             ))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<MovimientosMateriales> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<MovimientoMaterialDto>(query.Count(), ObjectMapper.Map<List<MovimientoMaterialDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<MovimientoMaterialDto>(0, new List<MovimientoMaterialDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(MovimientoMaterialDto updateInput, MovimientosMateriales entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.IDMaterial = updateInput.IDMaterial;
            entity.Fecha = updateInput.Fecha;
            entity.Cantidad = updateInput.Cantidad;
            entity.PrecioUnitario = updateInput.PrecioUnitario;
            entity.Total = updateInput.Total;
            entity.TipoMovimiento = updateInput.TipoMovimiento;
            entity.IsActive = updateInput.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(MovimientosMateriales), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var movimientoMaterial = await _movimientoMaterialRepository.GetAsync(input.Id);
            var material = await _materialRepository.GetAsync(movimientoMaterial.IDMaterial);

            if (movimientoMaterial.TipoMovimiento.Equals("Entrada"))
            {
                material.Stock -= movimientoMaterial.Cantidad;
            }
            else
            {
                material.Stock += movimientoMaterial.Cantidad;
            }

            await _materialRepository.UpdateAsync(material);
            await _movimientoMaterialRepository.DeleteAsync(movimientoMaterial);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
