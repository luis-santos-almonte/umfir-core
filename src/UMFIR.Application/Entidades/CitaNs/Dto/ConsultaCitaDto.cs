using Abp.Application.Services.Dto;
using Abp.AutoMapper;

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
       public string MotivoCita { get; set; }
        public int Id { get; set; }


    }

}
