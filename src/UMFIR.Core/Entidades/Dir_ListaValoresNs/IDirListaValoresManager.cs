using Abp.Domain.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMFIR.Entidades.Dir_ListaValoresNs;

namespace UMFIR.Entidades.DirListaValoresNs
{
    public interface IDirListaValoresManager : IDomainService
    {
        Task<List<Dir_ListaValores>> ObtenerListaValores(string filtro);
        Task<List<Dir_ListaValores>> ObtenerListaValores(string tipo, string codigo);
    }
}
