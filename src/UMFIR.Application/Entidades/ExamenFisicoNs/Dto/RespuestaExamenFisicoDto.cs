using Abp.Application.Services.Dto;
using Abp.AutoMapper;

namespace UMFIR.Entidades.ExamenFisicoNs.Dto
{
    [AutoMapTo(typeof(RespuestaExamenFisico))]
    public class RespuestaExamenFisicoDto : EntityDto<int>
    {
        public int ExamenFisicoId { get; set; }
        public int PacienteId { get; set; }
        public string Pregunta { get; set; }
        public string RespuestaSeleccionada { get; set; }
        public string Comentarios { get; set; }
    }
}
