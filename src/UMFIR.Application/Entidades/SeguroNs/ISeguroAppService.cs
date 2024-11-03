using System.Threading.Tasks;
using Abp.Application.Services;
using UMFIR.Entidades.SeguroNs.Dto;

namespace UMFIR.Entidades.SeguroNs
{
    public interface ISeguroAppService : IAsyncCrudAppService<SeguroDto, int, PagedSeguroResultRequestDto, SeguroDto, SeguroDto>
    {
        Task<Seguros> getIdentificacion(string cIdentificacion);



    }
}
