using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System.Collections.Generic;
using UMFIR.Entidades.RepuestaNS;

namespace UMFIR.Entidades.ExamenFisicoNs.Dto
{
    [AutoMapTo(typeof(ExamenFisico))]
    public class ExamenFisicoDto : EntityDto<int>
    {
        public int IdPaciente { get; set; }
        public int IdPregunta { get; set; }
        public string Pregunta { get; set; }
        public ICollection<ExamenRespuesta> ExamenRespuesta { get; set; }
    }
}
