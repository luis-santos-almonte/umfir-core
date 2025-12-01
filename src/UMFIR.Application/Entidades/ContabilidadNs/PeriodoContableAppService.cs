using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.UI;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.ContabilidadNs.Dto;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Servicio de aplicación para gestión de períodos contables
    /// </summary>
    [AbpAuthorize(PermissionNames.Pages_Contabilidad)]
    public class PeriodoContableAppService : UMFIRAppServiceBase, IPeriodoContableAppService
    {
        private readonly IRepository<PeriodoContable> _periodoRepository;
        private readonly IRepository<AsientoContable> _asientoRepository;
        private readonly IMapper _mapper;

        public PeriodoContableAppService(
            IRepository<PeriodoContable> periodoRepository,
            IRepository<AsientoContable> asientoRepository,
            IMapper mapper)
        {
            _periodoRepository = periodoRepository;
            _asientoRepository = asientoRepository;
            _mapper = mapper;
        }

        public async Task<PeriodoContableDto> GetAsync(int id)
        {
            var periodo = await _periodoRepository.FirstOrDefaultAsync(id);

            if (periodo == null)
                throw new UserFriendlyException("Período contable no encontrado");

            var dto = _mapper.Map<PeriodoContableDto>(periodo);
            dto.EstadoNombre = GetEstadoNombre(periodo.Estado);
            dto.TotalAsientos = await _asientoRepository.CountAsync(a => a.PeriodoContableId == id);

            return dto;
        }

        public async Task<PeriodoContableDto> GetPeriodoActualAsync()
        {
            var periodo = await _periodoRepository.GetAll()
                .Where(p => p.IsActive && p.EsPeriodoActual)
                .FirstOrDefaultAsync();

            if (periodo == null)
            {
                // Si no hay período actual, buscar el más reciente abierto
                periodo = await _periodoRepository.GetAll()
                    .Where(p => p.IsActive && p.Estado == EstadoPeriodo.Abierto)
                    .OrderByDescending(p => p.Anio)
                    .ThenByDescending(p => p.Mes)
                    .FirstOrDefaultAsync();
            }

            if (periodo == null)
                throw new UserFriendlyException("No existe un período contable actual. Debe crear los períodos del año.");

            var dto = _mapper.Map<PeriodoContableDto>(periodo);
            dto.EstadoNombre = GetEstadoNombre(periodo.Estado);

            return dto;
        }

        public async Task<PagedResultDto<PeriodoContableDto>> GetAllAsync(PagedPeriodoContableRequestDto input)
        {
            var query = _periodoRepository.GetAll()
                .WhereIf(input.Anio.HasValue, p => p.Anio == input.Anio.Value)
                .WhereIf(input.Estado.HasValue, p => p.Estado == input.Estado.Value)
                .WhereIf(input.SoloActivos == true, p => p.IsActive);

            var totalCount = await query.CountAsync();

            var periodos = await query
                .OrderByDescending(p => p.Anio)
                .ThenByDescending(p => p.Mes)
                .PageBy(input)
                .ToListAsync();

            var dtos = new List<PeriodoContableDto>();
            foreach (var periodo in periodos)
            {
                var dto = _mapper.Map<PeriodoContableDto>(periodo);
                dto.EstadoNombre = GetEstadoNombre(periodo.Estado);
                dto.TotalAsientos = await _asientoRepository.CountAsync(a => a.PeriodoContableId == periodo.Id);
                dtos.Add(dto);
            }

            return new PagedResultDto<PeriodoContableDto>(totalCount, dtos);
        }

        public async Task<List<PeriodoContableSelectDto>> GetPeriodosParaSeleccionAsync(int? anio = null)
        {
            var periodos = await _periodoRepository.GetAll()
                .Where(p => p.IsActive)
                .WhereIf(anio.HasValue, p => p.Anio == anio.Value)
                .OrderByDescending(p => p.Anio)
                .ThenByDescending(p => p.Mes)
                .ToListAsync();

            return periodos.Select(p => new PeriodoContableSelectDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Anio = p.Anio,
                Mes = p.Mes,
                Estado = p.Estado,
                EsPeriodoActual = p.EsPeriodoActual
            }).ToList();
        }

        [AbpAuthorize(PermissionNames.Pages_Contabilidad_Periodos)]
        public async Task<PeriodoContableDto> CreateAsync(CreatePeriodoContableDto input)
        {
            // Validar que no exista el período
            var existe = await _periodoRepository.GetAll()
                .AnyAsync(p => p.Anio == input.Anio && p.Mes == input.Mes && p.IsActive);

            if (existe)
                throw new UserFriendlyException($"Ya existe un período para {input.Mes}/{input.Anio}");

            var periodo = new PeriodoContable
            {
                Anio = input.Anio,
                Mes = input.Mes,
                Nombre = GetNombrePeriodo(input.Anio, input.Mes),
                FechaInicio = new DateTime(input.Anio, input.Mes, 1),
                FechaFin = new DateTime(input.Anio, input.Mes, DateTime.DaysInMonth(input.Anio, input.Mes)),
                Estado = EstadoPeriodo.Abierto,
                IsActive = true,
                Observaciones = input.Observaciones,
                TenantId = AbpSession.TenantId
            };

            await _periodoRepository.InsertAsync(periodo);
            await CurrentUnitOfWork.SaveChangesAsync();

            var dto = _mapper.Map<PeriodoContableDto>(periodo);
            dto.EstadoNombre = GetEstadoNombre(periodo.Estado);

            return dto;
        }

        [AbpAuthorize(PermissionNames.Pages_Contabilidad_Periodos)]
        public async Task<List<PeriodoContableDto>> CrearPeriodosAnioAsync(int anio)
        {
            var periodosCreados = new List<PeriodoContableDto>();

            for (int mes = 1; mes <= 12; mes++)
            {
                var existe = await _periodoRepository.GetAll()
                    .AnyAsync(p => p.Anio == anio && p.Mes == mes && p.IsActive);

                if (!existe)
                {
                    var periodo = new PeriodoContable
                    {
                        Anio = anio,
                        Mes = mes,
                        Nombre = GetNombrePeriodo(anio, mes),
                        FechaInicio = new DateTime(anio, mes, 1),
                        FechaFin = new DateTime(anio, mes, DateTime.DaysInMonth(anio, mes)),
                        Estado = EstadoPeriodo.Abierto,
                        IsActive = true,
                        EsPeriodoActual = (mes == DateTime.Now.Month && anio == DateTime.Now.Year),
                        TenantId = AbpSession.TenantId
                    };

                    await _periodoRepository.InsertAsync(periodo);
                    await CurrentUnitOfWork.SaveChangesAsync();

                    var dto = _mapper.Map<PeriodoContableDto>(periodo);
                    dto.EstadoNombre = GetEstadoNombre(periodo.Estado);
                    periodosCreados.Add(dto);
                }
            }

            return periodosCreados;
        }

        [AbpAuthorize(PermissionNames.Pages_Contabilidad_Periodos)]
        public async Task<PeriodoContableDto> SetPeriodoActualAsync(int periodoId)
        {
            var periodo = await _periodoRepository.FirstOrDefaultAsync(periodoId);
            if (periodo == null)
                throw new UserFriendlyException("Período contable no encontrado");

            if (periodo.Estado == EstadoPeriodo.Cerrado)
                throw new UserFriendlyException("No se puede establecer como actual un período cerrado");

            // Quitar el flag de actual a todos los períodos
            var periodosActuales = await _periodoRepository.GetAll()
                .Where(p => p.EsPeriodoActual && p.Id != periodoId)
                .ToListAsync();

            foreach (var p in periodosActuales)
            {
                p.EsPeriodoActual = false;
                await _periodoRepository.UpdateAsync(p);
            }

            // Establecer el nuevo período como actual
            periodo.EsPeriodoActual = true;
            await _periodoRepository.UpdateAsync(periodo);
            await CurrentUnitOfWork.SaveChangesAsync();

            var dto = _mapper.Map<PeriodoContableDto>(periodo);
            dto.EstadoNombre = GetEstadoNombre(periodo.Estado);

            return dto;
        }

        [AbpAuthorize(PermissionNames.Pages_Contabilidad_Cierres)]
        public async Task<PeriodoContableDto> ReabrirPeriodoAsync(ReabrirPeriodoDto input)
        {
            var periodo = await _periodoRepository.FirstOrDefaultAsync(input.PeriodoId);
            if (periodo == null)
                throw new UserFriendlyException("Período contable no encontrado");

            if (periodo.Estado != EstadoPeriodo.Cerrado)
                throw new UserFriendlyException("Solo se pueden reabrir períodos cerrados");

            periodo.Estado = EstadoPeriodo.Reabierto;
            periodo.FechaReapertura = DateTime.Now;
            periodo.UsuarioReapertura = AbpSession.UserId.HasValue ?
                (await UserManager.GetUserByIdAsync(AbpSession.UserId.Value)).UserName : "Sistema";
            periodo.MotivoReapertura = input.MotivoReapertura;

            await _periodoRepository.UpdateAsync(periodo);
            await CurrentUnitOfWork.SaveChangesAsync();

            var dto = _mapper.Map<PeriodoContableDto>(periodo);
            dto.EstadoNombre = GetEstadoNombre(periodo.Estado);

            return dto;
        }

        public async Task<PeriodoContableDto> GetByAnioMesAsync(int anio, int mes)
        {
            var periodo = await _periodoRepository.GetAll()
                .Where(p => p.Anio == anio && p.Mes == mes && p.IsActive)
                .FirstOrDefaultAsync();

            if (periodo == null)
                return null;

            var dto = _mapper.Map<PeriodoContableDto>(periodo);
            dto.EstadoNombre = GetEstadoNombre(periodo.Estado);

            return dto;
        }

        public async Task<bool> PermiteMovimientosAsync(int periodoId)
        {
            var periodo = await _periodoRepository.FirstOrDefaultAsync(periodoId);
            if (periodo == null)
                return false;

            return periodo.Estado == EstadoPeriodo.Abierto || periodo.Estado == EstadoPeriodo.Reabierto;
        }

        #region Métodos Privados

        private string GetNombrePeriodo(int anio, int mes)
        {
            var cultura = new CultureInfo("es-DO");
            var fecha = new DateTime(anio, mes, 1);
            return cultura.TextInfo.ToTitleCase(fecha.ToString("MMMM yyyy", cultura));
        }

        private string GetEstadoNombre(EstadoPeriodo estado)
        {
            return estado switch
            {
                EstadoPeriodo.Abierto => "Abierto",
                EstadoPeriodo.EnCierre => "En Cierre",
                EstadoPeriodo.Cerrado => "Cerrado",
                EstadoPeriodo.Reabierto => "Reabierto",
                _ => "Desconocido"
            };
        }

        #endregion
    }
}
