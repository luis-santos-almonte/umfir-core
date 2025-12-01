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
    /// Servicio de aplicación para gestión de cierres contables
    /// </summary>
    [AbpAuthorize(PermissionNames.Pages_Contabilidad_Cierres)]
    public class CierreContableAppService : UMFIRAppServiceBase, ICierreContableAppService
    {
        private readonly IRepository<CierreContable> _cierreRepository;
        private readonly IRepository<PeriodoContable> _periodoRepository;
        private readonly IRepository<AsientoContable> _asientoRepository;
        private readonly IRepository<DetalleAsiento> _detalleRepository;
        private readonly IRepository<CuentaContable> _cuentaRepository;
        private readonly IRepository<SaldoCuenta> _saldoRepository;
        private readonly IMapper _mapper;

        public CierreContableAppService(
            IRepository<CierreContable> cierreRepository,
            IRepository<PeriodoContable> periodoRepository,
            IRepository<AsientoContable> asientoRepository,
            IRepository<DetalleAsiento> detalleRepository,
            IRepository<CuentaContable> cuentaRepository,
            IRepository<SaldoCuenta> saldoRepository,
            IMapper mapper)
        {
            _cierreRepository = cierreRepository;
            _periodoRepository = periodoRepository;
            _asientoRepository = asientoRepository;
            _detalleRepository = detalleRepository;
            _cuentaRepository = cuentaRepository;
            _saldoRepository = saldoRepository;
            _mapper = mapper;
        }

        public async Task<CierreContableDto> GetAsync(int id)
        {
            var cierre = await _cierreRepository.GetAll()
                .Include(c => c.PeriodoContable)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cierre == null)
                throw new UserFriendlyException("Cierre contable no encontrado");

            return MapCierreToDto(cierre);
        }

        public async Task<PagedResultDto<CierreContableDto>> GetAllAsync(PagedCierreContableRequestDto input)
        {
            var query = _cierreRepository.GetAll()
                .Include(c => c.PeriodoContable)
                .WhereIf(input.Anio.HasValue, c => c.PeriodoContable.Anio == input.Anio.Value)
                .WhereIf(input.TipoCierre.HasValue, c => c.TipoCierre == input.TipoCierre.Value)
                .WhereIf(input.Estado.HasValue, c => c.Estado == input.Estado.Value);

            var totalCount = await query.CountAsync();

            var cierres = await query
                .OrderByDescending(c => c.FechaCierre)
                .PageBy(input)
                .ToListAsync();

            var dtos = cierres.Select(MapCierreToDto).ToList();

            return new PagedResultDto<CierreContableDto>(totalCount, dtos);
        }

        public async Task<ValidacionCierreResultDto> ValidarCierreMensualAsync(int periodoContableId)
        {
            var periodo = await _periodoRepository.FirstOrDefaultAsync(periodoContableId);
            if (periodo == null)
                throw new UserFriendlyException("Período contable no encontrado");

            var resultado = new ValidacionCierreResultDto { PuedeCerrar = true };

            // Validar que el período esté abierto o reabierto
            if (periodo.Estado == EstadoPeriodo.Cerrado)
            {
                resultado.PuedeCerrar = false;
                resultado.Mensaje = "El período ya está cerrado";
                return resultado;
            }

            if (periodo.Estado == EstadoPeriodo.EnCierre)
            {
                resultado.PuedeCerrar = false;
                resultado.Mensaje = "El período está en proceso de cierre";
                return resultado;
            }

            // Validar asientos en borrador
            resultado.AsientosBorrador = await _asientoRepository.CountAsync(
                a => a.PeriodoContableId == periodoContableId && a.Estado == EstadoAsiento.Borrador);

            if (resultado.AsientosBorrador > 0)
            {
                resultado.PuedeCerrar = false;
                resultado.Mensaje = $"Existen {resultado.AsientosBorrador} asientos en borrador que deben ser contabilizados o eliminados";
                return resultado;
            }

            // Validar asientos pendientes de aprobar
            resultado.AsientosPendientes = await _asientoRepository.CountAsync(
                a => a.PeriodoContableId == periodoContableId && a.Estado == EstadoAsiento.Contabilizado);

            // Validar asientos descuadrados
            var asientos = await _asientoRepository.GetAll()
                .Where(a => a.PeriodoContableId == periodoContableId && a.Estado != EstadoAsiento.Anulado)
                .ToListAsync();

            resultado.AsientosDescuadrados = asientos.Count(a => a.TotalDebito != a.TotalCredito);

            if (resultado.AsientosDescuadrados > 0)
            {
                resultado.PuedeCerrar = false;
                resultado.Mensaje = $"Existen {resultado.AsientosDescuadrados} asientos descuadrados";
                return resultado;
            }

            resultado.Mensaje = "El período puede ser cerrado";
            return resultado;
        }

        public async Task<CierreContableDto> EjecutarCierreMensualAsync(EjecutarCierreMensualDto input)
        {
            // Validar antes de cerrar
            var validacion = await ValidarCierreMensualAsync(input.PeriodoContableId);
            if (!validacion.PuedeCerrar)
                throw new UserFriendlyException(validacion.Mensaje);

            var periodo = await _periodoRepository.FirstOrDefaultAsync(input.PeriodoContableId);

            // Marcar período en cierre
            periodo.Estado = EstadoPeriodo.EnCierre;
            await _periodoRepository.UpdateAsync(periodo);
            await CurrentUnitOfWork.SaveChangesAsync();

            try
            {
                // Calcular saldos del período
                await CalcularSaldosPeriodoAsync(input.PeriodoContableId);

                // Obtener totales de resultados
                var totales = await CalcularTotalesResultadoAsync(input.PeriodoContableId);

                // Crear registro de cierre
                var cierre = new CierreContable
                {
                    PeriodoContableId = input.PeriodoContableId,
                    TipoCierre = TipoCierre.Mensual,
                    FechaCierre = DateTime.Now,
                    UsuarioCierre = AbpSession.UserId.HasValue ?
                        (await UserManager.GetUserByIdAsync(AbpSession.UserId.Value)).UserName : "Sistema",
                    Estado = EstadoCierre.Completado,
                    TotalAsientosProcesados = await _asientoRepository.CountAsync(
                        a => a.PeriodoContableId == input.PeriodoContableId && a.Estado != EstadoAsiento.Anulado),
                    TotalCuentasProcesadas = await _saldoRepository.CountAsync(s => s.PeriodoContableId == input.PeriodoContableId),
                    TotalIngresos = totales.TotalIngresos,
                    TotalGastos = totales.TotalGastos,
                    TotalCostos = totales.TotalCostos,
                    ResultadoEjercicio = totales.TotalIngresos - totales.TotalGastos - totales.TotalCostos,
                    Observaciones = input.Observaciones,
                    IsActive = true,
                    TenantId = AbpSession.TenantId
                };

                await _cierreRepository.InsertAsync(cierre);

                // Cerrar el período
                periodo.Estado = EstadoPeriodo.Cerrado;
                periodo.FechaCierre = DateTime.Now;
                periodo.UsuarioCierre = cierre.UsuarioCierre;
                periodo.EsPeriodoActual = false;
                await _periodoRepository.UpdateAsync(periodo);

                // Establecer el siguiente período como actual si existe
                var siguientePeriodo = await _periodoRepository.GetAll()
                    .Where(p => p.IsActive && p.Estado == EstadoPeriodo.Abierto)
                    .Where(p => (p.Anio == periodo.Anio && p.Mes > periodo.Mes) ||
                                (p.Anio > periodo.Anio))
                    .OrderBy(p => p.Anio)
                    .ThenBy(p => p.Mes)
                    .FirstOrDefaultAsync();

                if (siguientePeriodo != null)
                {
                    siguientePeriodo.EsPeriodoActual = true;
                    await _periodoRepository.UpdateAsync(siguientePeriodo);
                }

                await CurrentUnitOfWork.SaveChangesAsync();

                return MapCierreToDto(cierre);
            }
            catch (Exception ex)
            {
                // Revertir estado del período en caso de error
                periodo.Estado = EstadoPeriodo.Abierto;
                await _periodoRepository.UpdateAsync(periodo);
                await CurrentUnitOfWork.SaveChangesAsync();

                throw new UserFriendlyException($"Error al ejecutar el cierre: {ex.Message}");
            }
        }

        public async Task<ValidacionCierreResultDto> ValidarCierreAnualAsync(int anio)
        {
            var resultado = new ValidacionCierreResultDto { PuedeCerrar = true };

            // Validar que todos los períodos del año estén cerrados
            var periodosAnio = await _periodoRepository.GetAll()
                .Where(p => p.Anio == anio && p.IsActive)
                .ToListAsync();

            if (periodosAnio.Count < 12)
            {
                resultado.PuedeCerrar = false;
                resultado.Mensaje = $"No existen todos los períodos del año {anio}. Se requieren 12 períodos.";
                return resultado;
            }

            var periodosNoCerrados = periodosAnio.Count(p => p.Estado != EstadoPeriodo.Cerrado);
            if (periodosNoCerrados > 0)
            {
                resultado.PuedeCerrar = false;
                resultado.Mensaje = $"Existen {periodosNoCerrados} períodos sin cerrar. Debe cerrar todos los períodos antes del cierre anual.";
                return resultado;
            }

            resultado.Mensaje = "El año puede ser cerrado";
            return resultado;
        }

        public async Task<CierreContableDto> EjecutarCierreAnualAsync(EjecutarCierreAnualDto input)
        {
            // Validar antes de cerrar
            var validacion = await ValidarCierreAnualAsync(input.Anio);
            if (!validacion.PuedeCerrar)
                throw new UserFriendlyException(validacion.Mensaje);

            // Obtener el último período del año para asociar el cierre
            var ultimoPeriodo = await _periodoRepository.GetAll()
                .Where(p => p.Anio == input.Anio && p.Mes == 12 && p.IsActive)
                .FirstOrDefaultAsync();

            if (ultimoPeriodo == null)
                throw new UserFriendlyException("No se encontró el período de diciembre del año");

            // Calcular totales anuales
            var totalesAnuales = await CalcularTotalesAnualesAsync(input.Anio);

            // Crear asiento de cierre (trasladar resultados a patrimonio)
            var asientoCierre = await CrearAsientoCierreAnualAsync(input.Anio, totalesAnuales, ultimoPeriodo.Id);

            // Crear registro de cierre
            var cierre = new CierreContable
            {
                PeriodoContableId = ultimoPeriodo.Id,
                TipoCierre = TipoCierre.Anual,
                FechaCierre = DateTime.Now,
                UsuarioCierre = AbpSession.UserId.HasValue ?
                    (await UserManager.GetUserByIdAsync(AbpSession.UserId.Value)).UserName : "Sistema",
                Estado = EstadoCierre.Completado,
                TotalAsientosProcesados = await _asientoRepository.CountAsync(
                    a => a.PeriodoContable.Anio == input.Anio && a.Estado != EstadoAsiento.Anulado),
                TotalCuentasProcesadas = await _cuentaRepository.CountAsync(c => c.IsActive),
                TotalIngresos = totalesAnuales.TotalIngresos,
                TotalGastos = totalesAnuales.TotalGastos,
                TotalCostos = totalesAnuales.TotalCostos,
                ResultadoEjercicio = totalesAnuales.TotalIngresos - totalesAnuales.TotalGastos - totalesAnuales.TotalCostos,
                AsientoCierreId = asientoCierre?.Id,
                Observaciones = input.Observaciones,
                IsActive = true,
                TenantId = AbpSession.TenantId
            };

            await _cierreRepository.InsertAsync(cierre);

            // Generar asiento de apertura del nuevo año si se solicitó
            if (input.GenerarAperturaAnioSiguiente)
            {
                var asientoApertura = await GenerarAsientoAperturaAsync(input.Anio + 1);
                if (asientoApertura != null)
                {
                    cierre.AsientoAperturaId = asientoApertura.Id;
                    await _cierreRepository.UpdateAsync(cierre);
                }
            }

            await CurrentUnitOfWork.SaveChangesAsync();

            return MapCierreToDto(cierre);
        }

        public async Task<CierreContableDto> RevertirCierreAsync(RevertirCierreDto input)
        {
            var cierre = await _cierreRepository.GetAll()
                .Include(c => c.PeriodoContable)
                .FirstOrDefaultAsync(c => c.Id == input.CierreId);

            if (cierre == null)
                throw new UserFriendlyException("Cierre contable no encontrado");

            if (cierre.FueRevertido)
                throw new UserFriendlyException("Este cierre ya fue revertido");

            // Anular asiento de cierre si existe
            if (cierre.AsientoCierreId.HasValue)
            {
                var asientoCierre = await _asientoRepository.FirstOrDefaultAsync(cierre.AsientoCierreId.Value);
                if (asientoCierre != null)
                {
                    asientoCierre.Estado = EstadoAsiento.Anulado;
                    asientoCierre.FechaAnulacion = DateTime.Now;
                    asientoCierre.MotivoAnulacion = $"Reversión de cierre: {input.MotivoReversion}";
                    await _asientoRepository.UpdateAsync(asientoCierre);
                }
            }

            // Anular asiento de apertura si existe
            if (cierre.AsientoAperturaId.HasValue)
            {
                var asientoApertura = await _asientoRepository.FirstOrDefaultAsync(cierre.AsientoAperturaId.Value);
                if (asientoApertura != null)
                {
                    asientoApertura.Estado = EstadoAsiento.Anulado;
                    asientoApertura.FechaAnulacion = DateTime.Now;
                    asientoApertura.MotivoAnulacion = $"Reversión de cierre: {input.MotivoReversion}";
                    await _asientoRepository.UpdateAsync(asientoApertura);
                }
            }

            // Reabrir el período
            var periodo = cierre.PeriodoContable;
            periodo.Estado = EstadoPeriodo.Reabierto;
            periodo.FechaReapertura = DateTime.Now;
            periodo.UsuarioReapertura = AbpSession.UserId.HasValue ?
                (await UserManager.GetUserByIdAsync(AbpSession.UserId.Value)).UserName : "Sistema";
            periodo.MotivoReapertura = input.MotivoReversion;
            await _periodoRepository.UpdateAsync(periodo);

            // Marcar cierre como revertido
            cierre.FueRevertido = true;
            cierre.FechaReversion = DateTime.Now;
            cierre.UsuarioReversion = periodo.UsuarioReapertura;
            cierre.MotivoReversion = input.MotivoReversion;
            cierre.Estado = EstadoCierre.Revertido;
            await _cierreRepository.UpdateAsync(cierre);

            await CurrentUnitOfWork.SaveChangesAsync();

            return MapCierreToDto(cierre);
        }

        public async Task CalcularSaldosPeriodoAsync(int periodoContableId)
        {
            var periodo = await _periodoRepository.FirstOrDefaultAsync(periodoContableId);
            if (periodo == null)
                throw new UserFriendlyException("Período contable no encontrado");

            // Obtener todas las cuentas que permiten movimiento
            var cuentas = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.PermiteMovimiento)
                .ToListAsync();

            foreach (var cuenta in cuentas)
            {
                // Obtener saldo anterior
                var saldoAnterior = await ObtenerSaldoAnteriorAsync(cuenta.Id, periodo.Anio, periodo.Mes);

                // Calcular movimientos del período
                var movimientos = await _detalleRepository.GetAll()
                    .Include(d => d.AsientoContable)
                    .Where(d => d.CuentaContableId == cuenta.Id &&
                                d.AsientoContable.PeriodoContableId == periodoContableId &&
                                d.AsientoContable.Estado != EstadoAsiento.Anulado)
                    .ToListAsync();

                var totalDebitos = movimientos.Sum(m => m.Debito);
                var totalCreditos = movimientos.Sum(m => m.Credito);

                // Buscar o crear saldo del período
                var saldo = await _saldoRepository.GetAll()
                    .FirstOrDefaultAsync(s => s.CuentaContableId == cuenta.Id && s.PeriodoContableId == periodoContableId);

                if (saldo == null)
                {
                    saldo = new SaldoCuenta
                    {
                        CuentaContableId = cuenta.Id,
                        PeriodoContableId = periodoContableId,
                        TenantId = AbpSession.TenantId
                    };
                    await _saldoRepository.InsertAsync(saldo);
                }

                saldo.SaldoInicial = saldoAnterior;
                saldo.Debitos = totalDebitos;
                saldo.Creditos = totalCreditos;
                // El SaldoFinal se calcula en la entidad según la naturaleza

                await _saldoRepository.UpdateAsync(saldo);
            }

            await CurrentUnitOfWork.SaveChangesAsync();
        }

        public async Task<AsientoContableDto> GenerarAsientoAperturaAsync(int anio)
        {
            // Obtener o crear el período de enero del nuevo año
            var periodoEnero = await _periodoRepository.GetAll()
                .FirstOrDefaultAsync(p => p.Anio == anio && p.Mes == 1 && p.IsActive);

            if (periodoEnero == null)
            {
                periodoEnero = new PeriodoContable
                {
                    Anio = anio,
                    Mes = 1,
                    Nombre = $"Enero {anio}",
                    FechaInicio = new DateTime(anio, 1, 1),
                    FechaFin = new DateTime(anio, 1, 31),
                    Estado = EstadoPeriodo.Abierto,
                    EsPeriodoActual = true,
                    IsActive = true,
                    TenantId = AbpSession.TenantId
                };
                await _periodoRepository.InsertAsync(periodoEnero);
                await CurrentUnitOfWork.SaveChangesAsync();
            }

            // Obtener saldos de cuentas de balance (activo, pasivo, patrimonio)
            var cuentasBalance = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.PermiteMovimiento &&
                           (c.TipoCuenta == TipoCuenta.Activo ||
                            c.TipoCuenta == TipoCuenta.Pasivo ||
                            c.TipoCuenta == TipoCuenta.Patrimonio))
                .ToListAsync();

            var detalles = new List<DetalleAsiento>();
            decimal totalDebitos = 0;
            decimal totalCreditos = 0;

            foreach (var cuenta in cuentasBalance)
            {
                var saldoFinal = await ObtenerSaldoFinalAnioAsync(cuenta.Id, anio - 1);
                if (saldoFinal == 0) continue;

                var detalle = new DetalleAsiento
                {
                    CuentaContableId = cuenta.Id,
                    Descripcion = $"Saldo inicial {anio}",
                    TenantId = AbpSession.TenantId
                };

                // Según la naturaleza de la cuenta
                if ((cuenta.Naturaleza == NaturalezaCuenta.Deudora && saldoFinal > 0) ||
                    (cuenta.Naturaleza == NaturalezaCuenta.Acreedora && saldoFinal < 0))
                {
                    detalle.Debito = Math.Abs(saldoFinal);
                    totalDebitos += detalle.Debito;
                }
                else
                {
                    detalle.Credito = Math.Abs(saldoFinal);
                    totalCreditos += detalle.Credito;
                }

                detalles.Add(detalle);
            }

            if (detalles.Count == 0)
                return null;

            // Crear asiento de apertura
            var numeroAsiento = await GenerarNumeroAsientoAsync(anio);

            var asiento = new AsientoContable
            {
                NumeroAsiento = numeroAsiento,
                FechaAsiento = new DateTime(anio, 1, 1),
                PeriodoContableId = periodoEnero.Id,
                TipoDocumento = TipoDocumentoContable.AsientoApertura,
                Concepto = $"Asiento de apertura del ejercicio {anio}",
                Estado = EstadoAsiento.Aprobado,
                FechaAprobacion = DateTime.Now,
                TotalDebito = totalDebitos,
                TotalCredito = totalCreditos,
                IsActive = true,
                TenantId = AbpSession.TenantId
            };

            await _asientoRepository.InsertAsync(asiento);
            await CurrentUnitOfWork.SaveChangesAsync();

            // Insertar detalles
            foreach (var detalle in detalles)
            {
                detalle.AsientoContableId = asiento.Id;
                await _detalleRepository.InsertAsync(detalle);
            }

            await CurrentUnitOfWork.SaveChangesAsync();

            return _mapper.Map<AsientoContableDto>(asiento);
        }

        #region Métodos Privados

        private CierreContableDto MapCierreToDto(CierreContable cierre)
        {
            var dto = _mapper.Map<CierreContableDto>(cierre);
            dto.PeriodoNombre = cierre.PeriodoContable?.Nombre;
            dto.TipoCierreNombre = cierre.TipoCierre switch
            {
                TipoCierre.Mensual => "Mensual",
                TipoCierre.Anual => "Anual",
                TipoCierre.Especial => "Especial",
                _ => "Desconocido"
            };
            dto.EstadoNombre = cierre.Estado switch
            {
                EstadoCierre.Pendiente => "Pendiente",
                EstadoCierre.EnProceso => "En Proceso",
                EstadoCierre.Completado => "Completado",
                EstadoCierre.Error => "Error",
                EstadoCierre.Revertido => "Revertido",
                _ => "Desconocido"
            };
            return dto;
        }

        private async Task<decimal> ObtenerSaldoAnteriorAsync(int cuentaId, int anio, int mes)
        {
            int anioAnterior = mes == 1 ? anio - 1 : anio;
            int mesAnterior = mes == 1 ? 12 : mes - 1;

            var periodoAnterior = await _periodoRepository.GetAll()
                .FirstOrDefaultAsync(p => p.Anio == anioAnterior && p.Mes == mesAnterior && p.IsActive);

            if (periodoAnterior == null)
                return 0;

            var saldo = await _saldoRepository.GetAll()
                .FirstOrDefaultAsync(s => s.CuentaContableId == cuentaId && s.PeriodoContableId == periodoAnterior.Id);

            return saldo?.CalcularSaldoFinal() ?? 0;
        }

        private async Task<decimal> ObtenerSaldoFinalAnioAsync(int cuentaId, int anio)
        {
            var periodoDiciembre = await _periodoRepository.GetAll()
                .FirstOrDefaultAsync(p => p.Anio == anio && p.Mes == 12 && p.IsActive);

            if (periodoDiciembre == null)
                return 0;

            var saldo = await _saldoRepository.GetAll()
                .FirstOrDefaultAsync(s => s.CuentaContableId == cuentaId && s.PeriodoContableId == periodoDiciembre.Id);

            return saldo?.CalcularSaldoFinal() ?? 0;
        }

        private async Task<(decimal TotalIngresos, decimal TotalGastos, decimal TotalCostos)> CalcularTotalesResultadoAsync(int periodoContableId)
        {
            var cuentasIngresos = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.TipoCuenta == TipoCuenta.Ingreso)
                .Select(c => c.Id)
                .ToListAsync();

            var cuentasGastos = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.TipoCuenta == TipoCuenta.Gasto)
                .Select(c => c.Id)
                .ToListAsync();

            var cuentasCostos = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.TipoCuenta == TipoCuenta.Costo)
                .Select(c => c.Id)
                .ToListAsync();

            var detalles = await _detalleRepository.GetAll()
                .Include(d => d.AsientoContable)
                .Where(d => d.AsientoContable.PeriodoContableId == periodoContableId &&
                           d.AsientoContable.Estado != EstadoAsiento.Anulado)
                .ToListAsync();

            var totalIngresos = detalles
                .Where(d => cuentasIngresos.Contains(d.CuentaContableId))
                .Sum(d => d.Credito - d.Debito);

            var totalGastos = detalles
                .Where(d => cuentasGastos.Contains(d.CuentaContableId))
                .Sum(d => d.Debito - d.Credito);

            var totalCostos = detalles
                .Where(d => cuentasCostos.Contains(d.CuentaContableId))
                .Sum(d => d.Debito - d.Credito);

            return (totalIngresos, totalGastos, totalCostos);
        }

        private async Task<(decimal TotalIngresos, decimal TotalGastos, decimal TotalCostos)> CalcularTotalesAnualesAsync(int anio)
        {
            decimal totalIngresos = 0, totalGastos = 0, totalCostos = 0;

            var periodosAnio = await _periodoRepository.GetAll()
                .Where(p => p.Anio == anio && p.IsActive)
                .ToListAsync();

            foreach (var periodo in periodosAnio)
            {
                var totales = await CalcularTotalesResultadoAsync(periodo.Id);
                totalIngresos += totales.TotalIngresos;
                totalGastos += totales.TotalGastos;
                totalCostos += totales.TotalCostos;
            }

            return (totalIngresos, totalGastos, totalCostos);
        }

        private async Task<AsientoContable> CrearAsientoCierreAnualAsync(
            int anio,
            (decimal TotalIngresos, decimal TotalGastos, decimal TotalCostos) totales,
            int periodoId)
        {
            var resultadoEjercicio = totales.TotalIngresos - totales.TotalGastos - totales.TotalCostos;
            if (resultadoEjercicio == 0)
                return null;

            // Obtener cuentas necesarias
            var cuentaResultado = await _cuentaRepository.GetAll()
                .FirstOrDefaultAsync(c => c.Codigo == "3.3.01" && c.IsActive); // Resultado del ejercicio

            if (cuentaResultado == null)
                throw new UserFriendlyException("No se encontró la cuenta de Resultado del Ejercicio (3.3.01)");

            // Obtener cuentas de ingresos, gastos y costos para cerrar
            var cuentasIngreso = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.TipoCuenta == TipoCuenta.Ingreso && c.PermiteMovimiento)
                .ToListAsync();

            var cuentasGasto = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.TipoCuenta == TipoCuenta.Gasto && c.PermiteMovimiento)
                .ToListAsync();

            var cuentasCosto = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.TipoCuenta == TipoCuenta.Costo && c.PermiteMovimiento)
                .ToListAsync();

            var numeroAsiento = await GenerarNumeroAsientoAsync(anio);

            var asiento = new AsientoContable
            {
                NumeroAsiento = numeroAsiento,
                FechaAsiento = new DateTime(anio, 12, 31),
                PeriodoContableId = periodoId,
                TipoDocumento = TipoDocumentoContable.AsientoCierre,
                Concepto = $"Cierre del ejercicio {anio}",
                Estado = EstadoAsiento.Aprobado,
                FechaAprobacion = DateTime.Now,
                IsActive = true,
                TenantId = AbpSession.TenantId
            };

            await _asientoRepository.InsertAsync(asiento);
            await CurrentUnitOfWork.SaveChangesAsync();

            decimal totalDebitos = 0;
            decimal totalCreditos = 0;

            // Cerrar cuentas de ingreso (debitar)
            foreach (var cuenta in cuentasIngreso)
            {
                var saldo = await ObtenerSaldoFinalAnioAsync(cuenta.Id, anio);
                if (saldo == 0) continue;

                var detalle = new DetalleAsiento
                {
                    AsientoContableId = asiento.Id,
                    CuentaContableId = cuenta.Id,
                    Descripcion = $"Cierre cuenta de ingreso",
                    Debito = Math.Abs(saldo),
                    Credito = 0,
                    TenantId = AbpSession.TenantId
                };
                totalDebitos += detalle.Debito;
                await _detalleRepository.InsertAsync(detalle);
            }

            // Cerrar cuentas de gasto (acreditar)
            foreach (var cuenta in cuentasGasto)
            {
                var saldo = await ObtenerSaldoFinalAnioAsync(cuenta.Id, anio);
                if (saldo == 0) continue;

                var detalle = new DetalleAsiento
                {
                    AsientoContableId = asiento.Id,
                    CuentaContableId = cuenta.Id,
                    Descripcion = $"Cierre cuenta de gasto",
                    Debito = 0,
                    Credito = Math.Abs(saldo),
                    TenantId = AbpSession.TenantId
                };
                totalCreditos += detalle.Credito;
                await _detalleRepository.InsertAsync(detalle);
            }

            // Cerrar cuentas de costo (acreditar)
            foreach (var cuenta in cuentasCosto)
            {
                var saldo = await ObtenerSaldoFinalAnioAsync(cuenta.Id, anio);
                if (saldo == 0) continue;

                var detalle = new DetalleAsiento
                {
                    AsientoContableId = asiento.Id,
                    CuentaContableId = cuenta.Id,
                    Descripcion = $"Cierre cuenta de costo",
                    Debito = 0,
                    Credito = Math.Abs(saldo),
                    TenantId = AbpSession.TenantId
                };
                totalCreditos += detalle.Credito;
                await _detalleRepository.InsertAsync(detalle);
            }

            // Registrar resultado en cuenta de patrimonio
            var detalleResultado = new DetalleAsiento
            {
                AsientoContableId = asiento.Id,
                CuentaContableId = cuentaResultado.Id,
                Descripcion = resultadoEjercicio > 0 ? "Utilidad del ejercicio" : "Pérdida del ejercicio",
                Debito = resultadoEjercicio < 0 ? Math.Abs(resultadoEjercicio) : 0,
                Credito = resultadoEjercicio > 0 ? resultadoEjercicio : 0,
                TenantId = AbpSession.TenantId
            };

            if (resultadoEjercicio > 0)
                totalCreditos += detalleResultado.Credito;
            else
                totalDebitos += detalleResultado.Debito;

            await _detalleRepository.InsertAsync(detalleResultado);

            // Actualizar totales del asiento
            asiento.TotalDebito = totalDebitos;
            asiento.TotalCredito = totalCreditos;
            await _asientoRepository.UpdateAsync(asiento);

            await CurrentUnitOfWork.SaveChangesAsync();

            return asiento;
        }

        private async Task<string> GenerarNumeroAsientoAsync(int anio)
        {
            var ultimoNumero = await _asientoRepository.GetAll()
                .Where(a => a.NumeroAsiento.StartsWith($"AS-{anio}-"))
                .OrderByDescending(a => a.NumeroAsiento)
                .Select(a => a.NumeroAsiento)
                .FirstOrDefaultAsync();

            int siguiente = 1;
            if (!string.IsNullOrEmpty(ultimoNumero))
            {
                var partes = ultimoNumero.Split('-');
                if (partes.Length == 3 && int.TryParse(partes[2], out int numero))
                {
                    siguiente = numero + 1;
                }
            }

            return $"AS-{anio}-{siguiente:D5}";
        }

        #endregion
    }
}
