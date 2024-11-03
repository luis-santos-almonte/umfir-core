using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;

namespace UMFIR.Entidades.AntecedentePersonalPatologicoNs.Dto
{
    [AutoMapTo(typeof(AntecendetePersonalPatologico))]
    public class AntecendetePersonalPatologicoDto : EntityDto<int>
    {
        public int IdPaciente { get; set; }
        public string Ninez { get; set; }
        public string Adolecencia { get; set; }
        public string Adultez { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public DateTime Fecha { get; set; }
        public string UserName { get; set; }

    }
}
