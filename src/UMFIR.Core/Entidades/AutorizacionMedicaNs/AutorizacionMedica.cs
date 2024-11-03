using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.AutorizacionMedicaNs
{
    [Table("AutorizacionMedica")]
    public class AutorizacionMedica : Entity<int>
    {
        public int IdPaciente { get; set; }
        public string NoAutorizacion { get; set; }
        public int IdDiagnostico { get; set; }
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
