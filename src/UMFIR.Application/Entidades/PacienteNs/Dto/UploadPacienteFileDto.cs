using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFIR.Entidades.PacienteNs.Dto
{
    public class UploadPacienteFileDto
    {
        public string PatientId { get; set; }
        public string FileName { get; set; }
        public string FileContent { get; set; } // Base64 string
    }
}
