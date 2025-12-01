using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Entidades.ContabilidadNs.Dto;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Servicio de integración para generar asientos contables desde otros módulos
    /// </summary>
    public class ContabilidadIntegracionService : IContabilidadIntegracionService
    {
        private readonly IRepository<AsientoContable> _asientoRepository;
        private readonly IRepository<CuentaContable> _cuentaRepository;
        private readonly IRepository<PeriodoContable> _periodoRepository;
        private readonly IRepository<ConfiguracionContable> _configRepository;
        private readonly IAbpSession _abpSession;

        public ContabilidadIntegracionService(
            IRepository<AsientoContable> asientoRepository,
            IRepository<CuentaContable> cuentaRepository,
            IRepository<PeriodoContable> periodoRepository,
            IRepository<ConfiguracionContable> configRepository,
            IAbpSession abpSession)
        {
            _asientoRepository = asientoRepository;
            _cuentaRepository = cuentaRepository;
            _periodoRepository = periodoRepository;
            _configRepository = configRepository;
            _abpSession = abpSession;
        }

        #region Citas

        public async Task<AsientoContableDto> ContabilizarPagoCitaAsync(
            int citaId,
            decimal monto,
            string metodoPago,
            string tipoCita,
            string pacienteNombre)
        {
            // Obtener cuentas de configuración
            var cuentaCajaId = await ObtenerCuentaIdAsync(
                metodoPago == "EFECTIVO" ? "1.1.01.001" : "1.1.01.003");

            var cuentaIngresoId = await ObtenerCuentaIdAsync(
                tipoCita == "TERAPIA" ? "4.1.01.002" : "4.1.01.001");

            if (!cuentaCajaId.HasValue || !cuentaIngresoId.HasValue)
                return null; // Módulo no configurado

            var periodo = await ObtenerPeriodoActualAsync();
            if (periodo == null) return null;

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = DateTime.Today,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Recibo,
                NumeroDocumento = $"CITA-{citaId}",
                Concepto = $"Ingreso por {tipoCita.ToLower()} - {pacienteNombre}",
                OrigenModulo = OrigenModuloContable.Citas,
                OrigenId = citaId,
                TotalDebito = monto,
                TotalCredito = monto,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = periodo.Id,
                TenantId = _abpSession.TenantId,
                IsActive = true,
                Detalles = new List<DetalleAsiento>
                {
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaCajaId.Value,
                        NumeroLinea = 1,
                        Debito = monto,
                        Credito = 0,
                        Descripcion = $"Pago recibido en {metodoPago.ToLower()}",
                        TipoTercero = TipoTerceroContable.Paciente,
                        NombreTercero = pacienteNombre,
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    },
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaIngresoId.Value,
                        NumeroLinea = 2,
                        Debito = 0,
                        Credito = monto,
                        Descripcion = $"Ingreso por {tipoCita.ToLower()}",
                        TipoTercero = TipoTerceroContable.Paciente,
                        NombreTercero = pacienteNombre,
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    }
                }
            };

            await _asientoRepository.InsertAsync(asiento);
            return MapToDto(asiento);
        }

        #endregion

        #region Autorizaciones Médicas

        public async Task<AsientoContableDto> ContabilizarAutorizacionSeguroAsync(
            int autorizacionId,
            int seguroId,
            string seguroNombre,
            decimal monto,
            string tipoServicio,
            bool esRiesgoLaboral = false)
        {
            var cuentaCxCId = await ObtenerCuentaIdAsync(
                esRiesgoLaboral ? "1.1.02.004" : "1.1.02.002");

            var cuentaIngresoId = await ObtenerCuentaIdAsync(
                esRiesgoLaboral ? "4.1.01.004" : "4.1.01.002");

            if (!cuentaCxCId.HasValue || !cuentaIngresoId.HasValue)
                return null;

            var periodo = await ObtenerPeriodoActualAsync();
            if (periodo == null) return null;

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = DateTime.Today,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Autorizacion,
                NumeroDocumento = $"AUT-{autorizacionId}",
                Concepto = $"Facturación a {seguroNombre} por {tipoServicio.ToLower()}",
                OrigenModulo = OrigenModuloContable.Autorizaciones,
                OrigenId = autorizacionId,
                TotalDebito = monto,
                TotalCredito = monto,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = periodo.Id,
                TenantId = _abpSession.TenantId,
                IsActive = true,
                Detalles = new List<DetalleAsiento>
                {
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaCxCId.Value,
                        NumeroLinea = 1,
                        Debito = monto,
                        Credito = 0,
                        Descripcion = $"CxC {seguroNombre}",
                        TerceroId = seguroId,
                        TipoTercero = TipoTerceroContable.Seguro,
                        NombreTercero = seguroNombre,
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    },
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaIngresoId.Value,
                        NumeroLinea = 2,
                        Debito = 0,
                        Credito = monto,
                        Descripcion = $"Ingreso por {tipoServicio.ToLower()}",
                        TerceroId = seguroId,
                        TipoTercero = TipoTerceroContable.Seguro,
                        NombreTercero = seguroNombre,
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    }
                }
            };

            await _asientoRepository.InsertAsync(asiento);
            return MapToDto(asiento);
        }

        #endregion

        #region Pagos de Seguros

        public async Task<AsientoContableDto> ContabilizarCobroSeguroAsync(
            int pagoId,
            int autorizacionId,
            int seguroId,
            string seguroNombre,
            decimal monto,
            string referencia)
        {
            var cuentaBancoId = await ObtenerCuentaIdAsync("1.1.01.003");
            var cuentaCxCId = await ObtenerCuentaIdAsync("1.1.02.002");

            if (!cuentaBancoId.HasValue || !cuentaCxCId.HasValue)
                return null;

            var periodo = await ObtenerPeriodoActualAsync();
            if (periodo == null) return null;

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = DateTime.Today,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Pago,
                NumeroDocumento = referencia ?? $"PAGO-{pagoId}",
                Concepto = $"Cobro de {seguroNombre} - Aut. {autorizacionId}",
                OrigenModulo = OrigenModuloContable.PagosSeguro,
                OrigenId = pagoId,
                OrigenReferencia = $"AUT-{autorizacionId}",
                TotalDebito = monto,
                TotalCredito = monto,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = periodo.Id,
                TenantId = _abpSession.TenantId,
                IsActive = true,
                Detalles = new List<DetalleAsiento>
                {
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaBancoId.Value,
                        NumeroLinea = 1,
                        Debito = monto,
                        Credito = 0,
                        Descripcion = $"Depósito de {seguroNombre}",
                        TerceroId = seguroId,
                        TipoTercero = TipoTerceroContable.Seguro,
                        NombreTercero = seguroNombre,
                        DocumentoReferencia = referencia,
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    },
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaCxCId.Value,
                        NumeroLinea = 2,
                        Debito = 0,
                        Credito = monto,
                        Descripcion = $"Cancelación CxC {seguroNombre}",
                        TerceroId = seguroId,
                        TipoTercero = TipoTerceroContable.Seguro,
                        NombreTercero = seguroNombre,
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    }
                }
            };

            await _asientoRepository.InsertAsync(asiento);
            return MapToDto(asiento);
        }

        #endregion

        #region Nómina

        public async Task<AsientoContableDto> ContabilizarNominaAsync(
            string periodoNomina,
            decimal totalSueldos,
            decimal totalHorasExtras,
            decimal totalBonificaciones,
            decimal totalAportePatronalAFP,
            decimal totalAportePatronalSFS,
            decimal totalAportePatronalARL,
            decimal totalDeduccionesEmpleado,
            decimal totalNetoAPagar)
        {
            var periodo = await ObtenerPeriodoActualAsync();
            if (periodo == null) return null;

            var detalles = new List<DetalleAsiento>();
            int linea = 1;

            // Débitos (Gastos)
            var cuentaSueldosId = await ObtenerCuentaIdAsync("5.1.01.001");
            if (cuentaSueldosId.HasValue && totalSueldos > 0)
            {
                detalles.Add(new DetalleAsiento
                {
                    CuentaContableId = cuentaSueldosId.Value,
                    NumeroLinea = linea++,
                    Debito = totalSueldos,
                    Descripcion = "Sueldos y Salarios",
                    TenantId = _abpSession.TenantId,
                    IsActive = true
                });
            }

            if (totalHorasExtras > 0)
            {
                var cuentaHEId = await ObtenerCuentaIdAsync("5.1.01.002");
                if (cuentaHEId.HasValue)
                {
                    detalles.Add(new DetalleAsiento
                    {
                        CuentaContableId = cuentaHEId.Value,
                        NumeroLinea = linea++,
                        Debito = totalHorasExtras,
                        Descripcion = "Horas Extras",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    });
                }
            }

            if (totalBonificaciones > 0)
            {
                var cuentaBonifId = await ObtenerCuentaIdAsync("5.1.01.003");
                if (cuentaBonifId.HasValue)
                {
                    detalles.Add(new DetalleAsiento
                    {
                        CuentaContableId = cuentaBonifId.Value,
                        NumeroLinea = linea++,
                        Debito = totalBonificaciones,
                        Descripcion = "Bonificaciones",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    });
                }
            }

            // Aportes Patronales
            if (totalAportePatronalAFP > 0)
            {
                var cuentaAFPGastoId = await ObtenerCuentaIdAsync("5.1.01.006");
                if (cuentaAFPGastoId.HasValue)
                {
                    detalles.Add(new DetalleAsiento
                    {
                        CuentaContableId = cuentaAFPGastoId.Value,
                        NumeroLinea = linea++,
                        Debito = totalAportePatronalAFP,
                        Descripcion = "Aporte Patronal AFP",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    });
                }
            }

            if (totalAportePatronalSFS > 0)
            {
                var cuentaSFSGastoId = await ObtenerCuentaIdAsync("5.1.01.007");
                if (cuentaSFSGastoId.HasValue)
                {
                    detalles.Add(new DetalleAsiento
                    {
                        CuentaContableId = cuentaSFSGastoId.Value,
                        NumeroLinea = linea++,
                        Debito = totalAportePatronalSFS,
                        Descripcion = "Aporte Patronal SFS",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    });
                }
            }

            if (totalAportePatronalARL > 0)
            {
                var cuentaARLGastoId = await ObtenerCuentaIdAsync("5.1.01.008");
                if (cuentaARLGastoId.HasValue)
                {
                    detalles.Add(new DetalleAsiento
                    {
                        CuentaContableId = cuentaARLGastoId.Value,
                        NumeroLinea = linea++,
                        Debito = totalAportePatronalARL,
                        Descripcion = "Aporte Patronal ARL",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    });
                }
            }

            // Créditos (Pasivos)
            var cuentaSueldosPagarId = await ObtenerCuentaIdAsync("2.1.02.001");
            if (cuentaSueldosPagarId.HasValue)
            {
                detalles.Add(new DetalleAsiento
                {
                    CuentaContableId = cuentaSueldosPagarId.Value,
                    NumeroLinea = linea++,
                    Credito = totalNetoAPagar,
                    Descripcion = "Sueldos por Pagar",
                    TenantId = _abpSession.TenantId,
                    IsActive = true
                });
            }

            // Pasivos por aportes
            if (totalAportePatronalAFP > 0 || totalDeduccionesEmpleado > 0)
            {
                var cuentaAFPPagarId = await ObtenerCuentaIdAsync("2.1.02.002");
                if (cuentaAFPPagarId.HasValue)
                {
                    detalles.Add(new DetalleAsiento
                    {
                        CuentaContableId = cuentaAFPPagarId.Value,
                        NumeroLinea = linea++,
                        Credito = totalAportePatronalAFP + (totalDeduccionesEmpleado * 0.35m), // Aproximado
                        Descripcion = "AFP por Pagar",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    });
                }
            }

            var totalDebito = detalles.Sum(d => d.Debito);
            var totalCredito = detalles.Sum(d => d.Credito);

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = DateTime.Today,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Nomina,
                NumeroDocumento = $"NOM-{periodoNomina}",
                Concepto = $"Provisión de nómina período {periodoNomina}",
                OrigenModulo = OrigenModuloContable.Nomina,
                OrigenReferencia = periodoNomina,
                TotalDebito = totalDebito,
                TotalCredito = totalCredito,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = periodo.Id,
                TenantId = _abpSession.TenantId,
                IsActive = true,
                Detalles = detalles
            };

            await _asientoRepository.InsertAsync(asiento);
            return MapToDto(asiento);
        }

        public async Task<AsientoContableDto> ContabilizarPagoNominaAsync(
            string periodoNomina,
            decimal montoPagado,
            string metodoPago)
        {
            var cuentaBancoId = await ObtenerCuentaIdAsync("1.1.01.003");
            var cuentaSueldosPagarId = await ObtenerCuentaIdAsync("2.1.02.001");

            if (!cuentaBancoId.HasValue || !cuentaSueldosPagarId.HasValue)
                return null;

            var periodo = await ObtenerPeriodoActualAsync();
            if (periodo == null) return null;

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = DateTime.Today,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Pago,
                NumeroDocumento = $"PAGO-NOM-{periodoNomina}",
                Concepto = $"Pago de nómina período {periodoNomina}",
                OrigenModulo = OrigenModuloContable.Nomina,
                OrigenReferencia = periodoNomina,
                TotalDebito = montoPagado,
                TotalCredito = montoPagado,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = periodo.Id,
                TenantId = _abpSession.TenantId,
                IsActive = true,
                Detalles = new List<DetalleAsiento>
                {
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaSueldosPagarId.Value,
                        NumeroLinea = 1,
                        Debito = montoPagado,
                        Descripcion = "Pago de sueldos",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    },
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaBancoId.Value,
                        NumeroLinea = 2,
                        Credito = montoPagado,
                        Descripcion = $"Transferencia nómina {periodoNomina}",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    }
                }
            };

            await _asientoRepository.InsertAsync(asiento);
            return MapToDto(asiento);
        }

        #endregion

        #region Inventario

        public async Task<AsientoContableDto> ContabilizarCompraInventarioAsync(
            int movimientoId,
            string materialNombre,
            decimal monto,
            int? proveedorId,
            string proveedorNombre,
            bool esCredito = false)
        {
            var cuentaInventarioId = await ObtenerCuentaIdAsync("1.1.03.001");
            var cuentaContrapartidaId = await ObtenerCuentaIdAsync(
                esCredito ? "2.1.01.001" : "1.1.01.003");

            if (!cuentaInventarioId.HasValue || !cuentaContrapartidaId.HasValue)
                return null;

            var periodo = await ObtenerPeriodoActualAsync();
            if (periodo == null) return null;

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = DateTime.Today,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Factura,
                NumeroDocumento = $"INV-{movimientoId}",
                Concepto = $"Compra de {materialNombre}",
                OrigenModulo = OrigenModuloContable.Inventario,
                OrigenId = movimientoId,
                TotalDebito = monto,
                TotalCredito = monto,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = periodo.Id,
                TenantId = _abpSession.TenantId,
                IsActive = true,
                Detalles = new List<DetalleAsiento>
                {
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaInventarioId.Value,
                        NumeroLinea = 1,
                        Debito = monto,
                        Descripcion = $"Compra {materialNombre}",
                        TerceroId = proveedorId,
                        TipoTercero = TipoTerceroContable.Proveedor,
                        NombreTercero = proveedorNombre,
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    },
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaContrapartidaId.Value,
                        NumeroLinea = 2,
                        Credito = monto,
                        Descripcion = esCredito ? $"CxP {proveedorNombre}" : "Pago en efectivo/banco",
                        TerceroId = proveedorId,
                        TipoTercero = TipoTerceroContable.Proveedor,
                        NombreTercero = proveedorNombre,
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    }
                }
            };

            await _asientoRepository.InsertAsync(asiento);
            return MapToDto(asiento);
        }

        public async Task<AsientoContableDto> ContabilizarConsumoInventarioAsync(
            int movimientoId,
            string materialNombre,
            decimal monto)
        {
            var cuentaGastoId = await ObtenerCuentaIdAsync("5.2.01.001");
            var cuentaInventarioId = await ObtenerCuentaIdAsync("1.1.03.001");

            if (!cuentaGastoId.HasValue || !cuentaInventarioId.HasValue)
                return null;

            var periodo = await ObtenerPeriodoActualAsync();
            if (periodo == null) return null;

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = DateTime.Today,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Ajuste,
                NumeroDocumento = $"CONS-{movimientoId}",
                Concepto = $"Consumo de {materialNombre}",
                OrigenModulo = OrigenModuloContable.Inventario,
                OrigenId = movimientoId,
                TotalDebito = monto,
                TotalCredito = monto,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = periodo.Id,
                TenantId = _abpSession.TenantId,
                IsActive = true,
                Detalles = new List<DetalleAsiento>
                {
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaGastoId.Value,
                        NumeroLinea = 1,
                        Debito = monto,
                        Descripcion = $"Consumo {materialNombre}",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    },
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaInventarioId.Value,
                        NumeroLinea = 2,
                        Credito = monto,
                        Descripcion = $"Salida de inventario {materialNombre}",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    }
                }
            };

            await _asientoRepository.InsertAsync(asiento);
            return MapToDto(asiento);
        }

        #endregion

        #region Activos Fijos

        public async Task<AsientoContableDto> ContabilizarAltaActivoFijoAsync(
            int activoId,
            string activoDescripcion,
            int grupoActivoId,
            decimal monto,
            bool esCredito = false)
        {
            // Determinar cuenta de activo según grupo
            var cuentaActivoId = await ObtenerCuentaIdAsync("1.2.01.003"); // Por defecto equipos médicos
            var cuentaContrapartidaId = await ObtenerCuentaIdAsync(
                esCredito ? "2.1.01.001" : "1.1.01.003");

            if (!cuentaActivoId.HasValue || !cuentaContrapartidaId.HasValue)
                return null;

            var periodo = await ObtenerPeriodoActualAsync();
            if (periodo == null) return null;

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = DateTime.Today,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Factura,
                NumeroDocumento = $"ACT-{activoId}",
                Concepto = $"Alta de activo fijo: {activoDescripcion}",
                OrigenModulo = OrigenModuloContable.ActivosFijos,
                OrigenId = activoId,
                TotalDebito = monto,
                TotalCredito = monto,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = periodo.Id,
                TenantId = _abpSession.TenantId,
                IsActive = true,
                Detalles = new List<DetalleAsiento>
                {
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaActivoId.Value,
                        NumeroLinea = 1,
                        Debito = monto,
                        Descripcion = activoDescripcion,
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    },
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaContrapartidaId.Value,
                        NumeroLinea = 2,
                        Credito = monto,
                        Descripcion = esCredito ? "CxP Proveedor" : "Pago en banco",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    }
                }
            };

            await _asientoRepository.InsertAsync(asiento);
            return MapToDto(asiento);
        }

        public async Task<AsientoContableDto> ContabilizarDepreciacionAsync(
            int periodoContableId,
            int? grupoActivoId = null)
        {
            var cuentaGastoDepId = await ObtenerCuentaIdAsync("5.2.01.002");
            var cuentaDepAcumId = await ObtenerCuentaIdAsync("1.2.02.002");

            if (!cuentaGastoDepId.HasValue || !cuentaDepAcumId.HasValue)
                return null;

            var periodo = await _periodoRepository.FirstOrDefaultAsync(periodoContableId);
            if (periodo == null) return null;

            // TODO: Calcular depreciación real desde activos fijos
            decimal montoDepreciacion = 0; // Placeholder

            if (montoDepreciacion <= 0) return null;

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = periodo.FechaFin,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Depreciacion,
                NumeroDocumento = $"DEP-{periodo.Anio}{periodo.Mes:D2}",
                Concepto = $"Depreciación {periodo.Nombre}",
                OrigenModulo = OrigenModuloContable.ActivosFijos,
                TotalDebito = montoDepreciacion,
                TotalCredito = montoDepreciacion,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = periodoContableId,
                TenantId = _abpSession.TenantId,
                IsActive = true,
                Detalles = new List<DetalleAsiento>
                {
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaGastoDepId.Value,
                        NumeroLinea = 1,
                        Debito = montoDepreciacion,
                        Descripcion = $"Gasto depreciación {periodo.Nombre}",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    },
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaDepAcumId.Value,
                        NumeroLinea = 2,
                        Credito = montoDepreciacion,
                        Descripcion = $"Depreciación acumulada {periodo.Nombre}",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    }
                }
            };

            await _asientoRepository.InsertAsync(asiento);
            return MapToDto(asiento);
        }

        public async Task<AsientoContableDto> ContabilizarBajaActivoFijoAsync(
            int activoId,
            string activoDescripcion,
            decimal valorLibros,
            decimal depreciacionAcumulada)
        {
            var cuentaActivoId = await ObtenerCuentaIdAsync("1.2.01.003");
            var cuentaDepAcumId = await ObtenerCuentaIdAsync("1.2.02.002");

            if (!cuentaActivoId.HasValue || !cuentaDepAcumId.HasValue)
                return null;

            var periodo = await ObtenerPeriodoActualAsync();
            if (periodo == null) return null;

            var valorNeto = valorLibros - depreciacionAcumulada;

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = DateTime.Today,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Ajuste,
                NumeroDocumento = $"BAJA-{activoId}",
                Concepto = $"Baja de activo: {activoDescripcion}",
                OrigenModulo = OrigenModuloContable.ActivosFijos,
                OrigenId = activoId,
                TotalDebito = valorLibros,
                TotalCredito = valorLibros,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = periodo.Id,
                TenantId = _abpSession.TenantId,
                IsActive = true,
                Detalles = new List<DetalleAsiento>
                {
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaDepAcumId.Value,
                        NumeroLinea = 1,
                        Debito = depreciacionAcumulada,
                        Descripcion = "Baja depreciación acumulada",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    },
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaActivoId.Value,
                        NumeroLinea = 2,
                        Credito = valorLibros,
                        Descripcion = $"Baja activo {activoDescripcion}",
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    }
                }
            };

            await _asientoRepository.InsertAsync(asiento);
            return MapToDto(asiento);
        }

        #endregion

        #region Cuentas por Pagar

        public async Task<AsientoContableDto> ContabilizarPagoProveedorAsync(
            int proveedorId,
            string proveedorNombre,
            decimal monto,
            string metodoPago,
            string referencia)
        {
            var cuentaCxPId = await ObtenerCuentaIdAsync("2.1.01.001");
            var cuentaBancoId = await ObtenerCuentaIdAsync("1.1.01.003");

            if (!cuentaCxPId.HasValue || !cuentaBancoId.HasValue)
                return null;

            var periodo = await ObtenerPeriodoActualAsync();
            if (periodo == null) return null;

            var asiento = new AsientoContable
            {
                NumeroAsiento = await GenerarNumeroAsientoAsync(),
                FechaAsiento = DateTime.Today,
                FechaContabilizacion = DateTime.Now,
                TipoDocumento = TipoDocumentoContable.Pago,
                NumeroDocumento = referencia,
                Concepto = $"Pago a proveedor {proveedorNombre}",
                OrigenModulo = OrigenModuloContable.CuentasPorPagar,
                TotalDebito = monto,
                TotalCredito = monto,
                Estado = EstadoAsiento.Contabilizado,
                EsAutomatico = true,
                PeriodoContableId = periodo.Id,
                TenantId = _abpSession.TenantId,
                IsActive = true,
                Detalles = new List<DetalleAsiento>
                {
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaCxPId.Value,
                        NumeroLinea = 1,
                        Debito = monto,
                        Descripcion = $"Pago {proveedorNombre}",
                        TerceroId = proveedorId,
                        TipoTercero = TipoTerceroContable.Proveedor,
                        NombreTercero = proveedorNombre,
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    },
                    new DetalleAsiento
                    {
                        CuentaContableId = cuentaBancoId.Value,
                        NumeroLinea = 2,
                        Credito = monto,
                        Descripcion = $"{metodoPago} - {referencia}",
                        TerceroId = proveedorId,
                        TipoTercero = TipoTerceroContable.Proveedor,
                        NombreTercero = proveedorNombre,
                        TenantId = _abpSession.TenantId,
                        IsActive = true
                    }
                }
            };

            await _asientoRepository.InsertAsync(asiento);
            return MapToDto(asiento);
        }

        #endregion

        #region Utilidades

        public async Task<int?> ObtenerCuentaIdAsync(string codigoCuenta)
        {
            var cuenta = await _cuentaRepository.GetAll()
                .FirstOrDefaultAsync(c => c.Codigo == codigoCuenta && c.IsActive);

            return cuenta?.Id;
        }

        public async Task<string> ObtenerConfiguracionAsync(string clave)
        {
            var config = await _configRepository.GetAll()
                .FirstOrDefaultAsync(c => c.Clave == clave && c.IsActive);

            return config?.Valor;
        }

        public async Task<bool> ValidarConfiguracionAsync()
        {
            // Verificar cuentas básicas
            var cuentasRequeridas = new[]
            {
                "1.1.01.001", // Caja
                "1.1.01.003", // Bancos
                "4.1.01.001", // Ingresos Consultas
                "4.1.01.002"  // Ingresos Terapias
            };

            foreach (var codigo in cuentasRequeridas)
            {
                var existe = await _cuentaRepository.GetAll()
                    .AnyAsync(c => c.Codigo == codigo && c.IsActive);

                if (!existe) return false;
            }

            // Verificar período actual
            var periodoActual = await ObtenerPeriodoActualAsync();
            return periodoActual != null;
        }

        private async Task<PeriodoContable> ObtenerPeriodoActualAsync()
        {
            var ahora = DateTime.Now;
            return await _periodoRepository.GetAll()
                .FirstOrDefaultAsync(p =>
                    p.Anio == ahora.Year &&
                    p.Mes == ahora.Month &&
                    p.IsActive &&
                    (p.Estado == EstadoPeriodo.Abierto || p.Estado == EstadoPeriodo.Reabierto));
        }

        private async Task<string> GenerarNumeroAsientoAsync()
        {
            var anio = DateTime.Now.Year;
            var prefijo = $"AS-{anio}-";

            var ultimoNumero = await _asientoRepository.GetAll()
                .Where(a => a.NumeroAsiento.StartsWith(prefijo))
                .OrderByDescending(a => a.NumeroAsiento)
                .Select(a => a.NumeroAsiento)
                .FirstOrDefaultAsync();

            int siguiente = 1;
            if (!string.IsNullOrEmpty(ultimoNumero))
            {
                var partes = ultimoNumero.Split('-');
                if (partes.Length == 3 && int.TryParse(partes[2], out int ultimo))
                {
                    siguiente = ultimo + 1;
                }
            }

            return $"{prefijo}{siguiente:D5}";
        }

        private AsientoContableDto MapToDto(AsientoContable asiento)
        {
            return new AsientoContableDto
            {
                Id = asiento.Id,
                NumeroAsiento = asiento.NumeroAsiento,
                FechaAsiento = asiento.FechaAsiento,
                FechaContabilizacion = asiento.FechaContabilizacion,
                TipoDocumento = asiento.TipoDocumento,
                NumeroDocumento = asiento.NumeroDocumento,
                Concepto = asiento.Concepto,
                OrigenModulo = asiento.OrigenModulo,
                OrigenId = asiento.OrigenId,
                TotalDebito = asiento.TotalDebito,
                TotalCredito = asiento.TotalCredito,
                Estado = asiento.Estado,
                EsAutomatico = asiento.EsAutomatico,
                IsActive = asiento.IsActive
            };
        }

        #endregion
    }
}
