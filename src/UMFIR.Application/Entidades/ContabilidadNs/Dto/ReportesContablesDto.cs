using System;
using System.Collections.Generic;
using UMFIR.Entidades.ContabilidadNs;

namespace UMFIR.Entidades.ContabilidadNs.Dto
{
    #region Libro Diario

    /// <summary>
    /// DTO para consulta del libro diario
    /// </summary>
    public class LibroDiarioRequestDto
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public int? PeriodoContableId { get; set; }
        public string TipoDocumento { get; set; }
        public string OrigenModulo { get; set; }
        public bool IncluirAnulados { get; set; }
    }

    /// <summary>
    /// DTO para resultado del libro diario
    /// </summary>
    public class LibroDiarioDto
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public decimal TotalDebitos { get; set; }
        public decimal TotalCreditos { get; set; }
        public int TotalAsientos { get; set; }
        public List<LibroDiarioItemDto> Items { get; set; }

        public LibroDiarioDto()
        {
            Items = new List<LibroDiarioItemDto>();
        }
    }

    /// <summary>
    /// DTO para un ítem del libro diario
    /// </summary>
    public class LibroDiarioItemDto
    {
        public int AsientoId { get; set; }
        public string NumeroAsiento { get; set; }
        public DateTime FechaAsiento { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string Concepto { get; set; }
        public string CuentaCodigo { get; set; }
        public string CuentaNombre { get; set; }
        public decimal Debito { get; set; }
        public decimal Credito { get; set; }
        public string Descripcion { get; set; }
    }

    #endregion

    #region Libro Mayor

    /// <summary>
    /// DTO para consulta del libro mayor
    /// </summary>
    public class LibroMayorRequestDto
    {
        public int CuentaContableId { get; set; }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public int? PeriodoContableId { get; set; }
        public bool IncluirAnulados { get; set; }
    }

    /// <summary>
    /// DTO para resultado del libro mayor
    /// </summary>
    public class LibroMayorDto
    {
        public int CuentaId { get; set; }
        public string CuentaCodigo { get; set; }
        public string CuentaNombre { get; set; }
        public TipoCuenta TipoCuenta { get; set; }
        public NaturalezaCuenta Naturaleza { get; set; }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public decimal SaldoInicial { get; set; }
        public decimal TotalDebitos { get; set; }
        public decimal TotalCreditos { get; set; }
        public decimal SaldoFinal { get; set; }
        public List<LibroMayorItemDto> Movimientos { get; set; }

        public LibroMayorDto()
        {
            Movimientos = new List<LibroMayorItemDto>();
        }
    }

    /// <summary>
    /// DTO para un movimiento del libro mayor
    /// </summary>
    public class LibroMayorItemDto
    {
        public int DetalleId { get; set; }
        public int AsientoId { get; set; }
        public string NumeroAsiento { get; set; }
        public DateTime FechaAsiento { get; set; }
        public string Concepto { get; set; }
        public string Descripcion { get; set; }
        public decimal Debito { get; set; }
        public decimal Credito { get; set; }
        public decimal SaldoAcumulado { get; set; }
        public string DocumentoReferencia { get; set; }
    }

    #endregion

    #region Balance de Comprobación

    /// <summary>
    /// DTO para consulta del balance de comprobación
    /// </summary>
    public class BalanceComprobacionRequestDto
    {
        public int PeriodoContableId { get; set; }
        public DateTime? FechaCorte { get; set; }
        public int? NivelDetalle { get; set; } // 1=Mayor, 2=SubMayor, etc.
        public bool IncluirCuentasSinMovimiento { get; set; }
    }

    /// <summary>
    /// DTO para resultado del balance de comprobación
    /// </summary>
    public class BalanceComprobacionDto
    {
        public string PeriodoNombre { get; set; }
        public DateTime FechaCorte { get; set; }
        public decimal TotalSaldosDeudores { get; set; }
        public decimal TotalSaldosAcreedores { get; set; }
        public decimal TotalMovimientosDebito { get; set; }
        public decimal TotalMovimientosCredito { get; set; }
        public bool EstaCuadrado { get; set; }
        public List<BalanceComprobacionItemDto> Cuentas { get; set; }

        public BalanceComprobacionDto()
        {
            Cuentas = new List<BalanceComprobacionItemDto>();
        }
    }

    /// <summary>
    /// DTO para una línea del balance de comprobación
    /// </summary>
    public class BalanceComprobacionItemDto
    {
        public int CuentaId { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public TipoCuenta TipoCuenta { get; set; }
        public NaturalezaCuenta Naturaleza { get; set; }
        public int Nivel { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Debitos { get; set; }
        public decimal Creditos { get; set; }
        public decimal SaldoDeudor { get; set; }
        public decimal SaldoAcreedor { get; set; }
    }

    #endregion

    #region Estado de Resultados

    /// <summary>
    /// DTO para consulta del estado de resultados
    /// </summary>
    public class EstadoResultadosRequestDto
    {
        public int? PeriodoContableId { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public int? Anio { get; set; }
        public int? Mes { get; set; }
        public bool Comparativo { get; set; }
        public int? AnioComparativo { get; set; }
    }

    /// <summary>
    /// DTO para resultado del estado de resultados
    /// </summary>
    public class EstadoResultadosDto
    {
        public string Periodo { get; set; }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }

        // Ingresos Operacionales
        public List<EstadoResultadosLineaDto> Ingresos { get; set; }
        public decimal TotalIngresos { get; set; }

        // Costos de Servicios
        public List<EstadoResultadosLineaDto> Costos { get; set; }
        public decimal TotalCostos { get; set; }

        // Utilidad Bruta
        public decimal UtilidadBruta { get; set; }

        // Gastos Operacionales
        public List<EstadoResultadosLineaDto> GastosOperacionales { get; set; }
        public decimal TotalGastosOperacionales { get; set; }

        // Utilidad Operacional
        public decimal UtilidadOperacional { get; set; }

        // Otros Ingresos/Gastos
        public List<EstadoResultadosLineaDto> OtrosIngresos { get; set; }
        public decimal TotalOtrosIngresos { get; set; }
        public List<EstadoResultadosLineaDto> OtrosGastos { get; set; }
        public decimal TotalOtrosGastos { get; set; }

        // Utilidad antes de Impuestos
        public decimal UtilidadAntesImpuestos { get; set; }

        // Impuesto sobre la Renta
        public decimal ImpuestoRenta { get; set; }

        // Utilidad Neta
        public decimal UtilidadNeta { get; set; }

        public EstadoResultadosDto()
        {
            Ingresos = new List<EstadoResultadosLineaDto>();
            Costos = new List<EstadoResultadosLineaDto>();
            GastosOperacionales = new List<EstadoResultadosLineaDto>();
            OtrosIngresos = new List<EstadoResultadosLineaDto>();
            OtrosGastos = new List<EstadoResultadosLineaDto>();
        }
    }

    /// <summary>
    /// DTO para una línea del estado de resultados
    /// </summary>
    public class EstadoResultadosLineaDto
    {
        public int CuentaId { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Monto { get; set; }
        public decimal? MontoComparativo { get; set; }
        public decimal? Variacion { get; set; }
        public decimal? VariacionPorcentaje { get; set; }
    }

    #endregion

    #region Balance General

    /// <summary>
    /// DTO para consulta del balance general
    /// </summary>
    public class BalanceGeneralRequestDto
    {
        public int? PeriodoContableId { get; set; }
        public DateTime? FechaCorte { get; set; }
        public bool Comparativo { get; set; }
        public DateTime? FechaCorteComparativo { get; set; }
    }

    /// <summary>
    /// DTO para resultado del balance general
    /// </summary>
    public class BalanceGeneralDto
    {
        public DateTime FechaCorte { get; set; }
        public string Periodo { get; set; }

        // Activos
        public List<BalanceGeneralSeccionDto> ActivoCorriente { get; set; }
        public decimal TotalActivoCorriente { get; set; }
        public List<BalanceGeneralSeccionDto> ActivoNoCorriente { get; set; }
        public decimal TotalActivoNoCorriente { get; set; }
        public decimal TotalActivos { get; set; }

        // Pasivos
        public List<BalanceGeneralSeccionDto> PasivoCorriente { get; set; }
        public decimal TotalPasivoCorriente { get; set; }
        public List<BalanceGeneralSeccionDto> PasivoNoCorriente { get; set; }
        public decimal TotalPasivoNoCorriente { get; set; }
        public decimal TotalPasivos { get; set; }

        // Patrimonio
        public List<BalanceGeneralSeccionDto> Patrimonio { get; set; }
        public decimal TotalPatrimonio { get; set; }

        // Total Pasivo + Patrimonio
        public decimal TotalPasivoPatrimonio { get; set; }

        // Validación
        public bool EstaCuadrado { get; set; }

        public BalanceGeneralDto()
        {
            ActivoCorriente = new List<BalanceGeneralSeccionDto>();
            ActivoNoCorriente = new List<BalanceGeneralSeccionDto>();
            PasivoCorriente = new List<BalanceGeneralSeccionDto>();
            PasivoNoCorriente = new List<BalanceGeneralSeccionDto>();
            Patrimonio = new List<BalanceGeneralSeccionDto>();
        }
    }

    /// <summary>
    /// DTO para una sección del balance general
    /// </summary>
    public class BalanceGeneralSeccionDto
    {
        public int CuentaId { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Saldo { get; set; }
        public decimal? SaldoComparativo { get; set; }
        public decimal? Variacion { get; set; }
        public int Nivel { get; set; }
        public bool EsSubtotal { get; set; }
    }

    #endregion

    #region Dashboard Contable

    /// <summary>
    /// DTO para el dashboard contable
    /// </summary>
    public class DashboardContableDto
    {
        public PeriodoContableDto PeriodoActual { get; set; }
        public int TotalAsientosMes { get; set; }
        public int AsientosPendientes { get; set; }
        public decimal TotalIngresosMes { get; set; }
        public decimal TotalGastosMes { get; set; }
        public decimal UtilidadMes { get; set; }
        public decimal TotalCxCPacientes { get; set; }
        public decimal TotalCxCSeguros { get; set; }
        public List<ResumenIngresosPorTipoDto> IngresosPorTipo { get; set; }
        public List<ResumenGastosPorCategoriaDto> GastosPorCategoria { get; set; }
        public List<ResumenMensualDto> ResumenUltimos12Meses { get; set; }

        public DashboardContableDto()
        {
            IngresosPorTipo = new List<ResumenIngresosPorTipoDto>();
            GastosPorCategoria = new List<ResumenGastosPorCategoriaDto>();
            ResumenUltimos12Meses = new List<ResumenMensualDto>();
        }
    }

    public class ResumenIngresosPorTipoDto
    {
        public string Tipo { get; set; }
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
    }

    public class ResumenGastosPorCategoriaDto
    {
        public string Categoria { get; set; }
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
    }

    public class ResumenMensualDto
    {
        public int Anio { get; set; }
        public int Mes { get; set; }
        public string MesNombre { get; set; }
        public decimal Ingresos { get; set; }
        public decimal Gastos { get; set; }
        public decimal Utilidad { get; set; }
    }

    #endregion
}
