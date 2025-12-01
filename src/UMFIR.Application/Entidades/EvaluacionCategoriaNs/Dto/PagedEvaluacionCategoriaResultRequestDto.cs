using Abp.Application.Services.Dto;
using System;

namespace UMFIR.Entidades.EvaluacionCategoriaNs.Dto
{
    public class PagedEvaluacionCategoriaResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? fecha { get; set; }
    }
}

