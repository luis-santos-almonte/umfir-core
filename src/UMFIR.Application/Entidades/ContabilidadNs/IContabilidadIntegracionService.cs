using Abp.Dependency;
using System.Threading.Tasks;
using UMFIR.Entidades.ContabilidadNs.Dto;

namespace UMFIR.Entidades.ContabilidadNs
{
    /// <summary>
    /// Interfaz del servicio de integración contable para generar asientos desde otros módulos
    /// </summary>
    public interface IContabilidadIntegracionService : ITransientDependency
    {
        #region Citas

        /// <summary>
        /// Genera asiento contable cuando se registra un pago de cita en efectivo
        /// </summary>
        /// <param name="citaId">ID de la cita</param>
        /// <param name="monto">Monto del pago</param>
        /// <param name="metodoPago">Método de pago (EFECTIVO, TARJETA, TRANSFERENCIA)</param>
        /// <param name="tipoCita">Tipo de cita (CONSULTA, TERAPIA, EVALUACION)</param>
        /// <param name="pacienteNombre">Nombre del paciente</param>
        /// <returns>Asiento generado</returns>
        Task<AsientoContableDto> ContabilizarPagoCitaAsync(
            int citaId,
            decimal monto,
            string metodoPago,
            string tipoCita,
            string pacienteNombre);

        #endregion

        #region Autorizaciones Médicas

        /// <summary>
        /// Genera asiento contable cuando se autoriza un servicio con seguro
        /// </summary>
        /// <param name="autorizacionId">ID de la autorización</param>
        /// <param name="seguroId">ID del seguro</param>
        /// <param name="seguroNombre">Nombre del seguro</param>
        /// <param name="monto">Monto autorizado</param>
        /// <param name="tipoServicio">Tipo de servicio (TERAPIA, EVALUACION)</param>
        /// <param name="esRiesgoLaboral">Indica si es riesgo laboral</param>
        /// <returns>Asiento generado</returns>
        Task<AsientoContableDto> ContabilizarAutorizacionSeguroAsync(
            int autorizacionId,
            int seguroId,
            string seguroNombre,
            decimal monto,
            string tipoServicio,
            bool esRiesgoLaboral = false);

        #endregion

        #region Pagos de Seguros

        /// <summary>
        /// Genera asiento contable cuando se recibe un pago de seguro
        /// </summary>
        /// <param name="pagoId">ID del pago</param>
        /// <param name="autorizacionId">ID de la autorización</param>
        /// <param name="seguroId">ID del seguro</param>
        /// <param name="seguroNombre">Nombre del seguro</param>
        /// <param name="monto">Monto pagado</param>
        /// <param name="referencia">Referencia del pago</param>
        /// <returns>Asiento generado</returns>
        Task<AsientoContableDto> ContabilizarCobroSeguroAsync(
            int pagoId,
            int autorizacionId,
            int seguroId,
            string seguroNombre,
            decimal monto,
            string referencia);

        #endregion

        #region Nómina

        /// <summary>
        /// Genera asiento contable cuando se cierra la nómina de un período
        /// </summary>
        /// <param name="periodoNomina">Período de nómina (ej: "2024-01")</param>
        /// <param name="totalSueldos">Total de sueldos</param>
        /// <param name="totalHorasExtras">Total de horas extras</param>
        /// <param name="totalBonificaciones">Total de bonificaciones</param>
        /// <param name="totalAportePatronalAFP">Total aporte patronal AFP</param>
        /// <param name="totalAportePatronalSFS">Total aporte patronal SFS</param>
        /// <param name="totalAportePatronalARL">Total aporte patronal ARL</param>
        /// <param name="totalDeduccionesEmpleado">Total deducciones empleado (AFP, SFS, ISR)</param>
        /// <param name="totalNetoAPagar">Total neto a pagar a empleados</param>
        /// <returns>Asiento generado</returns>
        Task<AsientoContableDto> ContabilizarNominaAsync(
            string periodoNomina,
            decimal totalSueldos,
            decimal totalHorasExtras,
            decimal totalBonificaciones,
            decimal totalAportePatronalAFP,
            decimal totalAportePatronalSFS,
            decimal totalAportePatronalARL,
            decimal totalDeduccionesEmpleado,
            decimal totalNetoAPagar);

