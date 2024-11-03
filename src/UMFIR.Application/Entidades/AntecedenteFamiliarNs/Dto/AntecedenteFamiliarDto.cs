using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using UMFIR.Entidades.AntecedentHeredoFamiliarNs;

namespace UMFIR.Entidades.AntecedenteFamiliarNs
{
    [AutoMapTo(typeof(AntecedenteFamiliar))]
    public class AntecedenteFamiliarDto : EntityDto<int>
    {
        public int IdPaciente { get; set; }
        public string Padre { get; set; }
        public string Madre { get; set; }
        public string Hermanos { get; set; }
        public string Hijos { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public string UserName { get; set; }
        public bool IsActive { get; set; }
    }
}
