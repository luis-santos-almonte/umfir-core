using Abp.Application.Services;
using UMFIR.Entidades.ComprobanteDetalle.Dto;

namespace UMFIR.Entidades.ComprobanteDetalle
{
    public interface IComprobanteDetalleAppService : IAsyncCrudAppService<ComprobanteDetalleDto, int, PagedComprobanteDetalleResultRequestDto, ComprobanteDetalleDto, ComprobanteDetalleDto>
    {
    }
}