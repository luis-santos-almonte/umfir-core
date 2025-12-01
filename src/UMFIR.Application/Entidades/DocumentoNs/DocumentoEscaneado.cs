using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.DocumentoNs
{
    [Table("DocumentoEscaneado")]
    public class DocumentoEscaneado : FullAuditedEntity<int>, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        // FK al AppDocument (metadatos del fichero)
        public int? AppDocumentId { get; set; }

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; }

        [MaxLength(500)]
        public string OriginalFileName { get; set; }

        [MaxLength(100)]
        public string MimeType { get; set; }

        public long FileSize { get; set; }

        // Texto extraído bruto
        public string ExtractedText { get; set; }

        // Datos extraídos estructurados (JSON corto)
        public string ExtractedFieldsJson { get; set; }

        // Número de páginas (si aplica)
        public int PageCount { get; set; }

        // Estado del procesamiento (Pending, Processed, Error)
        [MaxLength(50)]
        public string EstadoProcesamiento { get; set; }

        // Mensaje de error si ocurrió
        [MaxLength(1000)]
        public string ErrorMessage { get; set; }

        // Opcional: relacion lógica con entidad paciente u otra
        public int? RelatedEntityId { get; set; }
        [MaxLength(100)]
        public string RelatedEntityType { get; set; }
    }
}