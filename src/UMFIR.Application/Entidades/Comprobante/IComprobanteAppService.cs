using Abp.Application.Services;
using UMFIR.Entidades.Comprobante.Dto;

namespace UMFIR.Entidades.Comprobante
{
    public interface IComprobanteAppService : IAsyncCrudAppService<ComprobanteDto, int, PagedComprobanteResultRequestDto, ComprobanteDto, ComprobanteDto>
    {
    }
}