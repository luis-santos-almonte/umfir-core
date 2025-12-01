using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Threading.Tasks;
using UMFIR.Entidades.ElegibilidadBeneficiosNs.Dto;

namespace UMFIR.Entidades.ElegibilidadBeneficiosNs
{
    public interface IElegibilidadBeneficiosAppService : IAsyncCrudAppService<ElegibilidadBeneficiosDto, int, PagedElegibilidadBeneficiosResultRequestDto, CreateElegibilidadBeneficiosDto, ElegibilidadBeneficiosDto>
    {
        Task<PagedResultDto<ElegibilidadBeneficiosDto>> GetElegibilidadConFiltros(PagedElegibilidadBeneficiosResultRequestDto input);
        Task<ElegibilidadBeneficiosDto> GetElegibilidadPorPaciente(int pacienteId, int seguroId);
        Task<ElegibilidadBeneficiosDto> VerificarElegibilidad(int pacienteId, int seguroId);
        Task ActualizarEstadoElegibilidad(int id, string nuevoEstado);
    }
}
