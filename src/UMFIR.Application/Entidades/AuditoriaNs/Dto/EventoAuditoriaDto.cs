using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using UMFIR.Entidades.AuditoriaLogNs;

namespace UMFIR.Entidades.AuditoriaNs.Dto
{
    [AutoMapFrom(typeof(EventoAuditoria))]
    [AutoMapTo(typeof(EventoAuditoria))]
    public class EventoAuditoriaDto : EntityDto<long>
    {
        public string TipoEvento { get; set; }
        public string CategoriaEvento { get; set; }
        public string AccionEjecutada { get; set; }
        public string EntidadAfectada { get; set; }
        public int? EntidadId { get; set; }
        public string UsuarioId { get; set; }
        public string NombreUsuario { get; set; }
        public string RolUsuario { get; set; }
        public DateTime FechaEvento { get; set; }
        public string DireccionIP { get; set; }
        public string UserAgent { get; set; }
        public string SesionId { get; set; }
        public string ModuloSistema { get; set; }
        public string DescripcionEvento { get; set; }
        public string ValoresAnteriores { get; set; }
        public string ValoresNuevos { get; set; }
        public string MetadatosAdicionales { get; set; }
        public string NivelSeveridad { get; set; }
        public bool EsEventoCritico { get; set; }
        public bool RequiereInvestigacion { get; set; }
        public string MotivoAcceso { get; set; }
        public bool AccesoAutorizado { get; set; }
        public string JustificacionAcceso { get; set; }
        public string PacienteAfectado { get; set; }
        public bool ContieneInformacionSensible { get; set; }
        public string OrigenEvento { get; set; }
        public string VersionAplicacion { get; set; }
        public long? EventoPadreId { get; set; }
        public string CorrelacionId { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateEventoAuditoriaDto
    {
        public string TipoEvento { get; set; }
        public string CategoriaEvento { get; set; }
        public string AccionEjecutada { get; set; }
        public string EntidadAfectada { get; set; }
        public int? EntidadId { get; set; }
        public string ModuloSistema { get; set; }
        public string DescripcionEvento { get; set; }
        public string ValoresAnteriores { get; set; }
        public string ValoresNuevos { get; set; }
        public string MetadatosAdicionales { get; set; }
        public string NivelSeveridad { get; set; }
        public bool EsEventoCritico { get; set; }
        public string MotivoAcceso { get; set; }
        public string JustificacionAcceso { get; set; }
        public string PacienteAfectado { get; set; }
        public bool ContieneInformacionSensible { get; set; }
        public string OrigenEvento { get; set; }
        public long? EventoPadreId { get; set; }
        public string CorrelacionId { get; set; }
    }

    public class PagedEventoAuditoriaResultRequestDto : PagedResultRequestDto
    {
        public string TipoEvento { get; set; }
        public string CategoriaEvento { get; set; }
        public string AccionEjecutada { get; set; }
        public string UsuarioId { get; set; }
        public string ModuloSistema { get; set; }
        public string NivelSeveridad { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public bool? EsEventoCritico { get; set; }
        public bool? RequiereInvestigacion { get; set; }
        public string EntidadAfectada { get; set; }
    }
}
