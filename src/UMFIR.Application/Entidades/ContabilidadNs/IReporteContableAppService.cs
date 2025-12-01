using Abp.Application.Services;
using System.Threading.Tasks;
using UMFIR.Entidades.ContabilidadNs.Dto;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Interfaz del servicio de aplicación para reportes contables
    /// </summary>
    public interface IReporteContableAppService : IApplicationService
    {
        /// <summary>
        /// Genera el libro diario
        /// </summary>
        Task<LibroDiarioDto> GetLibroDiarioAsync(LibroDiarioRequestDto input);

        /// <summary>
        /// Genera el libro mayor para una cuenta
        /// </summary>
        Task<LibroMayorDto> GetLibroMayorAsync(LibroMayorRequestDto input);

        /// <summary>
        /// Genera el balance de comprobación
        /// </summary>
        Task<BalanceComprobacionDto> GetBalanceComprobacionAsync(BalanceComprobacionRequestDto input);

        /// <summary>
        /// Genera el estado de resultados
        /// </summary>
        Task<EstadoResultadosDto> GetEstadoResultadosAsync(EstadoResultadosRequestDto input);

        /// <summary>
        /// Genera el balance general
        /// </summary>
        Task<BalanceGeneralDto> GetBalanceGeneralAsync(BalanceGeneralRequestDto input);

        /// <summary>
        /// Obtiene el dashboard contable
        /// </summary>
        Task<DashboardContableDto> GetDashboardAsync();

        /// <summary>
        /// Exporta el libro diario a Excel
        /// </summary>
        Task<byte[]> ExportarLibroDiarioExcelAsync(LibroDiarioRequestDto input);

        /// <summary>
        /// Exporta el balance de comprobación a Excel
        /// </summary>
        Task<byte[]> ExportarBalanceComprobacionExcelAsync(BalanceComprobacionRequestDto input);

        /// <summary>
        /// Exporta el estado de resultados a PDF
        /// </summary>
        Task<byte[]> ExportarEstadoResultadosPdfAsync(EstadoResultadosRequestDto input);

        /// <summary>
        /// Exporta el balance general a PDF
        /// </summary>
        Task<byte[]> ExportarBalanceGeneralPdfAsync(BalanceGeneralRequestDto input);
    }
}
