using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.PacienteNs.Dto
{
    [Table("HistoriaClinicaPaciente")]
    public class HistoriaClinicaPaciente : Entity<int>
    {
        public int? IdPaciente { get; set; }
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; }
        public string Notas { get; set; }
    }
}
