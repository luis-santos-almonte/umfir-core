using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMFIR.Entidades.ContabilidadNs.Dto;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Interfaz del servicio de aplicación para períodos contables
    /// </summary>
    public interface IPeriodoContableAppService : IApplicationService
    {
        /// <summary>
        /// Obtiene un período contable por su ID
        /// </summary>
        Task<PeriodoContableDto> GetAsync(int id);

        /// <summary>
        /// Obtiene el período contable actual
        /// </summary>
        Task<PeriodoContableDto> GetPeriodoActualAsync();

        /// <summary>
        /// Obtiene todos los períodos contables paginados
        /// </summary>
        Task<PagedResultDto<PeriodoContableDto>> GetAllAsync(PagedPeriodoContableRequestDto input);

        /// <summary>
        /// Obtiene los períodos para selección (dropdown)
        /// </summary>
        Task<List<PeriodoContableSelectDto>> GetPeriodosParaSeleccionAsync(int? anio = null);

        /// <summary>
        /// Crea un nuevo período contable
        /// </summary>
        Task<PeriodoContableDto> CreateAsync(CreatePeriodoContableDto input);

        /// <summary>
        /// Crea todos los períodos de un año
        /// </summary>
        Task<List<PeriodoContableDto>> CrearPeriodosAnioAsync(int anio);

        /// <summary>
        /// Establece un período como actual
        /// </summary>
        Task<PeriodoContableDto> SetPeriodoActualAsync(int periodoId);

        /// <summary>
        /// Reabre un período cerrado
        /// </summary>
        Task<PeriodoContableDto> ReabrirPeriodoAsync(ReabrirPeriodoDto input);

        /// <summary>
        /// Obtiene el período por año y mes
        /// </summary>
        Task<PeriodoContableDto> GetByAnioMesAsync(int anio, int mes);

        /// <summary>
        /// Valida si un período permite movimientos
        /// </summary>
        Task<bool> PermiteMovimientosAsync(int periodoId);
    }
}
