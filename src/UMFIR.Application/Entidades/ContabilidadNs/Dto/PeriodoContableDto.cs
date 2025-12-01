using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using System.ComponentModel.DataAnnotations;
using UMFIR.Entidades.ContabilidadNs;

namespace UMFIR.Entidades.ContabilidadNs.Dto
{
    /// <summary>
    /// DTO para representar un período contable
    /// </summary>
    [AutoMapFrom(typeof(PeriodoContable))]
    public class PeriodoContableDto : EntityDto<int>
    {
        public int Anio { get; set; }
        public int Mes { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EstadoPeriodo Estado { get; set; }
        public string EstadoNombre { get; set; }
        public DateTime? FechaCierre { get; set; }
        public string UsuarioCierre { get; set; }
        public DateTime? FechaReapertura { get; set; }
        public string UsuarioReapertura { get; set; }
        public string MotivoReapertura { get; set; }
        public bool EsPeriodoActual { get; set; }
        public string Observaciones { get; set; }
        public bool IsActive { get; set; }
        public int TotalAsientos { get; set; }
    }

    /// <summary>
    /// DTO para crear un período contable
    /// </summary>
    [AutoMapTo(typeof(PeriodoContable))]
    public class CreatePeriodoContableDto
    {
        [Required]
        public int Anio { get; set; }

        [Required]
        [Range(1, 12)]
        public int Mes { get; set; }

        [MaxLength(1000)]
        public string Observaciones { get; set; }
    }

    /// <summary>
    /// DTO para reabrir un período contable
    /// </summary>
    public class ReabrirPeriodoDto
    {
        [Required]
        public int PeriodoId { get; set; }

        [Required]
        [MaxLength(500)]
        public string MotivoReapertura { get; set; }
    }

    /// <summary>
    /// DTO para consulta de períodos contables
    /// </summary>
    public class PagedPeriodoContableRequestDto : PagedAndSortedResultRequestDto
    {
        public int? Anio { get; set; }
        public EstadoPeriodo? Estado { get; set; }
        public bool? SoloActivos { get; set; }
    }

    /// <summary>
    /// DTO para selección de período (dropdown)
    /// </summary>
    public class PeriodoContableSelectDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Anio { get; set; }
        public int Mes { get; set; }
        public EstadoPeriodo Estado { get; set; }
        public bool EsPeriodoActual { get; set; }
    }
}
