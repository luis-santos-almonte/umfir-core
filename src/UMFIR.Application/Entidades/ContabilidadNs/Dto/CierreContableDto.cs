using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using System.ComponentModel.DataAnnotations;
using UMFIR.Entidades.ContabilidadNs;

namespace UMFIR.Entidades.ContabilidadNs.Dto
{
    /// <summary>
    /// DTO para representar un cierre contable
    /// </summary>
    [AutoMapFrom(typeof(CierreContable))]
    public class CierreContableDto : EntityDto<int>
    {
        public int PeriodoContableId { get; set; }
        public string PeriodoNombre { get; set; }
        public TipoCierre TipoCierre { get; set; }
        public string TipoCierreNombre { get; set; }
        public DateTime FechaCierre { get; set; }
        public string UsuarioCierre { get; set; }
        public EstadoCierre Estado { get; set; }
        public string EstadoNombre { get; set; }
        public int TotalAsientosProcesados { get; set; }
        public int TotalCuentasProcesadas { get; set; }
        public int? AsientoCierreId { get; set; }
        public int? AsientoAperturaId { get; set; }
        public decimal? ResultadoEjercicio { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal TotalGastos { get; set; }
        public decimal TotalCostos { get; set; }
        public string Observaciones { get; set; }
        public bool FueRevertido { get; set; }
        public DateTime? FechaReversion { get; set; }
        public string UsuarioReversion { get; set; }
        public string MotivoReversion { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// DTO para ejecutar cierre mensual
    /// </summary>
    public class EjecutarCierreMensualDto
    {
        [Required]
        public int PeriodoContableId { get; set; }

        [MaxLength(1000)]
        public string Observaciones { get; set; }
    }

    /// <summary>
    /// DTO para ejecutar cierre anual
    /// </summary>
    public class EjecutarCierreAnualDto
    {
        [Required]
        public int Anio { get; set; }

        [MaxLength(1000)]
        public string Observaciones { get; set; }

        /// <summary>
        /// Indica si se debe generar el asiento de apertura del nuevo año
        /// </summary>
        public bool GenerarAperturaAnioSiguiente { get; set; } = true;
    }

    /// <summary>
    /// DTO para revertir un cierre
    /// </summary>
    public class RevertirCierreDto
    {
        [Required]
        public int CierreId { get; set; }

        [Required]
        [MaxLength(500)]
        public string MotivoReversion { get; set; }
    }

    /// <summary>
    /// DTO para consulta de cierres contables
    /// </summary>
    public class PagedCierreContableRequestDto : PagedAndSortedResultRequestDto
    {
        public int? Anio { get; set; }
        public TipoCierre? TipoCierre { get; set; }
        public EstadoCierre? Estado { get; set; }
    }

    /// <summary>
    /// Resultado de la validación previa al cierre
    /// </summary>
    public class ValidacionCierreResultDto
    {
        public bool PuedeCerrar { get; set; }
        public int AsientosPendientes { get; set; }
        public int AsientosDescuadrados { get; set; }
        public int AsientosBorrador { get; set; }
        public string Mensaje { get; set; }
    }
}
