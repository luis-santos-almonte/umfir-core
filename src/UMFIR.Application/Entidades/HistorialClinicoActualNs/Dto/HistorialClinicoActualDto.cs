using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;

namespace UMFIR.Entidades.HistorialClinicoActualNs.Dto
{
    [AutoMapTo(typeof(HistorialClinicoActual))]

    public class HistorialClinicoActualDto : EntityDto<int>
    {

        public int IdPaciente { get; set; }
        public string MotivoConsulta { get; set; }
        public string EnfermedadActual { get; set; }

        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public string UserName { get; set; }
        public bool IsActive { get; set; }
    }
}
