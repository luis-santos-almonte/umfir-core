using Abp.Domain.Repositories;
using Abp.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Entidades.Dir_ListaValoresNs;
using UMFIR.Entidades.DirListaValoresNs;

namespace UMFIR.Entidades.DirListaValoresRepository
{
    public class DirListaValoresManager : DomainService, IDirListaValoresManager
    {

        private readonly IRepository<Dir_ListaValores> _listaValoresRepository;

        public DirListaValoresManager(IRepository<Dir_ListaValores> listaValoresRepository)
        {
            _listaValoresRepository = listaValoresRepository;
        }

        public Task<List<Dir_ListaValores>> ObtenerListaListaValores(string filtro)
        {

            var result = new List<Dir_ListaValores>();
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
        public Task<List<Dir_ListaValores>> ObtenerListaValores(string filtro)
        {
            var result = new List<Dir_ListaValores>();
            if (filtro != null && filtro != "")
            {
                try
                {
                    result = _listaValoresRepository.GetAll()
                                             .Where(x => x.Tipolista.ToUpper() == filtro.ToUpper() ||
                                                x.codigo.ToUpper() == filtro.ToUpper() ||
                                                x.Descripcion.ToUpper() == filtro.ToUpper()
                                                )
                                             .OrderBy(x => x.Id)
                                             .ToList();
                }
                catch (Exception ex)
                {
                    Dir_ListaValores lista = new();
                    result = new List<Dir_ListaValores>();
                    result.Add(lista);
                }

            }

            return Task.FromResult(result);
        }
        public Task<List<Dir_ListaValores>> ObtenerListaValores(string tipo, string codigo)
        {
            var result = new List<Dir_ListaValores>();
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

    }
}
