using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UMFIR.Entidades.AutorizacionMedicaNs
{
    [Table("AutorizacionMedica")]
    public class AutorizacionMedica : Entity<int>
    {
        public int IdPaciente { get; set; }
        public int IdSeguro { get; set; }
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
        public string Estado { get; set; }
        public int? Lote { get; set; }
        public string   Ncf { get; set; }
        public bool IndSel { get; set; }
        public string tipoEvento { get; set; }
        public bool esEventoLaboral { get; set; }
        public int? idSeguroCobertura { get; set; }
        public string numeroEventoLaboral { get; set; }
        public string empleadorNombre { get; set; }
        public string empleadorRNC { get; set; }

        public DateTime? fechaEvento { get; set; }
        public string descripcionEvento { get; set; }
        public bool autorizadoPorSRL { get; set; }
    }
}
