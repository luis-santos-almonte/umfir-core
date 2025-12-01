using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Threading.Tasks;
using UMFIR.Entidades.ContabilidadNs.Dto;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Interfaz del servicio de aplicación para asientos contables
    /// </summary>
    public interface IAsientoContableAppService : IApplicationService
    {
        /// <summary>
        /// Obtiene un asiento contable por su ID
        /// </summary>
        Task<AsientoContableDto> GetAsync(int id);

        /// <summary>
        /// Obtiene un asiento contable por su número
        /// </summary>
        Task<AsientoContableDto> GetByNumeroAsync(string numeroAsiento);

        /// <summary>
        /// Obtiene todos los asientos contables paginados
        /// </summary>
        Task<PagedResultDto<AsientoContableDto>> GetAllAsync(PagedAsientoContableRequestDto input);

        /// <summary>
        /// Crea un nuevo asiento contable manual
        /// </summary>
        Task<AsientoContableDto> CreateAsync(CreateAsientoContableDto input);

        /// <summary>
        /// Actualiza un asiento contable en estado borrador
        /// </summary>
        Task<AsientoContableDto> UpdateAsync(UpdateAsientoContableDto input);

        /// <summary>
        /// Contabiliza un asiento (cambia estado de Borrador a Contabilizado)
        /// </summary>
        Task<AsientoContableDto> ContabilizarAsync(int asientoId);

        /// <summary>
        /// Aprueba un asiento contabilizado
        /// </summary>
        Task<AsientoContableDto> AprobarAsync(AprobarAsientoDto input);

        /// <summary>
        /// Anula un asiento contable
        /// </summary>
        Task<AsientoContableDto> AnularAsync(AnularAsientoDto input);

        /// <summary>
        /// Elimina un asiento en estado borrador
        /// </summary>
        Task DeleteAsync(int id);

        /// <summary>
        /// Valida si un asiento está cuadrado
        /// </summary>
        Task<bool> ValidarCuadradoAsync(int asientoId);

        /// <summary>
        /// Genera el número de asiento siguiente
        /// </summary>
        Task<string> GenerarNumeroAsientoAsync();

        /// <summary>
        /// Obtiene los asientos por origen (módulo e ID)
        /// </summary>
        Task<PagedResultDto<AsientoContableDto>> GetByOrigenAsync(string origenModulo, int? origenId);
    }
}
