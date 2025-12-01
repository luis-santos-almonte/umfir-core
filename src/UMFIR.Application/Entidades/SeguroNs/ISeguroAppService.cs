using Abp.Application.Services;
using System.Threading.Tasks;
using UMFIR.Entidades.SeguroNs.Dto;

namespace UMFIR.Entidades.SeguroNs
{
    public interface ISeguroAppService : IAsyncCrudAppService<SeguroDto, int, PagedSeguroResultRequestDto, SeguroDto, SeguroDto>
    {
        Task<Seguros> getIdentificacion(string cIdentificacion);



    }
}
