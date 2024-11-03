using Abp.Domain.Repositories;
using Abp.Domain.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UMFIR.Entidades.CitaNs
{
    public class CitaManager : DomainService, ICitaManager
    {

        private readonly IRepository<Cita> _citaRepository;

        public CitaManager(IRepository<Cita> citaRepository)
        {
            _citaRepository = citaRepository;
        }

        public Task<List<Cita>> ObtenerListaCita(string filtro)
        {

            var result = new List<Cita>();
            if (filtro != null && filtro != "")
            {
                result = _citaRepository.GetAll()
                                              .Where(x => x.NombreApellido.ToUpper() == filtro.ToUpper())
                                              .OrderBy(x => x.Id)
                                              .ToList();
            }

            return Task.FromResult(result);
        }

    }
}
