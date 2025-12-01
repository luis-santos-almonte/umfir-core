using System.Collections.Generic;

namespace UMFIR.Entidades.PacienteNs.Dto
{
    public class ExmanenFisicoCaracteristicaDto
    {
        public string Caracteristica { get; set; }
        public List<ExamenFisicoPacienteDto> ExamenFisicoPacienteDto { get; set; }
    }
}