        /// <summary>
        /// Genera asiento contable cuando se paga la nómina
        /// </summary>
        /// <param name="periodoNomina">Período de nómina</param>
        /// <param name="montoPagado">Monto pagado</param>
        /// <param name="metodoPago">Método de pago (TRANSFERENCIA, CHEQUE)</param>
        /// <returns>Asiento generado</returns>
        Task<AsientoContableDto> ContabilizarPagoNominaAsync(
            string periodoNomina,
            decimal montoPagado,
            string metodoPago);

        #endregion

        #region Inventario

        /// <summary>
        /// Genera asiento contable cuando se registra una compra de materiales
        /// </summary>
        /// <param name="movimientoId">ID del movimiento de material</param>
        /// <param name="materialNombre">Nombre del material</param>
        /// <param name="monto">Monto de la compra</param>
        /// <param name="proveedorId">ID del proveedor</param>
        /// <param name="proveedorNombre">Nombre del proveedor</param>
        /// <param name="esCredito">Indica si es a crédito</param>
        /// <returns>Asiento generado</returns>
        Task<AsientoContableDto> ContabilizarCompraInventarioAsync(
            int movimientoId,
            string materialNombre,
            decimal monto,
            int? proveedorId,
            string proveedorNombre,
            bool esCredito = false);

        /// <summary>
        /// Genera asiento contable cuando se registra consumo de materiales
        /// </summary>
        /// <param name="movimientoId">ID del movimiento de material</param>
        /// <param name="materialNombre">Nombre del material</param>
        /// <param name="monto">Monto del consumo</param>
        /// <returns>Asiento generado</returns>
        Task<AsientoContableDto> ContabilizarConsumoInventarioAsync(
            int movimientoId,
            string materialNombre,
            decimal monto);

        #endregion

        #region Activos Fijos

        /// <summary>
        /// Genera asiento contable cuando se registra un activo fijo
        /// </summary>
        /// <param name="activoId">ID del activo</param>
        /// <param name="activoDescripcion">Descripción del activo</param>
        /// <param name="grupoActivoId">ID del grupo de activo</param>
        /// <param name="monto">Monto del activo</param>
        /// <param name="esCredito">Indica si es a crédito</param>
        /// <returns>Asiento generado</returns>
        Task<AsientoContableDto> ContabilizarAltaActivoFijoAsync(
            int activoId,
            string activoDescripcion,
            int grupoActivoId,
            decimal monto,
            bool esCredito = false);

        /// <summary>
        /// Genera asiento contable de depreciación mensual
        /// </summary>
        /// <param name="periodoContableId">ID del período contable</param>
        /// <param name="grupoActivoId">ID del grupo de activo (null para todos)</param>
        /// <returns>Asiento generado</returns>
        Task<AsientoContableDto> ContabilizarDepreciacionAsync(
            int periodoContableId,
            int? grupoActivoId = null);

        /// <summary>
        /// Genera asiento contable cuando se da de baja un activo fijo
        /// </summary>
        /// <param name="activoId">ID del activo</param>
        /// <param name="activoDescripcion">Descripción del activo</param>
        /// <param name="valorLibros">Valor en libros</param>
        /// <param name="depreciacionAcumulada">Depreciación acumulada</param>
        /// <returns>Asiento generado</returns>
        Task<AsientoContableDto> ContabilizarBajaActivoFijoAsync(
            int activoId,
            string activoDescripcion,
            decimal valorLibros,
            decimal depreciacionAcumulada);

        #endregion

        #region Cuentas por Pagar

        /// <summary>
        /// Genera asiento contable cuando se paga a un proveedor
        /// </summary>
        /// <param name="proveedorId">ID del proveedor</param>
        /// <param name="proveedorNombre">Nombre del proveedor</param>
        /// <param name="monto">Monto pagado</param>
        /// <param name="metodoPago">Método de pago</param>
        /// <param name="referencia">Referencia del pago</param>
        /// <returns>Asiento generado</returns>
        Task<AsientoContableDto> ContabilizarPagoProveedorAsync(
            int proveedorId,
            string proveedorNombre,
            decimal monto,
            string metodoPago,
            string referencia);

        #endregion

        #region Utilidades

        /// <summary>
        /// Obtiene la cuenta contable por código
        /// </summary>
        Task<int?> ObtenerCuentaIdAsync(string codigoCuenta);

        /// <summary>
        /// Obtiene el valor de una configuración contable
        /// </summary>
        Task<string> ObtenerConfiguracionAsync(string clave);

        /// <summary>
        /// Valida si el módulo de contabilidad está configurado correctamente
        /// </summary>
        Task<bool> ValidarConfiguracionAsync();

        #endregion
    }
}
