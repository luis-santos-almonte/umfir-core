using System.Collections.Generic;

namespace UMFIR.Entidades.ExamenFisicoNs.Dto
{
    public class GuardarRespuestaExamenFisicoInput
    {
        public int PacienteId { get; set; }
        public List<ExamenFisico> RespuestaExamenFisico { get; set; }
    }
}
