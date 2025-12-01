using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using UMFIR.Entidades.ContabilidadNs;

namespace UMFIR.Entidades.ContabilidadNs.Dto
{
    /// <summary>
    /// DTO para representar un centro de costo
    /// </summary>
    [AutoMapFrom(typeof(CentroCosto))]
    public class CentroCostoDto : EntityDto<int>
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int? CentroCostoPadreId { get; set; }
        public string CentroCostoPadreCodigo { get; set; }
        public string CentroCostoPadreNombre { get; set; }
        public TipoCentroCosto Tipo { get; set; }
        public string TipoNombre { get; set; }
        public string Responsable { get; set; }
        public decimal PresupuestoAsignado { get; set; }
        public bool IsActive { get; set; }
        public List<CentroCostoDto> CentrosCostoHijos { get; set; }

        public CentroCostoDto()
        {
            CentrosCostoHijos = new List<CentroCostoDto>();
        }
    }

    /// <summary>
    /// DTO para crear un centro de costo
    /// </summary>
    [AutoMapTo(typeof(CentroCosto))]
    public class CreateCentroCostoDto
    {
        [Required]
        [MaxLength(20)]
        public string Codigo { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [MaxLength(300)]
        public string Descripcion { get; set; }

        public int? CentroCostoPadreId { get; set; }

        [Required]
        public TipoCentroCosto Tipo { get; set; }

        [MaxLength(100)]
        public string Responsable { get; set; }

        public decimal PresupuestoAsignado { get; set; }
    }

    /// <summary>
    /// DTO para actualizar un centro de costo
    /// </summary>
    [AutoMapTo(typeof(CentroCosto))]
    public class UpdateCentroCostoDto : EntityDto<int>
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [MaxLength(300)]
        public string Descripcion { get; set; }

        [Required]
        public TipoCentroCosto Tipo { get; set; }

        [MaxLength(100)]
        public string Responsable { get; set; }

        public decimal PresupuestoAsignado { get; set; }

        public bool IsActive { get; set; }
    }

    /// <summary>
    /// DTO para consulta paginada de centros de costo
    /// </summary>
    public class PagedCentroCostoRequestDto : PagedAndSortedResultRequestDto
    {
        public string Keyword { get; set; }
        public TipoCentroCosto? Tipo { get; set; }
        public bool? SoloActivos { get; set; }
    }

    /// <summary>
    /// DTO para selección de centro de costo (dropdown)
    /// </summary>
    public class CentroCostoSelectDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string CodigoNombre => $"{Codigo} - {Nombre}";
    }
}
