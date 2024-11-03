using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;

namespace UMFIR.Entidades.MotivoConsultaNs
{
    [AutoMapTo(typeof(MotivoConsulta))]

    public class MotivoConsultaDto : EntityDto<int>
    {
        public int IdPaciente { get; set; }
        public bool IndMovDolor { get; set; }

        public bool IndMovEdema { get; set; }

        public bool IndMovTrastornoDesarrollo { get; set; }

        public bool IndMovFaltaMovilidad { get; set; }

        public bool IndMovDificultaMarcha { get; set; }
        public String HistEnf_Act_Texto { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public string UserName { get; set; }
    }
}
