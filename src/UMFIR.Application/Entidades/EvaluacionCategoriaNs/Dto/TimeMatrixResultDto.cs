using System.Collections.Generic;

namespace UMFIR.Entidades.EvaluacionCategoriaNs.Dto
{
    public class TimeMatrixResultDto
    {
        public string Cuadrante { get; set; }
        public string SubCuadrante { get; set; }
        public List<EvaluacionCategoriaDto> Aplicaciones { get; set; }
    }

    public class MatrixData
    {
        public List<Quadrant> Quadrants { get; set; }
    }

    public class Quadrant
    {
        public string Title { get; set; }
        public string Color { get; set; }
        public List<QuadrantItem> Items { get; set; }
    }

    public class QuadrantItem
    {
        public string Title { get; set; }
        public List<string> Apps { get; set; }
    }

}