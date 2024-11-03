using Abp.Domain.Repositories;
using Abp.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Entidades.ListaValoresNs;

namespace UMFIR.Entidades.ListaValoresRepository
{
    public class ListaValoresManager : DomainService, IListaValoresManager
    {

        private readonly IRepository<ListaValores> _listaValoresRepository;

        public ListaValoresManager(IRepository<ListaValores> listaValoresRepository)
        {
            _listaValoresRepository = listaValoresRepository;
        }

        public Task<List<ListaValores>> ObtenerListaListaValores(string filtro)
        {

            var result = new List<ListaValores>();
            if (filtro != null && filtro != "")
            {
                result = _listaValoresRepository.GetAll()
                                              .Where(x => x.Tipolista.ToUpper() == filtro.ToUpper() ||
                                                 x.codigo.ToUpper() == filtro.ToUpper() ||
                                                 x.Descripcion.ToUpper() == filtro.ToUpper()
                                                 )
                                              .OrderBy(x => x.Id)
                                              .ToList();
            }

            return Task.FromResult(result);
        }
        public Task<List<ListaValores>> ObtenerListaValores(string filtro)
        {
            var result = new List<ListaValores>();
            if (filtro != null && filtro != "")
            {
                try
                {
                    result = _listaValoresRepository.GetAllIncluding()
                                             .Where(x => x.Tipolista.ToUpper() == filtro.ToUpper() ||
                                                x.codigo.ToUpper() == filtro.ToUpper() ||
                                                x.Descripcion.ToUpper() == filtro.ToUpper()
                                                )
                                             .OrderBy(x => x.Id)
                                             .ToList();
                }
                catch (Exception ex)
                {
                    ListaValores lista = new();
                    result = new List<ListaValores>();
                    result.Add(lista);
                }

            }

            return Task.FromResult(result);
        }
        public Task<List<ListaValores>> ObtenerListaValores(string tipo, string codigo)
        {
            var result = new List<ListaValores>();
            if ((tipo != null && tipo != "") && (codigo != null && codigo != ""))
            {
                result = _listaValoresRepository.GetAll()
                                              .Where(x => x.Tipolista.ToUpper() == tipo.ToUpper() &&
                                                 x.codigo.ToUpper() == codigo.ToUpper()
                                                 )
                                              .OrderBy(x => x.Id)
                                              .ToList();
            }

            return Task.FromResult(result);
        }
        public Task<List<ListaValores>> FlitrarListaValores(string tipo, string descripcion)
        {
            var result = new List<ListaValores>();
            if ((tipo != null && tipo != "") && (descripcion != null && descripcion != ""))
            {
                result = _listaValoresRepository.GetAll()
                                              .Where(x => x.Tipolista.ToUpper() == tipo.ToUpper() &&
                                                 x.Descripcion.ToUpper().Contains(descripcion.ToUpper())                                                 )
                                              .OrderBy(x => x.Id)
                                              .ToList();
            }

            return Task.FromResult(result);
        }
        public Task<List<ListaValores>> FlitrarLista(string tipo, string descripcion  )
        {
            var result = new List<ListaValores>();
            if ((tipo != null && tipo != "") && (descripcion != null && descripcion != ""))
            {
                result = _listaValoresRepository.GetAll()
                                              .Where(x => x.Tipolista.ToUpper() == tipo.ToUpper() &&
                                                 x.Descripcion.ToUpper().Contains(descripcion.ToUpper() )||
                                                 x.codigo.ToUpper().Contains(descripcion.ToUpper())
                                                 )
                                              .OrderBy(x => x.Id)
                                              .ToList();
            }

            return Task.FromResult(result);
        }
        public Task<Int32> ObtenerListaValor(string tipo, string codigo)
        {
            Int32 result = 0;
            if ((tipo != null && tipo != "") && (codigo != null && codigo != ""))
            {
                result = _listaValoresRepository.GetAll()
                                              .Where(x => x.Tipolista.ToUpper() == tipo.ToUpper() &&
                                                 x.codigo.ToUpper() == codigo.ToUpper()
                                                 )
                                              .OrderBy(x => x.Id).FirstOrDefault().valor;
            }

            return Task.FromResult(result);
        }
    }
}
