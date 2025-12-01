using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;

namespace UMFIR.Entidades.DiagnosticoNs.Dto
{
    [AutoMapTo(typeof(Diagnostico))]
    public class DiagnosticoDto : EntityDto<int>
    {

        public int IdPaciente { get; set; }
        public bool IndMovDolor { get; set; }
        public bool IndMovEdema { get; set; }
        public bool IndMovTrastornoDesarrollo { get; set; }
        public bool IndMovFaltaMovilidad { get; set; }
        public bool IndMovDificultaMarcha { get; set; }
        public string HistEnf_Act_Texto { get; set; }
        public string Diagnosticos { get; set; }
        public string Procedimiento { get; set; }
        public string PlanAseguir { get; set; }
        public string TerapiaOcupacional { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaInicioTerapia { get; set; }
        public int HoraTerapia { get; set; }
        public int MinutoTerapia { get; set; }
        public int CantidadTerapia { get; set; }
        public int IntervaloTerapia { get; set; }

        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public string UserName { get; set; }
        public string? UserTerapista { get; set; }


    }
}
