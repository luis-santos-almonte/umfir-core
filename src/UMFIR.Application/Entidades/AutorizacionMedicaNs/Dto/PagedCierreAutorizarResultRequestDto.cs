using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;

namespace UMFIR.Entidades.AutorizacionMedicaNs.Dto
{
    public class PagedCierreAutorizarResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? fecha { get; set; }
        public DateTime? fechaFin { get; set; }
        public int? idSeguro { get; set; }
        public List<AutorizacionMedicaDto> lAutorizacionMedica { get; set; }
    }
}

