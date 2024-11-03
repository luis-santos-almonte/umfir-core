using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
namespace UMFIR.Entidades.ListaValoresNs.Dto
{
    [AutoMap(typeof(ListaValores))]
    public class ListaValoresDto : EntityDto<int>
    {
        public string Tipolista { get; set; }
        public string codigo { get; set; }
        public string Descripcion { get; set; }
        public Int32 valor { get; set; }
        public bool IsActive { get; set; }
        public int Dir_ListaValoresId { get; set; }
    }
}
