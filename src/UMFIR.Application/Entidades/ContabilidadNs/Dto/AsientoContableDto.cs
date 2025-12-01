using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using UMFIR.Entidades.ContabilidadNs;

namespace UMFIR.Entidades.ContabilidadNs.Dto
{
    /// <summary>
    /// DTO para representar un asiento contable
    /// </summary>
    [AutoMapFrom(typeof(AsientoContable))]
    public class AsientoContableDto : EntityDto<int>
    {
        public string NumeroAsiento { get; set; }
        public DateTime FechaAsiento { get; set; }
        public DateTime? FechaContabilizacion { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string Concepto { get; set; }
        public string OrigenModulo { get; set; }
        public int? OrigenId { get; set; }
        public string OrigenReferencia { get; set; }
        public decimal TotalDebito { get; set; }
        public decimal TotalCredito { get; set; }
        public bool EstaCuadrado { get; set; }
        public EstadoAsiento Estado { get; set; }
        public string EstadoNombre { get; set; }
        public bool EsAutomatico { get; set; }
        public int? PeriodoContableId { get; set; }
        public string PeriodoNombre { get; set; }
        public string UsuarioAprobacion { get; set; }
        public DateTime? FechaAprobacion { get; set; }
        public string UsuarioAnulacion { get; set; }
        public DateTime? FechaAnulacion { get; set; }
        public string MotivoAnulacion { get; set; }
        public int? AsientoReversionId { get; set; }
        public string Observaciones { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreationTime { get; set; }
        public string CreatorUserName { get; set; }
        public List<DetalleAsientoDto> Detalles { get; set; }

        public AsientoContableDto()
        {
            Detalles = new List<DetalleAsientoDto>();
        }
    }

    /// <summary>
    /// DTO para crear un asiento contable
    /// </summary>
    public class CreateAsientoContableDto
    {
        [Required]
        public DateTime FechaAsiento { get; set; }

        [Required]
        [MaxLength(30)]
        public string TipoDocumento { get; set; }

        [MaxLength(50)]
        public string NumeroDocumento { get; set; }

        [Required]
        [MaxLength(500)]
        public string Concepto { get; set; }

        [MaxLength(1000)]
        public string Observaciones { get; set; }

        [Required]
        public List<CreateDetalleAsientoDto> Detalles { get; set; }

        public CreateAsientoContableDto()
        {
            Detalles = new List<CreateDetalleAsientoDto>();
        }
    }

    /// <summary>
    /// DTO para actualizar un asiento contable (solo en borrador)
    /// </summary>
    public class UpdateAsientoContableDto : EntityDto<int>
    {
        [Required]
        public DateTime FechaAsiento { get; set; }

        [Required]
        [MaxLength(30)]
        public string TipoDocumento { get; set; }

        [MaxLength(50)]
        public string NumeroDocumento { get; set; }

        [Required]
        [MaxLength(500)]
        public string Concepto { get; set; }

        [MaxLength(1000)]
        public string Observaciones { get; set; }

        [Required]
        public List<CreateDetalleAsientoDto> Detalles { get; set; }

        public UpdateAsientoContableDto()
        {
            Detalles = new List<CreateDetalleAsientoDto>();
        }
    }

    /// <summary>
    /// DTO para aprobar un asiento contable
    /// </summary>
    public class AprobarAsientoDto
    {
        [Required]
        public int AsientoId { get; set; }

        [MaxLength(500)]
        public string Observaciones { get; set; }
    }

    /// <summary>
    /// DTO para anular un asiento contable
    /// </summary>
    public class AnularAsientoDto
    {
        [Required]
        public int AsientoId { get; set; }

        [Required]
        [MaxLength(500)]
        public string MotivoAnulacion { get; set; }

        public bool GenerarReversion { get; set; } = true;
    }

    /// <summary>
    /// DTO para consulta paginada de asientos contables
    /// </summary>
    public class PagedAsientoContableRequestDto : PagedAndSortedResultRequestDto
    {
        public string Keyword { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public EstadoAsiento? Estado { get; set; }
        public string TipoDocumento { get; set; }
        public string OrigenModulo { get; set; }
        public int? PeriodoContableId { get; set; }
        public bool? EsAutomatico { get; set; }
        public bool? SoloActivos { get; set; }
    }
}
