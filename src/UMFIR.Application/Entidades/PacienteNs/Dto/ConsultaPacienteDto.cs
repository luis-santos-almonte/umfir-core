using Abp.Application.Services.Dto;
using Abp.AutoMapper;

namespace UMFIR.Entidades.PacienteNs.Dto
{
    [AutoMapTo(typeof(Paciente))]
    public class ConsultaPacienteDto : EntityDto<int>
    {
        public string Identificacion { get; set; }
        public string NombresCompleto { get; set; }
        public string Sexo { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Nss { get; set; }
        public int Id { get; set; }


    }

}
