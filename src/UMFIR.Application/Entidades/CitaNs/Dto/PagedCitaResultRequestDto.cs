using Abp.Application.Services.Dto;
using System;

namespace UMFIR.Entidades.CitaNs.Dto
{
    public class PagedCitaResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? fecha { get; set; }
    }
}

