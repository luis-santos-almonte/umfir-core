using Abp.Application.Services;
using Abp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Servicio de integración contable para generar asientos automáticos
    /// </summary>
    public class ContabilidadAppService : ApplicationService
    {
        private readonly IRepository<AsientoContable> _asientoRepository;
        private readonly IRepository<CuentaContable> _cuentaRepository;

        public ContabilidadAppService(
            IRepository<AsientoContable> asientoRepository,
            IRepository<CuentaContable> cuentaRepository)
        {
            _asientoRepository = asientoRepository;
            _cuentaRepository = cuentaRepository;
        }

        /// <summary>
        /// Genera asiento contable cuando se registra un pago de cita
        /// </summary>
        public async Task<AsientoContable> ContabilizarPagoCita(int citaId, decimal monto, string metodoPago)
        {
            // 1. Determinar cuentas según método de pago
            var cuentaCaja = await _cuentaRepository.FirstOrDefaultAsync(x => x.Codigo == "1.1.01.001"); // Caja
            var cuentaBanco = await _cuentaRepository.FirstOrDefaultAsync(x => x.Codigo == "1.1.02.001"); // Banco
            var cuentaIngreso = await _cuentaRepository.FirstOrDefaultAsync(x => x.Codigo == "4.1.01.001"); // Ingreso Consultas

            // 2. Crear asiento
            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsiento(),
                FechaAsiento = DateTime.Now,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = "RECIBO",
                NumeroDocumento = $"CITA-{citaId}",
                Concepto = $"Ingreso por consulta médica - Cita #{citaId}",
                OrigenModulo = "CITAS",
                OrigenId = citaId,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                TenantId = AbpSession.TenantId,
                Detalles = new List<DetalleAsiento>()
            };

            // 3. Agregar movimientos (Débito y Crédito)
            var cuentaDebito = metodoPago == "EFECTIVO" ? cuentaCaja : cuentaBanco;

            asiento.Detalles.Add(new DetalleAsiento
            {
                NumeroLinea = 1,
                CuentaContableId = cuentaDebito.Id,
                Debito = monto,
                Credito = 0,
                Descripcion = $"Pago recibido en {metodoPago}"
            });

            asiento.Detalles.Add(new DetalleAsiento
            {
                NumeroLinea = 2,
                CuentaContableId = cuentaIngreso.Id,
                Debito = 0,
                Credito = monto,
                Descripcion = "Ingreso por servicios médicos"
            });

            asiento.TotalDebito = monto;
            asiento.TotalCredito = monto;

            await _asientoRepository.InsertAsync(asiento);
            return asiento;
        }

        /// <summary>
        /// Genera asiento cuando se autoriza un servicio con seguro
        /// </summary>
        public async Task<AsientoContable> ContabilizarAutorizacionSeguro(
            int autorizacionId,
            int seguroId,
            decimal monto)
        {
            var cuentaCxC = await _cuentaRepository.FirstOrDefaultAsync(x =>
                x.Codigo == "1.2.01.001"); // Cuentas por Cobrar - Seguros

            var cuentaIngreso = await _cuentaRepository.FirstOrDefaultAsync(x =>
                x.Codigo == "4.1.01.002"); // Ingreso Terapias

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsiento(),
                FechaAsiento = DateTime.Now,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = "AUTORIZACION",
                NumeroDocumento = $"AUT-{autorizacionId}",
                Concepto = $"Facturación a seguro médico",
                OrigenModulo = "AUTORIZACIONES",
                OrigenId = autorizacionId,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                TenantId = AbpSession.TenantId,
                Detalles = new List<DetalleAsiento>
                {
                    new DetalleAsiento
                    {
                        NumeroLinea = 1,
                        CuentaContableId = cuentaCxC.Id,
                        Debito = monto,
                        Credito = 0,
                        Descripcion = "Cuenta por cobrar a seguro"
                    },
                    new DetalleAsiento
                    {
                        NumeroLinea = 2,
                        CuentaContableId = cuentaIngreso.Id,
                        Debito = 0,
                        Credito = monto,
                        Descripcion = "Ingreso devengado por terapia"
                    }
                },
                TotalDebito = monto,
                TotalCredito = monto
            };

            await _asientoRepository.InsertAsync(asiento);
            return asiento;
        }

        /// <summary>
        /// Genera número de asiento secuencial
        /// </summary>
        private async Task<string> GenerarNumeroAsiento()
        {
            var anio = DateTime.Now.Year;
            var ultimoAsiento = await _asientoRepository.GetAll()
                .OrderByDescending(a => a.Id)
                .FirstOrDefaultAsync();

            int siguiente = 1;
            if (ultimoAsiento != null && !string.IsNullOrEmpty(ultimoAsiento.NumeroAsiento))
            {
                var partes = ultimoAsiento.NumeroAsiento.Split('-');
                if (partes.Length >= 3 && int.TryParse(partes[2], out int numero))
                {
                    siguiente = numero + 1;
                }
            }

            return $"AS-{anio}-{siguiente:D5}";
        }
    }
}
