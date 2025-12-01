using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using UMFIR.Entidades.ElegibilidadBeneficios;

namespace UMFIR.Entidades.ElegibilidadBeneficiosNs.Dto
{
    [AutoMapFrom(typeof(ElegibilidadBeneficios.ElegibilidadBeneficios))]
    [AutoMapTo(typeof(ElegibilidadBeneficios.ElegibilidadBeneficios))]
    public class ElegibilidadBeneficiosDto : EntityDto<int>
    {
        public int PacienteId { get; set; }
        public int SeguroId { get; set; }
        public string NumeroPoliza { get; set; }
        public DateTime FechaVerificacion { get; set; }
        public string EstadoElegibilidad { get; set; }
        public decimal MontoCobertura { get; set; }
        public decimal MontoDeducible { get; set; }
        public decimal MontoCopagoConsulta { get; set; }
        public decimal MontoCopagoMedicamentos { get; set; }
        public string PlanCobertura { get; set; }
        public DateTime FechaInicioCobertura { get; set; }
        public DateTime? FechaFinCobertura { get; set; }
        public string TipoAfiliacion { get; set; }
        public string GrupoBeneficiario { get; set; }
        public string ServiciosCubiertos { get; set; }
        public string LimitacionesEspeciales { get; set; }
        public string ObservacionesElegibilidad { get; set; }
        public bool RequierePreautorizacion { get; set; }
        public string ProveedorPreferido { get; set; }
        public DateTime FechaUltimaActualizacion { get; set; }
        public bool IsActive { get; set; }

        // Propiedades de navegacion
        public string NombrePaciente { get; set; }
        public string NombreSeguro { get; set; }
    }

    public class CreateElegibilidadBeneficiosDto
    {
        public int PacienteId { get; set; }
        public int SeguroId { get; set; }
        public string NumeroPoliza { get; set; }
        public string EstadoElegibilidad { get; set; }
        public decimal MontoCobertura { get; set; }
        public decimal MontoDeducible { get; set; }
        public decimal MontoCopagoConsulta { get; set; }
        public decimal MontoCopagoMedicamentos { get; set; }
        public string PlanCobertura { get; set; }
        public DateTime FechaInicioCobertura { get; set; }
        public DateTime? FechaFinCobertura { get; set; }
        public string TipoAfiliacion { get; set; }
        public string GrupoBeneficiario { get; set; }
        public string ServiciosCubiertos { get; set; }
        public string LimitacionesEspeciales { get; set; }
        public string ObservacionesElegibilidad { get; set; }
        public bool RequierePreautorizacion { get; set; }
        public string ProveedorPreferido { get; set; }
    }

    public class PagedElegibilidadBeneficiosResultRequestDto : PagedResultRequestDto
    {
        public int? PacienteId { get; set; }
        public int? SeguroId { get; set; }
        public string EstadoElegibilidad { get; set; }
        public string TipoAfiliacion { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
    }
}
