using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;

namespace UMFIR.Entidades.CitaNs.Dto
{
    [AutoMapTo(typeof(Cita))]
    public class ConsultaCitaDto : EntityDto<int>
    {
        public int TenantId { get; set; }
        public string UserName { get; set; }

        public string NombreApellido { get; set; }

        public string Telefono { get; set; }
        public string Correo { get; set; }

        public string TipoCita { get; set; }
        public int? IdSeguro { get; set; }
        public string identificacion { get; set; }
        public int Hora { get; set; }
        public int Minuto { get; set; }
        public DateTime Fecha { get; set; }
        public int Id { get; set; }

        public int? idPaciente { get; set; }
        public string nss { get; set; }
        public int? monto { get; set; }
        public int? NumDiagTerapia { get; set; }
        public string? UserTerapista { get; set; }

        // Riesgo Laboral fields
        public bool EsRiesgoLaboral { get; set; }
        public string NumeroEventoLaboral { get; set; }
        public string EmpleadorNombre { get; set; }
        public string EmpleadorRNC { get; set; }
        public DateTime? FechaEventoLaboral { get; set; }
        public string DescripcionEventoLaboral { get; set; }
        public bool? AutorizadoPorSRL { get; set; }
        public int? IdSeguroRiesgoLaboral { get; set; }
    }

}
