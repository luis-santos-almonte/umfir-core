using Abp.Authorization;
using Abp.Domain.Repositories;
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
    /// Servicio de aplicación para reportes contables
    /// </summary>
    [AbpAuthorize(PermissionNames.Pages_Contabilidad_Reportes)]
    public class ReporteContableAppService : UMFIRAppServiceBase, IReporteContableAppService
    {
        private readonly IRepository<AsientoContable> _asientoRepository;
        private readonly IRepository<DetalleAsiento> _detalleRepository;
        private readonly IRepository<CuentaContable> _cuentaRepository;
        private readonly IRepository<PeriodoContable> _periodoRepository;
        private readonly IRepository<SaldoCuenta> _saldoRepository;
        private readonly IMapper _mapper;

        public ReporteContableAppService(
            IRepository<AsientoContable> asientoRepository,
            IRepository<DetalleAsiento> detalleRepository,
            IRepository<CuentaContable> cuentaRepository,
            IRepository<PeriodoContable> periodoRepository,
            IRepository<SaldoCuenta> saldoRepository,
            IMapper mapper)
        {
            _asientoRepository = asientoRepository;
            _detalleRepository = detalleRepository;
            _cuentaRepository = cuentaRepository;
            _periodoRepository = periodoRepository;
            _saldoRepository = saldoRepository;
            _mapper = mapper;
        }

        #region Libro Diario

        public async Task<LibroDiarioDto> GetLibroDiarioAsync(LibroDiarioRequestDto input)
        {
            var query = _detalleRepository.GetAll()
                .Include(d => d.AsientoContable)
                .Include(d => d.CuentaContable)
                .Where(d => d.AsientoContable.FechaAsiento >= input.FechaDesde &&
                           d.AsientoContable.FechaAsiento <= input.FechaHasta);

            if (input.PeriodoContableId.HasValue)
                query = query.Where(d => d.AsientoContable.PeriodoContableId == input.PeriodoContableId.Value);

            if (!string.IsNullOrWhiteSpace(input.TipoDocumento))
                query = query.Where(d => d.AsientoContable.TipoDocumento == input.TipoDocumento);

            if (!string.IsNullOrWhiteSpace(input.OrigenModulo))
                query = query.Where(d => d.AsientoContable.OrigenModulo == input.OrigenModulo);

            if (!input.IncluirAnulados)
                query = query.Where(d => d.AsientoContable.Estado != EstadoAsiento.Anulado);

            var detalles = await query
                .OrderBy(d => d.AsientoContable.FechaAsiento)
                .ThenBy(d => d.AsientoContable.NumeroAsiento)
                .ThenBy(d => d.Id)
                .ToListAsync();

            var resultado = new LibroDiarioDto
            {
                FechaDesde = input.FechaDesde,
                FechaHasta = input.FechaHasta,
                TotalDebitos = detalles.Sum(d => d.Debito),
                TotalCreditos = detalles.Sum(d => d.Credito),
                TotalAsientos = detalles.Select(d => d.AsientoContableId).Distinct().Count()
            };

            foreach (var detalle in detalles)
            {
                resultado.Items.Add(new LibroDiarioItemDto
                {
                    AsientoId = detalle.AsientoContableId,
                    NumeroAsiento = detalle.AsientoContable.NumeroAsiento,
                    FechaAsiento = detalle.AsientoContable.FechaAsiento,
                    TipoDocumento = detalle.AsientoContable.TipoDocumento,
                    NumeroDocumento = detalle.AsientoContable.NumeroDocumento,
                    Concepto = detalle.AsientoContable.Concepto,
                    CuentaCodigo = detalle.CuentaContable.Codigo,
                    CuentaNombre = detalle.CuentaContable.Nombre,
                    Debito = detalle.Debito,
                    Credito = detalle.Credito,
                    Descripcion = detalle.Descripcion
                });
            }

            return resultado;
        }

        #endregion

        #region Libro Mayor

        public async Task<LibroMayorDto> GetLibroMayorAsync(LibroMayorRequestDto input)
        {
            var cuenta = await _cuentaRepository.FirstOrDefaultAsync(input.CuentaContableId);
            if (cuenta == null)
                throw new UserFriendlyException("Cuenta contable no encontrada");

            var resultado = new LibroMayorDto
            {
                CuentaId = cuenta.Id,
                CuentaCodigo = cuenta.Codigo,
                CuentaNombre = cuenta.Nombre,
                TipoCuenta = cuenta.TipoCuenta,
                Naturaleza = cuenta.Naturaleza,
                FechaDesde = input.FechaDesde,
                FechaHasta = input.FechaHasta
            };

            // Calcular saldo inicial
            resultado.SaldoInicial = await CalcularSaldoHastaFechaAsync(cuenta.Id, input.FechaDesde.AddDays(-1));

            // Obtener movimientos del período
            var query = _detalleRepository.GetAll()
                .Include(d => d.AsientoContable)
                .Where(d => d.CuentaContableId == input.CuentaContableId &&
                           d.AsientoContable.FechaAsiento >= input.FechaDesde &&
                           d.AsientoContable.FechaAsiento <= input.FechaHasta);

            if (input.PeriodoContableId.HasValue)
                query = query.Where(d => d.AsientoContable.PeriodoContableId == input.PeriodoContableId.Value);

            if (!input.IncluirAnulados)
                query = query.Where(d => d.AsientoContable.Estado != EstadoAsiento.Anulado);

            var detalles = await query
                .OrderBy(d => d.AsientoContable.FechaAsiento)
                .ThenBy(d => d.AsientoContable.NumeroAsiento)
                .ToListAsync();

            decimal saldoAcumulado = resultado.SaldoInicial;

            foreach (var detalle in detalles)
            {
                // Calcular saldo según naturaleza
                if (cuenta.Naturaleza == NaturalezaCuenta.Deudora)
                    saldoAcumulado = saldoAcumulado + detalle.Debito - detalle.Credito;
                else
                    saldoAcumulado = saldoAcumulado + detalle.Credito - detalle.Debito;

                resultado.Movimientos.Add(new LibroMayorItemDto
                {
                    DetalleId = detalle.Id,
                    AsientoId = detalle.AsientoContableId,
                    NumeroAsiento = detalle.AsientoContable.NumeroAsiento,
                    FechaAsiento = detalle.AsientoContable.FechaAsiento,
                    Concepto = detalle.AsientoContable.Concepto,
                    Descripcion = detalle.Descripcion,
                    Debito = detalle.Debito,
                    Credito = detalle.Credito,
                    SaldoAcumulado = saldoAcumulado,
                    DocumentoReferencia = detalle.AsientoContable.NumeroDocumento
                });
            }

            resultado.TotalDebitos = detalles.Sum(d => d.Debito);
            resultado.TotalCreditos = detalles.Sum(d => d.Credito);
            resultado.SaldoFinal = saldoAcumulado;

            return resultado;
        }

        #endregion

        #region Balance de Comprobación

        public async Task<BalanceComprobacionDto> GetBalanceComprobacionAsync(BalanceComprobacionRequestDto input)
        {
            var periodo = await _periodoRepository.FirstOrDefaultAsync(input.PeriodoContableId);
            if (periodo == null)
                throw new UserFriendlyException("Período contable no encontrado");

            var fechaCorte = input.FechaCorte ?? periodo.FechaFin;

            var resultado = new BalanceComprobacionDto
            {
                PeriodoNombre = periodo.Nombre,
                FechaCorte = fechaCorte
            };

            // Obtener cuentas según nivel de detalle
            var cuentasQuery = _cuentaRepository.GetAll()
                .Where(c => c.IsActive);

            if (input.NivelDetalle.HasValue)
                cuentasQuery = cuentasQuery.Where(c => c.Nivel <= input.NivelDetalle.Value);

            var cuentas = await cuentasQuery
                .OrderBy(c => c.Codigo)
                .ToListAsync();

            foreach (var cuenta in cuentas)
            {
                // Obtener saldo anterior (períodos anteriores del mismo año)
                var saldoAnterior = await ObtenerSaldoAcumuladoHastaAsync(cuenta.Id, periodo.Anio, periodo.Mes - 1);

                // Obtener movimientos del período
                var movimientos = await _detalleRepository.GetAll()
                    .Include(d => d.AsientoContable)
                    .Where(d => d.CuentaContableId == cuenta.Id &&
                               d.AsientoContable.PeriodoContableId == input.PeriodoContableId &&
                               d.AsientoContable.Estado != EstadoAsiento.Anulado &&
                               d.AsientoContable.FechaAsiento <= fechaCorte)
                    .ToListAsync();

                var totalDebitos = movimientos.Sum(m => m.Debito);
                var totalCreditos = movimientos.Sum(m => m.Credito);

                // Calcular saldo final según naturaleza
                decimal saldoFinal;
                if (cuenta.Naturaleza == NaturalezaCuenta.Deudora)
                    saldoFinal = saldoAnterior + totalDebitos - totalCreditos;
                else
                    saldoFinal = saldoAnterior + totalCreditos - totalDebitos;

                // Si no tiene movimientos y no se quieren mostrar cuentas sin movimiento
                if (!input.IncluirCuentasSinMovimiento && totalDebitos == 0 && totalCreditos == 0 && saldoAnterior == 0)
                    continue;

                var item = new BalanceComprobacionItemDto
                {
                    CuentaId = cuenta.Id,
                    Codigo = cuenta.Codigo,
                    Nombre = cuenta.Nombre,
                    TipoCuenta = cuenta.TipoCuenta,
                    Naturaleza = cuenta.Naturaleza,
                    Nivel = cuenta.Nivel,
                    SaldoAnterior = saldoAnterior,
                    Debitos = totalDebitos,
                    Creditos = totalCreditos,
                    SaldoDeudor = saldoFinal > 0 ? saldoFinal : 0,
                    SaldoAcreedor = saldoFinal < 0 ? Math.Abs(saldoFinal) : 0
                };

                resultado.Cuentas.Add(item);
                resultado.TotalMovimientosDebito += totalDebitos;
                resultado.TotalMovimientosCredito += totalCreditos;
                resultado.TotalSaldosDeudores += item.SaldoDeudor;
                resultado.TotalSaldosAcreedores += item.SaldoAcreedor;
            }

            resultado.EstaCuadrado = Math.Abs(resultado.TotalSaldosDeudores - resultado.TotalSaldosAcreedores) < 0.01m;

            return resultado;
        }

        #endregion

        #region Estado de Resultados

        public async Task<EstadoResultadosDto> GetEstadoResultadosAsync(EstadoResultadosRequestDto input)
        {
            DateTime fechaDesde, fechaHasta;

            if (input.PeriodoContableId.HasValue)
            {
                var periodo = await _periodoRepository.FirstOrDefaultAsync(input.PeriodoContableId.Value);
                if (periodo == null)
                    throw new UserFriendlyException("Período contable no encontrado");

                fechaDesde = periodo.FechaInicio;
                fechaHasta = periodo.FechaFin;
            }
            else if (input.FechaDesde.HasValue && input.FechaHasta.HasValue)
            {
                fechaDesde = input.FechaDesde.Value;
                fechaHasta = input.FechaHasta.Value;
            }
            else if (input.Anio.HasValue)
            {
                fechaDesde = new DateTime(input.Anio.Value, input.Mes ?? 1, 1);
                fechaHasta = input.Mes.HasValue
                    ? new DateTime(input.Anio.Value, input.Mes.Value, DateTime.DaysInMonth(input.Anio.Value, input.Mes.Value))
                    : new DateTime(input.Anio.Value, 12, 31);
            }
            else
            {
                throw new UserFriendlyException("Debe especificar un período, fechas o año para el reporte");
            }

            var resultado = new EstadoResultadosDto
            {
                FechaDesde = fechaDesde,
                FechaHasta = fechaHasta,
                Periodo = $"{fechaDesde:dd/MM/yyyy} - {fechaHasta:dd/MM/yyyy}"
            };

            // Obtener cuentas de ingresos operacionales (4.1.x)
            await CargarSeccionResultadosAsync(resultado.Ingresos, "4.1", fechaDesde, fechaHasta, true);
            resultado.TotalIngresos = resultado.Ingresos.Sum(i => i.Monto);

            // Obtener cuentas de costos (6.x)
            await CargarSeccionResultadosAsync(resultado.Costos, "6", fechaDesde, fechaHasta, false);
            resultado.TotalCostos = resultado.Costos.Sum(c => c.Monto);

            // Utilidad bruta
            resultado.UtilidadBruta = resultado.TotalIngresos - resultado.TotalCostos;

            // Gastos operacionales (5.1.x y 5.2.x)
            await CargarSeccionResultadosAsync(resultado.GastosOperacionales, "5.1", fechaDesde, fechaHasta, false);
            await CargarSeccionResultadosAsync(resultado.GastosOperacionales, "5.2", fechaDesde, fechaHasta, false);
            resultado.TotalGastosOperacionales = resultado.GastosOperacionales.Sum(g => g.Monto);

            // Utilidad operacional
            resultado.UtilidadOperacional = resultado.UtilidadBruta - resultado.TotalGastosOperacionales;

            // Otros ingresos (4.2.x)
            await CargarSeccionResultadosAsync(resultado.OtrosIngresos, "4.2", fechaDesde, fechaHasta, true);
            resultado.TotalOtrosIngresos = resultado.OtrosIngresos.Sum(i => i.Monto);

            // Otros gastos (5.3.x)
            await CargarSeccionResultadosAsync(resultado.OtrosGastos, "5.3", fechaDesde, fechaHasta, false);
            resultado.TotalOtrosGastos = resultado.OtrosGastos.Sum(g => g.Monto);

            // Utilidad antes de impuestos
            resultado.UtilidadAntesImpuestos = resultado.UtilidadOperacional + resultado.TotalOtrosIngresos - resultado.TotalOtrosGastos;

            // Impuesto sobre la renta (estimado 27% en RD)
            resultado.ImpuestoRenta = resultado.UtilidadAntesImpuestos > 0 ? resultado.UtilidadAntesImpuestos * 0.27m : 0;

            // Utilidad neta
            resultado.UtilidadNeta = resultado.UtilidadAntesImpuestos - resultado.ImpuestoRenta;

            return resultado;
        }

        #endregion

        #region Balance General

        public async Task<BalanceGeneralDto> GetBalanceGeneralAsync(BalanceGeneralRequestDto input)
        {
            DateTime fechaCorte;

            if (input.FechaCorte.HasValue)
            {
                fechaCorte = input.FechaCorte.Value;
            }
            else if (input.PeriodoContableId.HasValue)
            {
                var periodo = await _periodoRepository.FirstOrDefaultAsync(input.PeriodoContableId.Value);
                if (periodo == null)
                    throw new UserFriendlyException("Período contable no encontrado");
                fechaCorte = periodo.FechaFin;
            }
            else
            {
                fechaCorte = DateTime.Now;
            }

            var resultado = new BalanceGeneralDto
            {
                FechaCorte = fechaCorte,
                Periodo = $"Al {fechaCorte:dd/MM/yyyy}"
            };

            // Activo Corriente (1.1.x)
            await CargarSeccionBalanceAsync(resultado.ActivoCorriente, "1.1", fechaCorte);
            resultado.TotalActivoCorriente = resultado.ActivoCorriente.Sum(a => a.Saldo);

            // Activo No Corriente (1.2.x)
            await CargarSeccionBalanceAsync(resultado.ActivoNoCorriente, "1.2", fechaCorte);
            resultado.TotalActivoNoCorriente = resultado.ActivoNoCorriente.Sum(a => a.Saldo);

            resultado.TotalActivos = resultado.TotalActivoCorriente + resultado.TotalActivoNoCorriente;

            // Pasivo Corriente (2.1.x)
            await CargarSeccionBalanceAsync(resultado.PasivoCorriente, "2.1", fechaCorte);
            resultado.TotalPasivoCorriente = resultado.PasivoCorriente.Sum(p => Math.Abs(p.Saldo));

            // Pasivo No Corriente (2.2.x)
            await CargarSeccionBalanceAsync(resultado.PasivoNoCorriente, "2.2", fechaCorte);
            resultado.TotalPasivoNoCorriente = resultado.PasivoNoCorriente.Sum(p => Math.Abs(p.Saldo));

            resultado.TotalPasivos = resultado.TotalPasivoCorriente + resultado.TotalPasivoNoCorriente;

            // Patrimonio (3.x)
            await CargarSeccionBalanceAsync(resultado.Patrimonio, "3", fechaCorte);

            // Agregar resultado del período actual
            var resultadoPeriodo = await CalcularResultadoPeriodoAsync(fechaCorte);
            if (resultadoPeriodo != 0)
            {
                resultado.Patrimonio.Add(new BalanceGeneralSeccionDto
                {
                    CuentaId = 0,
                    Codigo = "3.3.01",
                    Nombre = "Resultado del Ejercicio",
                    Saldo = resultadoPeriodo,
                    Nivel = 3
                });
            }

            resultado.TotalPatrimonio = resultado.Patrimonio.Sum(p => p.Saldo);

            resultado.TotalPasivoPatrimonio = resultado.TotalPasivos + resultado.TotalPatrimonio;
            resultado.EstaCuadrado = Math.Abs(resultado.TotalActivos - resultado.TotalPasivoPatrimonio) < 0.01m;

            return resultado;
        }

        #endregion

        #region Dashboard

        public async Task<DashboardContableDto> GetDashboardAsync()
        {
            var resultado = new DashboardContableDto();

            // Obtener período actual
            var periodoActual = await _periodoRepository.GetAll()
                .Where(p => p.IsActive && p.EsPeriodoActual)
                .FirstOrDefaultAsync();

            if (periodoActual != null)
            {
                resultado.PeriodoActual = _mapper.Map<PeriodoContableDto>(periodoActual);

                // Asientos del mes
                resultado.TotalAsientosMes = await _asientoRepository.CountAsync(
                    a => a.PeriodoContableId == periodoActual.Id && a.Estado != EstadoAsiento.Anulado);

                resultado.AsientosPendientes = await _asientoRepository.CountAsync(
                    a => a.PeriodoContableId == periodoActual.Id &&
                         (a.Estado == EstadoAsiento.Borrador || a.Estado == EstadoAsiento.Contabilizado));

                // Calcular ingresos y gastos del mes
                var fechaInicio = periodoActual.FechaInicio;
                var fechaFin = periodoActual.FechaFin;

                resultado.TotalIngresosMes = await CalcularTotalPorTipoCuentaAsync(TipoCuenta.Ingreso, fechaInicio, fechaFin);
                resultado.TotalGastosMes = await CalcularTotalPorTipoCuentaAsync(TipoCuenta.Gasto, fechaInicio, fechaFin) +
                                           await CalcularTotalPorTipoCuentaAsync(TipoCuenta.Costo, fechaInicio, fechaFin);
                resultado.UtilidadMes = resultado.TotalIngresosMes - resultado.TotalGastosMes;

                // CxC Pacientes y Seguros
                resultado.TotalCxCPacientes = await ObtenerSaldoCuentaAsync("1.1.03.001"); // CxC Pacientes
                resultado.TotalCxCSeguros = await ObtenerSaldoCuentaAsync("1.1.03.002");   // CxC Seguros

                // Ingresos por tipo
                resultado.IngresosPorTipo = await ObtenerIngresosPorTipoAsync(fechaInicio, fechaFin);

                // Gastos por categoría
                resultado.GastosPorCategoria = await ObtenerGastosPorCategoriaAsync(fechaInicio, fechaFin);

                // Resumen últimos 12 meses
                resultado.ResumenUltimos12Meses = await ObtenerResumenMensualAsync();
            }

            return resultado;
        }

        #endregion

        #region Exportaciones

        public async Task<byte[]> ExportarLibroDiarioExcelAsync(LibroDiarioRequestDto input)
        {
            var libroDiario = await GetLibroDiarioAsync(input);

            // Implementar exportación a Excel usando una librería como ClosedXML o EPPlus
            // Por ahora retornamos un placeholder
            throw new UserFriendlyException("Exportación a Excel en desarrollo. Utilice el reporte en pantalla.");
        }

        public async Task<byte[]> ExportarBalanceComprobacionExcelAsync(BalanceComprobacionRequestDto input)
        {
            var balance = await GetBalanceComprobacionAsync(input);

            throw new UserFriendlyException("Exportación a Excel en desarrollo. Utilice el reporte en pantalla.");
        }

        public async Task<byte[]> ExportarEstadoResultadosPdfAsync(EstadoResultadosRequestDto input)
        {
            var estado = await GetEstadoResultadosAsync(input);

            throw new UserFriendlyException("Exportación a PDF en desarrollo. Utilice el reporte en pantalla.");
        }

        public async Task<byte[]> ExportarBalanceGeneralPdfAsync(BalanceGeneralRequestDto input)
        {
            var balance = await GetBalanceGeneralAsync(input);

            throw new UserFriendlyException("Exportación a PDF en desarrollo. Utilice el reporte en pantalla.");
        }

        #endregion

        #region Métodos Privados

        private async Task<decimal> CalcularSaldoHastaFechaAsync(int cuentaId, DateTime fecha)
        {
            var cuenta = await _cuentaRepository.FirstOrDefaultAsync(cuentaId);
            if (cuenta == null) return 0;

            var movimientos = await _detalleRepository.GetAll()
                .Include(d => d.AsientoContable)
                .Where(d => d.CuentaContableId == cuentaId &&
                           d.AsientoContable.FechaAsiento <= fecha &&
                           d.AsientoContable.Estado != EstadoAsiento.Anulado)
                .ToListAsync();

            var totalDebitos = movimientos.Sum(m => m.Debito);
            var totalCreditos = movimientos.Sum(m => m.Credito);

            return cuenta.Naturaleza == NaturalezaCuenta.Deudora
                ? totalDebitos - totalCreditos
                : totalCreditos - totalDebitos;
        }

        private async Task<decimal> ObtenerSaldoAcumuladoHastaAsync(int cuentaId, int anio, int mesHasta)
        {
            if (mesHasta < 1) return 0;

            var cuenta = await _cuentaRepository.FirstOrDefaultAsync(cuentaId);
            if (cuenta == null) return 0;

            var periodos = await _periodoRepository.GetAll()
                .Where(p => p.Anio == anio && p.Mes <= mesHasta && p.IsActive)
                .Select(p => p.Id)
                .ToListAsync();

            var movimientos = await _detalleRepository.GetAll()
                .Include(d => d.AsientoContable)
                .Where(d => d.CuentaContableId == cuentaId &&
                           periodos.Contains(d.AsientoContable.PeriodoContableId.Value) &&
                           d.AsientoContable.Estado != EstadoAsiento.Anulado)
                .ToListAsync();

            var totalDebitos = movimientos.Sum(m => m.Debito);
            var totalCreditos = movimientos.Sum(m => m.Credito);

            return cuenta.Naturaleza == NaturalezaCuenta.Deudora
                ? totalDebitos - totalCreditos
                : totalCreditos - totalDebitos;
        }

        private async Task CargarSeccionResultadosAsync(List<EstadoResultadosLineaDto> lista, string prefijoCodigo,
            DateTime fechaDesde, DateTime fechaHasta, bool esIngreso)
        {
            var cuentas = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.PermiteMovimiento && c.Codigo.StartsWith(prefijoCodigo))
                .OrderBy(c => c.Codigo)
                .ToListAsync();

            foreach (var cuenta in cuentas)
            {
                var movimientos = await _detalleRepository.GetAll()
                    .Include(d => d.AsientoContable)
                    .Where(d => d.CuentaContableId == cuenta.Id &&
                               d.AsientoContable.FechaAsiento >= fechaDesde &&
                               d.AsientoContable.FechaAsiento <= fechaHasta &&
                               d.AsientoContable.Estado != EstadoAsiento.Anulado)
                    .ToListAsync();

                decimal monto = esIngreso
                    ? movimientos.Sum(m => m.Credito - m.Debito)
                    : movimientos.Sum(m => m.Debito - m.Credito);

                if (monto != 0)
                {
                    lista.Add(new EstadoResultadosLineaDto
                    {
                        CuentaId = cuenta.Id,
                        Codigo = cuenta.Codigo,
                        Nombre = cuenta.Nombre,
                        Monto = Math.Abs(monto)
                    });
                }
            }
        }

        private async Task CargarSeccionBalanceAsync(List<BalanceGeneralSeccionDto> lista, string prefijoCodigo, DateTime fechaCorte)
        {
            var cuentas = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.PermiteMovimiento && c.Codigo.StartsWith(prefijoCodigo))
                .OrderBy(c => c.Codigo)
                .ToListAsync();

            foreach (var cuenta in cuentas)
            {
                var saldo = await CalcularSaldoHastaFechaAsync(cuenta.Id, fechaCorte);

                if (saldo != 0)
                {
                    lista.Add(new BalanceGeneralSeccionDto
                    {
                        CuentaId = cuenta.Id,
                        Codigo = cuenta.Codigo,
                        Nombre = cuenta.Nombre,
                        Saldo = saldo,
                        Nivel = cuenta.Nivel
                    });
                }
            }
        }

        private async Task<decimal> CalcularResultadoPeriodoAsync(DateTime fechaCorte)
        {
            var anioActual = fechaCorte.Year;
            var fechaInicioAnio = new DateTime(anioActual, 1, 1);

            var ingresos = await CalcularTotalPorTipoCuentaAsync(TipoCuenta.Ingreso, fechaInicioAnio, fechaCorte);
            var gastos = await CalcularTotalPorTipoCuentaAsync(TipoCuenta.Gasto, fechaInicioAnio, fechaCorte);
            var costos = await CalcularTotalPorTipoCuentaAsync(TipoCuenta.Costo, fechaInicioAnio, fechaCorte);

            return ingresos - gastos - costos;
        }

        private async Task<decimal> CalcularTotalPorTipoCuentaAsync(TipoCuenta tipoCuenta, DateTime fechaDesde, DateTime fechaHasta)
        {
            var cuentas = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.TipoCuenta == tipoCuenta)
                .Select(c => c.Id)
                .ToListAsync();

            var movimientos = await _detalleRepository.GetAll()
                .Include(d => d.AsientoContable)
                .Where(d => cuentas.Contains(d.CuentaContableId) &&
                           d.AsientoContable.FechaAsiento >= fechaDesde &&
                           d.AsientoContable.FechaAsiento <= fechaHasta &&
                           d.AsientoContable.Estado != EstadoAsiento.Anulado)
                .ToListAsync();

            return tipoCuenta == TipoCuenta.Ingreso
                ? movimientos.Sum(m => m.Credito - m.Debito)
                : movimientos.Sum(m => m.Debito - m.Credito);
        }

        private async Task<decimal> ObtenerSaldoCuentaAsync(string codigoCuenta)
        {
            var cuenta = await _cuentaRepository.GetAll()
                .FirstOrDefaultAsync(c => c.Codigo == codigoCuenta && c.IsActive);

            if (cuenta == null) return 0;

            return await CalcularSaldoHastaFechaAsync(cuenta.Id, DateTime.Now);
        }

        private async Task<List<ResumenIngresosPorTipoDto>> ObtenerIngresosPorTipoAsync(DateTime fechaDesde, DateTime fechaHasta)
        {
            var resultado = new List<ResumenIngresosPorTipoDto>();

            // Consultas
            var consultas = await ObtenerMontoSeccionAsync("4.1.01.001", fechaDesde, fechaHasta);
            // Terapias
            var terapias = await ObtenerMontoSeccionAsync("4.1.01.002", fechaDesde, fechaHasta);
            // Evaluaciones
            var evaluaciones = await ObtenerMontoSeccionAsync("4.1.01.003", fechaDesde, fechaHasta);
            // Seguros
            var seguros = await ObtenerMontoSeccionAsync("4.1.02", fechaDesde, fechaHasta);

            var total = consultas + terapias + evaluaciones + seguros;

            if (total > 0)
            {
                if (consultas > 0)
                    resultado.Add(new ResumenIngresosPorTipoDto { Tipo = "Consultas", Monto = consultas, Porcentaje = (consultas / total) * 100 });
                if (terapias > 0)
                    resultado.Add(new ResumenIngresosPorTipoDto { Tipo = "Terapias", Monto = terapias, Porcentaje = (terapias / total) * 100 });
                if (evaluaciones > 0)
                    resultado.Add(new ResumenIngresosPorTipoDto { Tipo = "Evaluaciones", Monto = evaluaciones, Porcentaje = (evaluaciones / total) * 100 });
                if (seguros > 0)
                    resultado.Add(new ResumenIngresosPorTipoDto { Tipo = "Seguros", Monto = seguros, Porcentaje = (seguros / total) * 100 });
            }

            return resultado;
        }

        private async Task<List<ResumenGastosPorCategoriaDto>> ObtenerGastosPorCategoriaAsync(DateTime fechaDesde, DateTime fechaHasta)
        {
            var resultado = new List<ResumenGastosPorCategoriaDto>();

            // Nómina
            var nomina = await ObtenerMontoSeccionAsync("5.1.01", fechaDesde, fechaHasta);
            // Servicios
            var servicios = await ObtenerMontoSeccionAsync("5.1.02", fechaDesde, fechaHasta);
            // Materiales
            var materiales = await ObtenerMontoSeccionAsync("6.1.02", fechaDesde, fechaHasta);
            // Depreciación
            var depreciacion = await ObtenerMontoSeccionAsync("5.1.03", fechaDesde, fechaHasta);
            // Otros
            var otros = await ObtenerMontoSeccionAsync("5.2", fechaDesde, fechaHasta);

            var total = nomina + servicios + materiales + depreciacion + otros;

            if (total > 0)
            {
                if (nomina > 0)
                    resultado.Add(new ResumenGastosPorCategoriaDto { Categoria = "Nómina", Monto = nomina, Porcentaje = (nomina / total) * 100 });
                if (servicios > 0)
                    resultado.Add(new ResumenGastosPorCategoriaDto { Categoria = "Servicios", Monto = servicios, Porcentaje = (servicios / total) * 100 });
                if (materiales > 0)
                    resultado.Add(new ResumenGastosPorCategoriaDto { Categoria = "Materiales", Monto = materiales, Porcentaje = (materiales / total) * 100 });
                if (depreciacion > 0)
                    resultado.Add(new ResumenGastosPorCategoriaDto { Categoria = "Depreciación", Monto = depreciacion, Porcentaje = (depreciacion / total) * 100 });
                if (otros > 0)
                    resultado.Add(new ResumenGastosPorCategoriaDto { Categoria = "Otros", Monto = otros, Porcentaje = (otros / total) * 100 });
            }

            return resultado;
        }

        private async Task<decimal> ObtenerMontoSeccionAsync(string prefijoCodigo, DateTime fechaDesde, DateTime fechaHasta)
        {
            var cuentas = await _cuentaRepository.GetAll()
                .Where(c => c.IsActive && c.Codigo.StartsWith(prefijoCodigo))
                .Select(c => c.Id)
                .ToListAsync();

            var movimientos = await _detalleRepository.GetAll()
                .Include(d => d.AsientoContable)
                .Where(d => cuentas.Contains(d.CuentaContableId) &&
                           d.AsientoContable.FechaAsiento >= fechaDesde &&
                           d.AsientoContable.FechaAsiento <= fechaHasta &&
                           d.AsientoContable.Estado != EstadoAsiento.Anulado)
                .ToListAsync();

            // Para ingresos: crédito - débito, para gastos: débito - crédito
            var cuenta = await _cuentaRepository.GetAll()
                .FirstOrDefaultAsync(c => c.IsActive && c.Codigo.StartsWith(prefijoCodigo));

            if (cuenta?.TipoCuenta == TipoCuenta.Ingreso)
                return movimientos.Sum(m => m.Credito - m.Debito);
            else
                return movimientos.Sum(m => m.Debito - m.Credito);
        }

        private async Task<List<ResumenMensualDto>> ObtenerResumenMensualAsync()
        {
            var resultado = new List<ResumenMensualDto>();
            var cultura = new CultureInfo("es-DO");

            var fechaActual = DateTime.Now;

            for (int i = 11; i >= 0; i--)
            {
                var fecha = fechaActual.AddMonths(-i);
                var fechaInicio = new DateTime(fecha.Year, fecha.Month, 1);
                var fechaFin = fechaInicio.AddMonths(1).AddDays(-1);

                var ingresos = await CalcularTotalPorTipoCuentaAsync(TipoCuenta.Ingreso, fechaInicio, fechaFin);
                var gastos = await CalcularTotalPorTipoCuentaAsync(TipoCuenta.Gasto, fechaInicio, fechaFin) +
                            await CalcularTotalPorTipoCuentaAsync(TipoCuenta.Costo, fechaInicio, fechaFin);

                resultado.Add(new ResumenMensualDto
                {
                    Anio = fecha.Year,
                    Mes = fecha.Month,
                    MesNombre = cultura.TextInfo.ToTitleCase(fecha.ToString("MMM", cultura)),
                    Ingresos = ingresos,
                    Gastos = gastos,
                    Utilidad = ingresos - gastos
                });
            }

            return resultado;
        }

        #endregion
    }
}
