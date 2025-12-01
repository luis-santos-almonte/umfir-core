using System;

namespace UMFIR.Entidades.CitaNs.Dto
{
    public class HorarioTerapiaDto
    {

        public DateTime Fecha { get; set; }
        public int Hora { get; set; }
        public int Minuto { get; set; }
        public string? UserTerapista { get; set; }
    }
}
