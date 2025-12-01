using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.GestionDocumentalNs
{
    [Table("DocumentoMedico")]
    public class DocumentoMedico : Entity<int>
    {
        public string CodigoDocumento { get; set; }
        public int? PacienteId { get; set; }
        public int? CitaId { get; set; }
        public int? ReclamoSeguroId { get; set; }
        public string TipoDocumento { get; set; } // Historia Clinica, Receta, Examen, Autorizacion, Reporte, etc.
        public string Categoria { get; set; } // Clinico, Administrativo, Legal, Financiero
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string RutaArchivo { get; set; }
        public string NombreArchivo { get; set; }
        public string ExtensionArchivo { get; set; }
        public long TamanoArchivo { get; set; }
        public string MimeType { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaDocumento { get; set; } // Fecha del contenido del documento
        public string CreadoPor { get; set; }
        public string MedicoResponsable { get; set; }
        public string NivelConfidencialidad { get; set; } // Publico, Restringido, Confidencial, Secreto
        public bool RequiereAutorizacion { get; set; }
        public string AutorizadoPor { get; set; }
        public DateTime? FechaAutorizacion { get; set; }
        public string EstadoDocumento { get; set; } // Borrador, Firmado, Aprobado, Archivado
        public bool EsFirmadoDigitalmente { get; set; }
        public string FirmaDigital { get; set; }
        public string ChecksumDocumento { get; set; }
        public int Version { get; set; }
        public int? DocumentoPadreId { get; set; }
        public string Etiquetas { get; set; } // JSON
        public string MetadatosAdicionales { get; set; } // JSON
        public DateTime? FechaRetencion { get; set; }
        public string PoliticaRetencion { get; set; }
        public bool EsArchivado { get; set; }
        public DateTime? FechaArchivado { get; set; }
        public string UbicacionFisica { get; set; }
        public string CodigoBarras { get; set; }
        public string QRCode { get; set; }
        public string IndiceTexto { get; set; } // Para búsquedas full-text
        public DateTime? FechaUltimoAcceso { get; set; }
        public int ContadorAccesos { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool IsActive { get; set; }
        public int TenantId { get; set; }
    }
}