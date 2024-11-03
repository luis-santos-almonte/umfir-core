using Abp.Domain.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UMFIR.Entidades.CitaNs
{
    public interface ICitaManager : IDomainService
    {
        Task<List<Cita>> ObtenerListaCita(string filtro);
    }
}
