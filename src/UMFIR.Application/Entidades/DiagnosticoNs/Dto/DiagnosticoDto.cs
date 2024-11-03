using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UMFIR.Entidades.HabitosToxicoNs;

namespace UMFIR.Entidades.DiagnosticoNs.Dto
{
    [AutoMapTo(typeof(Diagnostico))]
    public class DiagnosticoDto : EntityDto<int> 
    {
        public int IdPaciente { get; set; }
        public string Diagnosticos { get; set; }
        public string Procedimiento { get; set; }
        public string PlanAseguir { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaInicioTerapia { get; set; }
        public int HoraTerapia { get; set; }
        public int MinutoTerapia { get; set; }
        public int CantidadTerapia { get; set; }
        public int IntervaloTerapia { get; set; }

        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public string UserName { get; set; }

    }
}
