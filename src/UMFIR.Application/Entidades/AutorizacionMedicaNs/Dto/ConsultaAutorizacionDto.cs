using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using UMFIR.Entidades.AutorizacionMedicaNs;

namespace UMFIR.Entidades.PacienteNs.Dto
{
    [AutoMapTo(typeof(AutorizacionMedica))]
    public class ConsultaAutorizacionDto : EntityDto<int>
    {
        public string Identificacion { get; set; }
        public int IdPaciente { get; set; }
        public string NombresCompleto { get; set; }
        public int IdDiagnostico { get; set; }
        public int IdSeguro { get; set; }
        public string NombreSeguro { get; set; }
        public string numeroAfiliado { get; set; }

        public string Nss { get; set; }
        public string NoAutorizacion { get; set; }
        public string Tipomotivo { get; set; }
        public DateTime FechaTerapia { get; set; }
        public int IdAutorizacion { get; set; }
        public int Id { get; set; }
        public int Monto { get; set; }
        public string Estado { get; set; }
        public int? Lote { get; set; }
        public string Ncf { get; set; }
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
