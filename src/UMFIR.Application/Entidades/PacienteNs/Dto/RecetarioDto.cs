using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;

namespace UMFIR.Entidades.PacienteNs.Dto
{
    [AutoMapTo(typeof(Recetario))]
    public class RecetarioDto : EntityDto<int>
    {
        public int? IdPaciente { get; set; }
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; }
        public string Notas { get; set; }
    }
}
