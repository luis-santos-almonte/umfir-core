using Abp.Domain.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UMFIR.Entidades.ListaValoresNs
{
    public interface IListaValoresManager : IDomainService
    {
        Task<List<ListaValores>> ObtenerListaValores(string filtro);
        Task<List<ListaValores>> ObtenerListaValores(string tipo, string codigo);
        Task<List<ListaValores>> FlitrarListaValores(string tipo, string descripcion);
        Task<Int32> ObtenerListaValor(string tipo, string codigo);
        Task<List<ListaValores>> FlitrarLista(string tipo, string descripcion);
        
    }
}
