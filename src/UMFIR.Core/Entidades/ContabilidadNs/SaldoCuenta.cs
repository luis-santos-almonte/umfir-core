using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Entidad que almacena los saldos calculados de las cuentas contables por período
    /// </summary>
    [Table("SaldosCuenta")]
    public class SaldoCuenta : FullAuditedEntity<int>, IMayHaveTenant
    {
        /// <summary>
        /// Tenant Id para soporte multi-tenancy
        /// </summary>
        public int? TenantId { get; set; }

        /// <summary>
        /// ID de la cuenta contable
        /// </summary>
        [Required]
        public int CuentaContableId { get; set; }

        /// <summary>
        /// ID del período contable
        /// </summary>
        [Required]
        public int PeriodoContableId { get; set; }

        /// <summary>
        /// Saldo inicial del período
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoInicial { get; set; }

        /// <summary>
        /// Total de débitos del período
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDebitos { get; set; }

        /// <summary>
        /// Alias para TotalDebitos (compatibilidad)
        /// </summary>
        [NotMapped]
        public decimal Debitos
        {
            get => TotalDebitos;
            set => TotalDebitos = value;
        }

        /// <summary>
        /// Total de créditos del período
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCreditos { get; set; }

        /// <summary>
        /// Alias para TotalCreditos (compatibilidad)
        /// </summary>
        [NotMapped]
        public decimal Creditos
        {
            get => TotalCreditos;
            set => TotalCreditos = value;
        }

        /// <summary>
        /// Saldo final del período (calculado)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoFinal { get; set; }

        /// <summary>
        /// Saldo deudor (si SaldoFinal > 0 para cuentas deudoras)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoDeudor { get; set; }

        /// <summary>
        /// Saldo acreedor (si SaldoFinal > 0 para cuentas acreedoras)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoAcreedor { get; set; }

        /// <summary>
        /// Número de movimientos en el período
        /// </summary>
        public int NumeroMovimientos { get; set; }

        /// <summary>
        /// Fecha de último cálculo del saldo
        /// </summary>
        public DateTime FechaCalculo { get; set; }

        /// <summary>
        /// Indica si el saldo fue calculado en cierre
        /// </summary>
        public bool EsSaldoCierre { get; set; }

        /// <summary>
        /// Indica si el registro está activo
        /// </summary>
        public bool IsActive { get; set; } = true;

        // Navegación
        [ForeignKey("CuentaContableId")]
        public virtual CuentaContable CuentaContable { get; set; }

        [ForeignKey("PeriodoContableId")]
        public virtual PeriodoContable PeriodoContable { get; set; }

        public SaldoCuenta()
        {
            IsActive = true;
            FechaCalculo = DateTime.Now;
        }

        /// <summary>
        /// Calcula el saldo final basado en la naturaleza de la cuenta
        /// </summary>
        /// <param name="naturaleza">Naturaleza de la cuenta</param>
        public void CalcularSaldoFinal(NaturalezaCuenta naturaleza)
        {
            if (naturaleza == NaturalezaCuenta.Deudora)
            {
                // Activos, Gastos, Costos: aumentan por débito
                SaldoFinal = SaldoInicial + TotalDebitos - TotalCreditos;
                SaldoDeudor = SaldoFinal >= 0 ? SaldoFinal : 0;
                SaldoAcreedor = SaldoFinal < 0 ? Math.Abs(SaldoFinal) : 0;
            }
            else
            {
                // Pasivos, Patrimonio, Ingresos: aumentan por crédito
                SaldoFinal = SaldoInicial + TotalCreditos - TotalDebitos;
                SaldoAcreedor = SaldoFinal >= 0 ? SaldoFinal : 0;
                SaldoDeudor = SaldoFinal < 0 ? Math.Abs(SaldoFinal) : 0;
            }
            FechaCalculo = DateTime.Now;
        }

        /// <summary>
        /// Calcula y retorna el saldo final basado en la naturaleza de la cuenta asociada
        /// </summary>
        /// <returns>Saldo final calculado</returns>
        public decimal CalcularSaldoFinal()
        {
            if (CuentaContable != null)
            {
                CalcularSaldoFinal(CuentaContable.Naturaleza);
            }
            else
            {
                // Si no hay cuenta asociada, asumimos deudora por defecto
                SaldoFinal = SaldoInicial + TotalDebitos - TotalCreditos;
            }
            return SaldoFinal;
        }
    }
}
