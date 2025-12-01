using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ReclamosFacturacionNs
{
    [Table("ReclamoSeguro")]
    public class ReclamoSeguro : Entity<int>
    {
        public string NumeroReclamo { get; set; }
        public int PacienteId { get; set; }
        public int SeguroId { get; set; }
        public int? CitaId { get; set; }
        public int? PreautorizacionId { get; set; }
        public string TipoReclamo { get; set; } // Consulta, Procedimiento, Medicamentos, Emergencia
        public DateTime FechaServicio { get; set; }
        public DateTime FechaEnvioReclamo { get; set; }
        public string EstadoReclamo { get; set; } // Enviado, En Proceso, Aprobado, Rechazado, Pagado
        public decimal MontoReclamado { get; set; }
        public decimal? MontoAprobado { get; set; }
        public decimal? MontoPagado { get; set; }
        public decimal? MontoDeducible { get; set; }
        public decimal? MontoCopago { get; set; }
        public string DiagnosticoPrincipal { get; set; }
        public string DiagnosticosSecundarios { get; set; }
        public string ProcedimientosRealizados { get; set; } // JSON
        public string MedicoTratante { get; set; }
        public string CentroAtencion { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime? FechaRespuestaSeguro { get; set; }
        public string ObservacionesSeguro { get; set; }
        public string MotivoRechazo { get; set; }
        public string NumeroAutorizacionPago { get; set; }
        public DateTime? FechaPago { get; set; }
        public string FormaPago { get; set; } // Transferencia, Cheque, Efectivo
        public string NumeroReferenciaPago { get; set; }
        public bool RequiereDocumentacionAdicional { get; set; }
        public string DocumentosFaltantes { get; set; }
        public string NumeroLote { get; set; }
        public string FormatoEnvio { get; set; } // EDI, Portal, Email
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool IsActive { get; set; }
        public int TenantId { get; set; }
    }
}