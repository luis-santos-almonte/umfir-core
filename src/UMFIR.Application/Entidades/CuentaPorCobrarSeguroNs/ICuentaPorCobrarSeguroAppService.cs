using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Threading.Tasks;
using UMFIR.Entidades.CuentaPorCobrarSeguroNs.Dto;

namespace UMFIR.Entidades.CuentaPorCobrarSeguroNs
{
    public interface ICuentaPorCobrarSeguroAppService : IAsyncCrudAppService<CuentaPorCobrarSeguroDto, int, PagedCuentaPorCobrarSeguroResultRequestDto, CreateCuentaPorCobrarSeguroDto, CuentaPorCobrarSeguroDto>
    {
        Task<PagedResultDto<CuentaPorCobrarSeguroDto>> GetCuentasConFiltros(PagedCuentaPorCobrarSeguroResultRequestDto input);
        Task ActualizarEstadoCuenta(int id, string nuevoEstado);
        Task RegistrarGestionCobranza(int id, string accion, string observaciones);
    }
}
