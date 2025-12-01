using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFIR.Entidades.DocumentoNs
{
    public class MedicalRecord
    {
        public string Fecha { get; set; } = "";
        public string NombrePaciente { get; set; } = "";
        public string ApellidosPaciente { get; set; } = "";
        public string NSS { get; set; } = "";
        public string NumeroAutorizacion { get; set; } = "";
        public string ValorReclamado { get; set; } = "";
        public string ValorPdss { get; set; } = "";
        public string Cedula { get; set; } = "";

        // Nuevas propiedades
        public string SourceFile { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
        public string RawText { get; set; } = "";
        public Dictionary<string, string> PdfMetadata { get; set; } = new Dictionary<string, string>();
        public int PageCount { get; set; } = 0;

        /// <summary>
        /// Calcula el porcentaje de campos completados
        /// </summary>
        public double CompletionPercentage
        {
            get
            {
                var fields = new[] {  NumeroAutorizacion, Fecha, NombrePaciente,ApellidosPaciente,
                                   NSS, Cedula,  ValorReclamado, ValorPdss };
                int completed = fields.Count(f => !string.IsNullOrWhiteSpace(f));
                return (double)completed / fields.Length * 100;
            }
        }
    }

}
