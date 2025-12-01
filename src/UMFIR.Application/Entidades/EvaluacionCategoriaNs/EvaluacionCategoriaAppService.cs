using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.EvaluacionCategoriaNs.Dto;
using UMFIR.Entidades.EvalucacionCategoriaNs;

namespace UMFIR.Entidades.EvaluacionCategoriaNs
{

    [AbpAuthorize(PermissionNames.Pages_Pacientes)]
    public class EvaluacionCategoriaAppService : AsyncCrudAppService<EvaluacionCategoria, EvaluacionCategoriaDto, int, PagedEvaluacionCategoriaResultRequestDto, EvaluacionCategoriaDto, EvaluacionCategoriaDto>, IEvaluacionCategoriaAppService
    {
        private readonly IRepository<EvaluacionCategoria, int> _repository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public EvaluacionCategoriaAppService(
            IRepository<EvaluacionCategoria, int> repository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(repository)
        {
            _repository = repository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }


        public async Task<List<TimeMatrixResultDto>> GetTimeMatrixAnalysisAsync()
        {
            var evaluaciones = await _repository.GetAllListAsync();
            var timeMatrix = new List<TimeMatrixResultDto>();

            foreach (var evaluacion in evaluaciones)
            {
                var dto = ObjectMapper.Map<EvaluacionCategoriaDto>(evaluacion);

                // Determinar cuadrante principal
                if (evaluacion.rangonumerico == 4 /*&& evaluacion.promedioevaluacion >= 50*/)
                    dto.cuadrante = "Invertir";
                else if (evaluacion.rangonumerico == 3/* && evaluacion.promedioevaluacion < 50*/)
                    dto.cuadrante = "Tolerar";
                else if (evaluacion.rangonumerico == 2/*&& evaluacion.promedioevaluacion >= 50*/)
                    dto.cuadrante = "Migrar";
                else
                    dto.cuadrante = "Evaluar";

                // Determinar subcuadrante
                dto.subCuadrante = DeterminarSubCuadrante(evaluacion.promedioevaluacion, dto.cuadrante);

                // Agrupar en la matriz
                var cuadrante = timeMatrix.FirstOrDefault(x => x.Cuadrante == dto.cuadrante);
                if (cuadrante == null)
                {
                    cuadrante = new TimeMatrixResultDto
                    {
                        Cuadrante = dto.cuadrante,
                        Aplicaciones = new List<EvaluacionCategoriaDto>()
                    };
                    timeMatrix.Add(cuadrante);
                }
                cuadrante.Aplicaciones.Add(dto);
            }



            return timeMatrix;
        }

        private string DeterminarSubCuadrante(decimal promedio, string cuadrante)
        {
            var rangos = GetRangosSubCuadrante(cuadrante);

            if (promedio >= rangos.critico) return "Crítico";
            if (promedio >= rangos.alto) return "Alto";
            if (promedio >= rangos.medio) return "Medio";
            return "Bajo";
        }

        private (decimal critico, decimal alto, decimal medio) GetRangosSubCuadrante(string cuadrante)
        {
            switch (cuadrante)
            {
                case "Invertir":
                    return (57, 54, 51);
                case "Tolerar":
                    return (47, 44, 41);
                case "Migrar":
                    return (35, 32, 29);
                default: // No Urgente No Importante
                    return (23, 20, 17);
            }
        }
    }
}
