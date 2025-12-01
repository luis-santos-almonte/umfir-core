using Abp.Domain.Repositories;
using Abp.Domain.Services;
using Abp.EntityFrameworkCore.Uow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Entidades.ListaValoresNs;
using UMFIR.EntityFrameworkCore;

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
        public Task<List<ListaValores>> FlitrarListaValores(string tipo, string _descripcion)
        {
            var result = new List<ListaValores>();
            if ((tipo != null && tipo != "") && (_descripcion != null && _descripcion != ""))
            {

                result = _listaValoresRepository.GetAll()
                               .Where(x => x.Tipolista.ToUpper() == tipo.ToUpper() &&
                                     x.Descripcion.ToUpper().Contains(_descripcion.ToUpper()))
                               .OrderBy(x => x.Id)
                               .ToList();


            }

            return Task.FromResult(result);
        }
        public Task<List<ListaValores>> FlitrarLista(string tipo, string descripcion)
        {
            var result = new List<ListaValores>();
            if ((tipo != null && tipo != "") && (descripcion != null && descripcion != ""))
            {
                result = _listaValoresRepository.GetAll()
                                              .Where(x => x.Tipolista.ToUpper() == tipo.ToUpper() &&
                                                 x.Descripcion.ToUpper().Contains(descripcion.ToUpper())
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
                try
                {
                    var result1 = _listaValoresRepository.GetAll()
                                                                  .Where(x => x.Tipolista.ToUpper() == tipo.ToUpper() &&
                                                                     x.codigo.ToUpper() == codigo.ToUpper()
                                                                     )
                                                                  .Select(x => new { valor = x.valor }).ToList();
                    result = result1[0].valor;
                }
                catch (Exception ex)
                {

                    result = 0;
                }

            }

            return Task.FromResult(result);
        }
         
        // Método para ejecutar la función

    }
}
