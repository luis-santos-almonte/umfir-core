using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
namespace UMFIR.Entidades.AntecedentePersonalNoPatologicoNs.Dto
{
    [AutoMapTo(typeof(AntecendetePersonalNoPatologico))]
    public class AntecendetePersonalNoPatologicoDto : EntityDto<int>
    {
        public int IdPaciente { get; set; }
        public string Alergias { get; set; }
        public string Cirugia { get; set; }
        public string Trauma { get; set; }
        public string Transfuciones { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public DateTime Fecha { get; set; }
        public string UserName { get; set; }

    }
}
