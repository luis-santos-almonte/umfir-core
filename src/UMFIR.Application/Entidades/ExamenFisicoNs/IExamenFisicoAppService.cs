using Abp.Application.Services;
using UMFIR.Entidades.ExamenFisicoNs.Dto;

namespace MiProyecto.ExamenesFisicos
{

    public interface IExamenFisicoAppService : IAsyncCrudAppService<ExamenFisicoDto, int, PagedExamenFisicoResultRequestDto, ExamenFisicoDto, ExamenFisicoDto>
    {

    }
}