using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;

namespace UMFIR.Entidades.ListaValoresNs.Dto
{
    public class PagedResultDto
    {
        public int TotalCount { get; set; }
        public IReadOnlyList<T> Items { get; set; }

        public PagedResultDto()
        {
            Items = Array.Empty<T>();
        }

        public PagedResultDto(int totalCount, IReadOnlyList<T> items)
        {
            TotalCount = totalCount;
            Items = items;
        }
    }
}
