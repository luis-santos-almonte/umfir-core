using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFIR.Entidades.PacienteNs
{
    [Table("AppDocuments")]
    public class AppDocument : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ModuleName { get; set; }

        [Required]
        [MaxLength(50)]
        public string Identifier { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; }

        [Required]
        [MaxLength(255)]
        public string OriginalFileName { get; set; }

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; }

        [MaxLength(100)]
        public string MimeType { get; set; }

        public long FileSize { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [MaxLength(50)]
        public string Category { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string Tags { get; set; }

        public int? RelatedEntityId { get; set; }

        [MaxLength(100)]
        public string RelatedEntityType { get; set; }
    }
}
