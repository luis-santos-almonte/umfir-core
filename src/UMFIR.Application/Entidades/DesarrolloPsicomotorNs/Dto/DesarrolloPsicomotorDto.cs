using Abp.Application.Services.Dto;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.DesarrolloPsicomotorNs
{
    [Table("DesarrolloPsicomotor")]
    public class DesarrolloPsicomotorDto : EntityDto<int>
    {

        public int IdPaciente { get; set; }
        public string DesarrControlCefalico { get; set; }
        public string DesarrSonrisaSocial { get; set; }
        public string DesarrRolos { get; set; }
        public string DesarrControlTronco { get; set; }

        public string DesarrSedestacion { get; set; }
        public string DesarrCuatroPuntos { get; set; }
        public string DesarrGateo { get; set; }
        public string DesarrBipedestacion { get; set; }
        public string DesarrDeambulacionasistida { get; set; }
        public string DesarrDeambulacionIndependiente { get; set; }
        public string DesarrBisilabo { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public DateTime FechaCreacion { get; set; }

        public string UserName { get; set; }
    }
}
