using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Entidad que representa una cuenta del catálogo contable
    /// </summary>
    [Table("CuentasContables")]
    public class CuentaContable : FullAuditedEntity<int>, IMayHaveTenant
    {
        /// <summary>
        /// Tenant Id para soporte multi-tenancy
        /// </summary>
        public int? TenantId { get; set; }

        /// <summary>
        /// Código de la cuenta (formato jerárquico: 1.1.01.001)
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string Codigo { get; set; }

        /// <summary>
        /// Nombre de la cuenta
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Nombre { get; set; }

        /// <summary>
        /// Descripción detallada de la cuenta
        /// </summary>
        [MaxLength(500)]
        public string Descripcion { get; set; }

        /// <summary>
        /// ID de la cuenta padre (para jerarquía)
        /// </summary>
        public int? CuentaPadreId { get; set; }

        /// <summary>
        /// Tipo de cuenta según clasificación contable
        /// </summary>
        public TipoCuenta TipoCuenta { get; set; }

        /// <summary>
        /// Naturaleza de la cuenta (Deudora o Acreedora)
        /// </summary>
        public NaturalezaCuenta Naturaleza { get; set; }

        /// <summary>
        /// Nivel jerárquico de la cuenta (1=Mayor, 2=SubMayor, 3=Auxiliar, 4=Detalle)
        /// </summary>
        public int Nivel { get; set; }

        /// <summary>
        /// Indica si la cuenta permite movimientos (solo cuentas de último nivel)
        /// </summary>
        public bool PermiteMovimiento { get; set; }

        /// <summary>
        /// Indica si la cuenta se alimenta automáticamente desde otros módulos
        /// </summary>
        public bool EsIntegracionAutomatica { get; set; }

        /// <summary>
        /// Módulo que alimenta automáticamente esta cuenta
        /// </summary>
        [MaxLength(30)]
        public string ModuloOrigen { get; set; }

        /// <summary>
        /// Saldo inicial de la cuenta (para apertura de ejercicio)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoInicial { get; set; }

        /// <summary>
        /// Indica si requiere centro de costo
        /// </summary>
        public bool RequiereCentroCosto { get; set; }

        /// <summary>
        /// Indica si es una cuenta de cierre automático (Ingresos/Gastos)
        /// </summary>
        public bool EsCuentaCierre { get; set; }

        /// <summary>
        /// Código de la cuenta de cierre destino (para Ingresos/Gastos)
        /// </summary>
        [MaxLength(20)]
        public string CuentaCierreDestino { get; set; }

        /// <summary>
        /// Orden de presentación en reportes
        /// </summary>
        public int Orden { get; set; }

        /// <summary>
        /// Indica si el registro está activo
        /// </summary>
        public bool IsActive { get; set; } = true;

        // Navegación
        [ForeignKey("CuentaPadreId")]
        public virtual CuentaContable CuentaPadre { get; set; }

        public virtual ICollection<CuentaContable> CuentasHijas { get; set; }

        public virtual ICollection<DetalleAsiento> DetallesAsiento { get; set; }

        public virtual ICollection<SaldoCuenta> Saldos { get; set; }

        public CuentaContable()
        {
            CuentasHijas = new List<CuentaContable>();
            DetallesAsiento = new List<DetalleAsiento>();
            Saldos = new List<SaldoCuenta>();
            IsActive = true;
        }
    }

    /// <summary>
    /// Tipos de cuenta según clasificación contable NIIF
    /// </summary>
    public enum TipoCuenta
    {
        /// <summary>
        /// Cuentas de Activo (bienes y derechos)
        /// </summary>
        Activo = 1,

        /// <summary>
        /// Cuentas de Pasivo (obligaciones)
        /// </summary>
        Pasivo = 2,

        /// <summary>
        /// Cuentas de Patrimonio (capital)
        /// </summary>
        Patrimonio = 3,

        /// <summary>
        /// Cuentas de Ingresos
        /// </summary>
        Ingreso = 4,

        /// <summary>
        /// Cuentas de Gastos
        /// </summary>
        Gasto = 5,

        /// <summary>
        /// Cuentas de Costos de Ventas/Servicios
        /// </summary>
        CostosVentas = 6,

        /// <summary>
        /// Alias para Costos (compatibilidad)
        /// </summary>
        Costo = 6,

        /// <summary>
        /// Cuentas de Orden (memorando)
        /// </summary>
        Orden = 7
    }

    /// <summary>
    /// Naturaleza de las cuentas contables
    /// </summary>
    public enum NaturalezaCuenta
    {
        /// <summary>
        /// Aumenta por el Débito, disminuye por el Crédito
        /// </summary>
        Deudora = 1,

        /// <summary>
        /// Aumenta por el Crédito, disminuye por el Débito
        /// </summary>
        Acreedora = 2
    }
}
