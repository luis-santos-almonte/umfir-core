using Abp.Application.Services;
using Abp.Dependency;
using Abp.Domain.Repositories;
using System.Threading.Tasks;
using UMFIR.Entidades.PreguntasNs;
using UMFIR.Entidades.RepuestaNS;
using UMFIR.Entidades.TemasNs;

namespace UMFIR.EntityFrameworkCore.CustomRepositories
{
    public class TemasRepository : ApplicationService, ITemasRepository, ITransientDependency
    {
        private readonly IRepository<Tema> _temaRepository;
        private readonly IRepository<Pregunta> _preguntaRepository;
        private readonly IRepository<ExamenRespuesta> _respuestaRepository;

        public TemasRepository(
            IRepository<Tema> temaRepository,
             IRepository<Pregunta> preguntaRepository,
             IRepository<ExamenRespuesta> respuestaRepository)
        {
            _temaRepository = temaRepository;
            _preguntaRepository = preguntaRepository;
            _respuestaRepository = respuestaRepository;
        }
        public async Task<Tema> CrearTemaAsync(Tema input)
        {
            return await _temaRepository.InsertAsync(input);
        }

        public async Task<Tema> ObtenerTemaAsync(int id)
        {
            return await _temaRepository.GetAsync(id);
        }

        public async Task<Tema> ActualizarTemaAsync(int id, Tema input)
        {
            var tema = await _temaRepository.GetAsync(id);
            ObjectMapper.Map(input, tema);
            return await _temaRepository.UpdateAsync(tema);
        }

        public async Task EliminarTemaAsync(int id)
        {
            await _temaRepository.DeleteAsync(id);
        }

    }
}
