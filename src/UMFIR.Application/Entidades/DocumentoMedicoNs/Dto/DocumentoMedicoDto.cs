using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using UMFIR.Entidades.GestionDocumentalNs;

namespace UMFIR.Entidades.DocumentoMedicoNs.Dto
{
    [AutoMapFrom(typeof(DocumentoMedico))]
    [AutoMapTo(typeof(DocumentoMedico))]
    public class DocumentoMedicoDto : EntityDto<int>
    {
        public string CodigoDocumento { get; set; }
        public int? PacienteId { get; set; }
        public int? CitaId { get; set; }
        public int? ReclamoSeguroId { get; set; }
        public string TipoDocumento { get; set; }
        public string Categoria { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string RutaArchivo { get; set; }
        public string NombreArchivo { get; set; }
        public string ExtensionArchivo { get; set; }
        public long TamanoArchivo { get; set; }
        public string MimeType { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaDocumento { get; set; }
        public string CreadoPor { get; set; }
        public string MedicoResponsable { get; set; }
        public string NivelConfidencialidad { get; set; }
        public bool RequiereAutorizacion { get; set; }
        public string AutorizadoPor { get; set; }
        public DateTime? FechaAutorizacion { get; set; }
        public string EstadoDocumento { get; set; }
        public bool EsFirmadoDigitalmente { get; set; }
        public int Version { get; set; }
        public int? DocumentoPadreId { get; set; }
        public string Etiquetas { get; set; }
        public bool EsArchivado { get; set; }
        public DateTime? FechaArchivado { get; set; }
        public string UbicacionFisica { get; set; }
        public int ContadorAccesos { get; set; }
        public bool IsActive { get; set; }

        // Propiedades de navegacion
        public string NombrePaciente { get; set; }
    }

    public class CreateDocumentoMedicoDto
    {
        public int? PacienteId { get; set; }
        public int? CitaId { get; set; }
        public int? ReclamoSeguroId { get; set; }
        public string TipoDocumento { get; set; }
        public string Categoria { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string RutaArchivo { get; set; }
        public string NombreArchivo { get; set; }
        public string ExtensionArchivo { get; set; }
        public long TamanoArchivo { get; set; }
        public string MimeType { get; set; }
        public DateTime? FechaDocumento { get; set; }
        public string MedicoResponsable { get; set; }
        public string NivelConfidencialidad { get; set; }
        public bool RequiereAutorizacion { get; set; }
        public string Etiquetas { get; set; }
        public string UbicacionFisica { get; set; }
    }

    public class PagedDocumentoMedicoResultRequestDto : PagedResultRequestDto
    {
        public int? PacienteId { get; set; }
        public int? CitaId { get; set; }
        public string TipoDocumento { get; set; }
        public string Categoria { get; set; }
        public string EstadoDocumento { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public string NivelConfidencialidad { get; set; }
        public bool? EsArchivado { get; set; }
    }
}
