using Abp.Application.Services.Dto;
using Abp.AutoMapper;

namespace UMFIR.Entidades.PacienteNs.Dto
{
    [AutoMapTo(typeof(ExamenFisicoPaciente))]
    public class ExamenFisicoPacienteDto : EntityDto<int>
    {

        public int? idPaciente { get; set; }
        public string Pregunta { get; set; }
        public string Respuesta1 { get; set; }
        public string Respuesta2 { get; set; }
        public string Respuesta3 { get; set; }
        public string Respuesta4 { get; set; }
        public string Respuesta5 { get; set; }
        public string Comentarios { get; set; }
        public string Caracteristica { get; set; }
        public string Especialidad { get; set; }
        public int Orden { get; set; }
        public bool IsActive { get; set; }
        public int ordengrupo { get; set; }
        public string TipoPersona { get; set; }
        public string respuestaseleccionada { get; set; }
    }

}
