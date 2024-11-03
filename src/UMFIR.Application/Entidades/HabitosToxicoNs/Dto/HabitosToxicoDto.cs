using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;

namespace UMFIR.Entidades.HabitosToxicoNs.Dto
{
    [AutoMapTo(typeof(HabitosToxico))]
    public class HabitosToxicoDto : EntityDto<int>
    {
        public int IdPaciente { get; set; }
        public string TipoHabitoTexico { get; set; }
        public string HabitoToxico { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public string UserName { get; set; }
    }
}
