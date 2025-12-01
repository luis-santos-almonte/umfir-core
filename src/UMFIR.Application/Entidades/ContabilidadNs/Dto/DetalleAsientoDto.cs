using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System.ComponentModel.DataAnnotations;
using UMFIR.Entidades.ContabilidadNs;

namespace UMFIR.Entidades.ContabilidadNs.Dto
{
    /// <summary>
    /// DTO para representar un detalle de asiento contable
    /// </summary>
    [AutoMapFrom(typeof(DetalleAsiento))]
    public class DetalleAsientoDto : EntityDto<int>
    {
        public int AsientoContableId { get; set; }
        public int CuentaContableId { get; set; }
        public string CuentaCodigo { get; set; }
        public string CuentaNombre { get; set; }
        public int NumeroLinea { get; set; }
        public decimal Debito { get; set; }
        public decimal Credito { get; set; }
        public string Descripcion { get; set; }
        public int? CentroCostoId { get; set; }
        public string CentroCostoCodigo { get; set; }
        public string CentroCostoNombre { get; set; }
        public int? ProyectoId { get; set; }
        public int? TerceroId { get; set; }
        public string TipoTercero { get; set; }
        public string NombreTercero { get; set; }
        public string DocumentoReferencia { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// DTO para crear un detalle de asiento contable
    /// </summary>
    [AutoMapTo(typeof(DetalleAsiento))]
    public class CreateDetalleAsientoDto
    {
        [Required]
        public int CuentaContableId { get; set; }

        [Required]
        public decimal Debito { get; set; }

        [Required]
        public decimal Credito { get; set; }

        [MaxLength(500)]
        public string Descripcion { get; set; }

        public int? CentroCostoId { get; set; }

        public int? ProyectoId { get; set; }

        public int? TerceroId { get; set; }

        [MaxLength(20)]
        public string TipoTercero { get; set; }

        [MaxLength(200)]
        public string NombreTercero { get; set; }

        [MaxLength(50)]
        public string DocumentoReferencia { get; set; }
    }
}
