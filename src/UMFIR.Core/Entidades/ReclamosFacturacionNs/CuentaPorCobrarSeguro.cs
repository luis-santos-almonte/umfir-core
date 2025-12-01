using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ReclamosFacturacionNs
{
    [Table("CuentaPorCobrarSeguro")]
    public class CuentaPorCobrarSeguro : Entity<int>
    {
        public int ReclamoSeguroId { get; set; }
        public int PacienteId { get; set; }
        public int SeguroId { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime FechaFactura { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal MontoOriginal { get; set; }
        public decimal MontoAdeudado { get; set; }
        public decimal MontoPagado { get; set; }
        public string EstadoCuenta { get; set; } // Pendiente, Vencida, Pagada, En Cobranza
        public int DiasVencimiento { get; set; }
        public string RangoAntiguedad { get; set; } // 0-30, 31-60, 61-90, 91+
        public string TipoPagador { get; set; } // Seguro, Paciente, Mixto
        public string ContactoCobranza { get; set; }
        public DateTime? UltimaGestionCobranza { get; set; }
        public string AccionCobranza { get; set; }
        public string ObservacionesCobranza { get; set; }
        public bool EnProcesoLegal { get; set; }
        public string AgenciaCobranza { get; set; }
        public decimal? ComisionCobranza { get; set; }
        public bool RequiereAtencionEspecial { get; set; }
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public bool IsActive { get; set; }
        public int TenantId { get; set; }
    }
}