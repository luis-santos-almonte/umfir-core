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
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.ActivoFijo;
using UMFIR.Entidades.GrupoActivo;
using UMFIR.Entidades.MovimientoActivo.Dto;

namespace UMFIR.Entidades.MovimientoActivo
{
    [AbpAuthorize]
    //[AbpAuthorize(PermissionNames.Pages_MovimientosActivos)]
    public class MovimientoActivoAppService : AsyncCrudAppService<MovimientosActivos, MovimientoActivoDto, int, PagedMovimientoActivoResultRequestDto, MovimientoActivoDto, MovimientoActivoDto>, IMovimientoActivoAppService
    {
        private readonly IRepository<MovimientosActivos, int> _movimientoActivoRepository;
        private readonly IRepository<ActivosFijos, int> _activoRepository;
        private readonly IRepository<GruposActivos, int> _grupoActivoRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public MovimientoActivoAppService(
            IRepository<MovimientosActivos, int> movimientosActivosRepository,
            IRepository<ActivosFijos, int> activoRepository,
            IRepository<GruposActivos, int> grupoActivoRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(movimientosActivosRepository)
        {
            _movimientoActivoRepository = movimientosActivosRepository;
            _activoRepository = activoRepository;
            _grupoActivoRepository = grupoActivoRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<MovimientoActivoDto> CreateAsync(MovimientoActivoDto input)
        {
            CheckCreatePermission();
            var movimientoActivo = ObjectMapper.Map<MovimientosActivos>(input);
            var activo = await _activoRepository.GetAsync(input.IDActivo);
            var grupoActivo = await _grupoActivoRepository.GetAsync(activo.IDGrupo);
            DateTime fechaIngreso = activo.FechaIngreso;

            movimientoActivo.IDActivo = input.IDActivo;
            movimientoActivo.Fecha = DateTime.Now;
            movimientoActivo.CurrentYear = (DateTime.Now.Year - fechaIngreso.Year);
            movimientoActivo.MontoDepreciado = Math.Round(activo.Total * (grupoActivo.PorcentajeDepreciacion / 100));
            movimientoActivo.IsActive = input.IsActive;

            activo.MontoDepreciadoAcumulado += movimientoActivo.MontoDepreciado;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(MovimientosActivos), input.Id);
            }

            movimientoActivo.TenantId = _abpSession.TenantId.Value;
            movimientoActivo.CreatedAt = DateTime.Now;
            movimientoActivo.UpdatedAt = DateTime.Now;

            var result = await _movimientoActivoRepository.InsertAsync(movimientoActivo);
            await _activoRepository.UpdateAsync(activo);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        //public override async Task<MovimientoActivoDto> UpdateAsync(MovimientoActivoDto input)
        //{
        //    CheckUpdatePermission();
        //    var MovimientoActivo = await _movimientoActivoRepository.GetAsync(input.Id);
        //    MapToEntity(input, MovimientoActivo);

        //    await CurrentUnitOfWork.SaveChangesAsync();
        //    return MapToEntityDto(MovimientoActivo);
        //}

        public async Task<bool> GenerarDepreciacion()
        {
            CheckCreatePermission();

            try
            {
                List<ActivosFijos> activos = (from activoFijo in _activoRepository.GetAll()
                                              join grupoActivo in _grupoActivoRepository.GetAll() on activoFijo.IDGrupo equals grupoActivo.Id
                                              where activoFijo.TenantId == _abpSession.TenantId
                                              where activoFijo.IsActive && grupoActivo.IsActive
                                              select new ActivosFijos
                                              {
                                                  Id = activoFijo.Id,
                                                  Descripcion = activoFijo.Descripcion,
                                                  IDGrupo = activoFijo.IDGrupo,
                                                  Precio = activoFijo.Precio,
                                                  Cantidad = activoFijo.Cantidad,
                                                  Total = activoFijo.Total,
                                                  MontoDepreciadoAcumulado = activoFijo.MontoDepreciadoAcumulado,
                                                  FechaIngreso = activoFijo.FechaIngreso,
                                                  TenantId = activoFijo.TenantId,
                                                  IsActive = activoFijo.IsActive,
                                                  CreatedAt = activoFijo.CreatedAt,
                                                  UpdatedAt = activoFijo.UpdatedAt,
                                                  GruposActivos = grupoActivo
                                              })
                    .Where(x => x.MontoDepreciadoAcumulado < (x.Cantidad * x.Precio))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                foreach (var activo in activos)
                {
                    var movimiento = new MovimientosActivos();
                    movimiento.IDActivo = activo.Id;
                    movimiento.Fecha = DateTime.Now;
                    movimiento.MontoDepreciado = ((activo.GruposActivos.PorcentajeDepreciacion / 100) *
                                                  (activo.Cantidad * activo.Precio));
                    movimiento.CurrentYear = DateOnly.FromDateTime(DateTime.Now).Year - activo.FechaIngreso.Year;
                    movimiento.IsActive = true;
                    movimiento.TenantId = _abpSession.TenantId.Value;
                    movimiento.CreatedAt = DateTime.Now;
                    movimiento.UpdatedAt = DateTime.Now;
                    //movimiento.IDUsuario = _abpSession.UserId.Value;

                    activo.MontoDepreciadoAcumulado += movimiento.MontoDepreciado;

                    await _movimientoActivoRepository.InsertAsync(movimiento);
                    await _activoRepository.UpdateAsync(activo);

                }

                await CurrentUnitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        public override Task<PagedResultDto<MovimientoActivoDto>> GetAllAsync(PagedMovimientoActivoResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = (from movimiento in _movimientoActivoRepository.GetAll()
                             join activo in _activoRepository.GetAll() on movimiento.IDActivo equals activo.Id
                             where movimiento.TenantId == _abpSession.TenantId
                             select new MovimientoActivoDto()
                             {
                                 Id = movimiento.Id,
                                 Fecha = movimiento.Fecha,
                                 MontoDepreciado = movimiento.MontoDepreciado,
                                 CurrentYear = movimiento.CurrentYear,
                                 IsActive = movimiento.IsActive,
                                 Activo = activo
                             }).WhereIf(!input.Keyword.IsNullOrWhiteSpace(),
                        x => (x.Activo != null && x.Activo.Descripcion != null &&
                              x.Activo.Descripcion.ToLower().Contains(input.Keyword.ToLower())) ||
                             (x.Activo != null && x.Activo.GruposActivos != null &&
                              x.Activo.GruposActivos.Nombre != null && x.Activo.GruposActivos.Nombre.ToLower()
                                  .Contains(input.Keyword.ToLower()))
                             && x.Fecha.Date.ToString().Contains(input.Keyword)
                    )
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<MovimientoActivoDto> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<MovimientoActivoDto>(query.Count(), ObjectMapper.Map<List<MovimientoActivoDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<MovimientoActivoDto>(0, new List<MovimientoActivoDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(MovimientoActivoDto updateInput, MovimientosActivos entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.IDActivo = updateInput.IDActivo;
            entity.Fecha = updateInput.Fecha;
            entity.MontoDepreciado = updateInput.MontoDepreciado;
            entity.CurrentYear = updateInput.CurrentYear;
            entity.IsActive = updateInput.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(MovimientosActivos), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var movimientoActivo = await _movimientoActivoRepository.GetAsync(input.Id);
            await _movimientoActivoRepository.DeleteAsync(movimientoActivo);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
