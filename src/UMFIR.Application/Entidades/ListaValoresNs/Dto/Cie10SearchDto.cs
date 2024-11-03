using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFIR.Entidades.ListaValoresNs.Dto
{
    public class Cie10SearchDto
    {
        public string TipoLista { get; set; } = string.Empty; // Término de búsqueda
        public string Query { get; set; } = string.Empty; // Término de búsqueda
        public int PageNumber { get; set; } = 1; // Página actual
        public int PageSize { get; set; } = 20; // Tamaño de la página
    }
}
