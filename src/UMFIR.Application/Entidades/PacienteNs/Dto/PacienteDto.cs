using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;

namespace UMFIR.Entidades.PacienteNs.Dto
{
    [AutoMapTo(typeof(Paciente))]
    public class PacienteDto : EntityDto<int>
    {
        public string Identificacion { get; set; }
        public string NombresCompleto { get; set; }
        public string Sexo { get; set; }
        public string TipoIdentificacion { get; set; }
        public DateTime FecNac { get; set; }

        public string Tutor { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }


        public string Direccion { get; set; }
        public string UserName { get; set; }

        public DateTime Fecha { get; set; }
        public int IdSeguro { get; set; }
        public int TenantId { get; set; }
        public string numeroAfiliado { get; set; }

        public string Nss { get; set; }
        public bool IsActive { get; set; }

    }

}
