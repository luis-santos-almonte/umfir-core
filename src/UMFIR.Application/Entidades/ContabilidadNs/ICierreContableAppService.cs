using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Threading.Tasks;
using UMFIR.Entidades.ContabilidadNs.Dto;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Interfaz del servicio de aplicación para cierres contables
    /// </summary>
    public interface ICierreContableAppService : IApplicationService
    {
        /// <summary>
        /// Obtiene un cierre contable por su ID
        /// </summary>
        Task<CierreContableDto> GetAsync(int id);

        /// <summary>
        /// Obtiene todos los cierres contables paginados
        /// </summary>
        Task<PagedResultDto<CierreContableDto>> GetAllAsync(PagedCierreContableRequestDto input);

        /// <summary>
        /// Valida si se puede ejecutar el cierre mensual
        /// </summary>
        Task<ValidacionCierreResultDto> ValidarCierreMensualAsync(int periodoContableId);

        /// <summary>
        /// Ejecuta el cierre mensual de un período
        /// </summary>
        Task<CierreContableDto> EjecutarCierreMensualAsync(EjecutarCierreMensualDto input);

        /// <summary>
        /// Valida si se puede ejecutar el cierre anual
        /// </summary>
        Task<ValidacionCierreResultDto> ValidarCierreAnualAsync(int anio);

        /// <summary>
        /// Ejecuta el cierre anual
        /// </summary>
        Task<CierreContableDto> EjecutarCierreAnualAsync(EjecutarCierreAnualDto input);

        /// <summary>
        /// Revierte un cierre contable
        /// </summary>
        Task<CierreContableDto> RevertirCierreAsync(RevertirCierreDto input);

        /// <summary>
        /// Calcula los saldos de todas las cuentas para un período
        /// </summary>
        Task CalcularSaldosPeriodoAsync(int periodoContableId);

        /// <summary>
        /// Genera el asiento de apertura para un nuevo año
        /// </summary>
        Task<AsientoContableDto> GenerarAsientoAperturaAsync(int anio);
    }
}
