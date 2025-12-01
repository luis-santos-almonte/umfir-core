using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMFIR.Entidades.ContabilidadNs.Dto;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Interfaz del servicio de aplicación para cuentas contables
    /// </summary>
    public interface ICuentaContableAppService : IApplicationService
    {
        /// <summary>
        /// Obtiene una cuenta contable por su ID
        /// </summary>
        Task<CuentaContableDto> GetAsync(int id);

        /// <summary>
        /// Obtiene una cuenta contable por su código
        /// </summary>
        Task<CuentaContableDto> GetByCodigoAsync(string codigo);

        /// <summary>
        /// Obtiene todas las cuentas contables paginadas
        /// </summary>
        Task<PagedResultDto<CuentaContableDto>> GetAllAsync(PagedCuentaContableRequestDto input);

        /// <summary>
        /// Obtiene el catálogo de cuentas en estructura jerárquica
        /// </summary>
        Task<List<CuentaContableDto>> GetCatalogoJerarquicoAsync();

        /// <summary>
        /// Obtiene las cuentas que permiten movimiento para selección
        /// </summary>
        Task<List<CuentaContableSelectDto>> GetCuentasParaMovimientoAsync();

        /// <summary>
        /// Obtiene las cuentas por tipo para selección
        /// </summary>
        Task<List<CuentaContableSelectDto>> GetCuentasPorTipoAsync(TipoCuenta tipoCuenta);

        /// <summary>
        /// Crea una nueva cuenta contable
        /// </summary>
        Task<CuentaContableDto> CreateAsync(CreateCuentaContableDto input);

        /// <summary>
        /// Actualiza una cuenta contable existente
        /// </summary>
        Task<CuentaContableDto> UpdateAsync(UpdateCuentaContableDto input);

        /// <summary>
        /// Desactiva una cuenta contable
        /// </summary>
        Task DeleteAsync(int id);

        /// <summary>
        /// Valida si un código de cuenta ya existe
        /// </summary>
        Task<bool> ExisteCodigoAsync(string codigo);

        /// <summary>
        /// Obtiene las cuentas hijas de una cuenta padre
        /// </summary>
        Task<List<CuentaContableDto>> GetCuentasHijasAsync(int cuentaPadreId);
    }
}
