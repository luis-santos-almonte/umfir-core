using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UMFIR.Entidades.MotivoConsultaNs;

namespace UMFIR.Entidades.AutorizacionMedicaNs
{
    [AutoMapTo(typeof(AutorizacionMedica))]
     public class AutorizacionMedicaDto : EntityDto<int>
     {
        public int IdPaciente { get; set; }
        public int IdDiagnostico { get; set; }
        public string NoAutorizacion { get; set; }
        public string Tipomotivo { get; set; }
        public string Descripcion { get; set; }
        public int Monto { get; set; }
        public DateTime FechaTerapia { get; set; }
        public int IdAutorizacion { get; set; }
        public int cantidadTerapia { get; set; }
        public int HoraTerapia { get; set; }
        public int MinutoTerapia { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
    
        public string UserName { get; set; }
    }
}
