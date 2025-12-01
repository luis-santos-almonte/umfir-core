using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFIR.Entidades.PacienteNs.Dto
{

    public class UploadFileResponseDto
    {
        public bool Success { get; set; }
        public string FileName { get; set; }
        public string OriginalName { get; set; }
        public string FileUrl { get; set; }
        public string FilePath { get; set; } // Ruta relativa para guardar en BD
        public long Size { get; set; }
        public string Message { get; set; }
    }
}
