using Abp.Application.Services.Dto;
using Abp.AutoMapper;

namespace UMFIR.Entidades.DiagnosticoNs.Dto
{
    [AutoMapTo(typeof(Diagnostico))]
    public class ConsultaDiagnosticoDto : EntityDto<int>
    {
        public int IdPaciente { get; set; }
        public int CantidadTerapia { get; set; }
        public System.DateTime FechaCreacion { get; set; }
        public string Diagnosticos { get; set; }
        public string Procedimiento { get; set; }
        public string PlanAseguir { get; set; }
        public string TerapiaOcupacional { get; set; }
        public int Id { get; set; }
        public string UserName { get; set; }

    }

}
