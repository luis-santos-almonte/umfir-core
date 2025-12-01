using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;

namespace UMFIR.Entidades.AutorizacionMedicaNs.Dto
{
    public class PagedAutorizarResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? fecha { get; set; }
        public DateTime? fechaFin { get; set; }
        public int? idPaciente { get; set; }
        public int? idDiagnostico { get; set; }
       
    }
}

