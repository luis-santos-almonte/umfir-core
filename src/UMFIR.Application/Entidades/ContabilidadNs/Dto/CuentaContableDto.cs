using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using UMFIR.Entidades.ContabilidadNs;

namespace UMFIR.Entidades.ContabilidadNs.Dto
{
    /// <summary>
    /// DTO para representar una cuenta contable
    /// </summary>
    [AutoMapFrom(typeof(CuentaContable))]
    public class CuentaContableDto : EntityDto<int>
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int? CuentaPadreId { get; set; }
        public string CuentaPadreCodigo { get; set; }
        public string CuentaPadreNombre { get; set; }
        public TipoCuenta TipoCuenta { get; set; }
        public string TipoCuentaNombre { get; set; }
        public NaturalezaCuenta Naturaleza { get; set; }
        public string NaturalezaNombre { get; set; }
        public int Nivel { get; set; }
        public bool PermiteMovimiento { get; set; }
        public bool EsIntegracionAutomatica { get; set; }
        public string ModuloOrigen { get; set; }
        public decimal SaldoInicial { get; set; }
        public bool RequiereCentroCosto { get; set; }
        public bool EsCuentaCierre { get; set; }
        public string CuentaCierreDestino { get; set; }
        public int Orden { get; set; }
        public bool IsActive { get; set; }
        public List<CuentaContableDto> CuentasHijas { get; set; }

        public CuentaContableDto()
        {
            CuentasHijas = new List<CuentaContableDto>();
        }
    }

    /// <summary>
    /// DTO para crear una cuenta contable
    /// </summary>
    [AutoMapTo(typeof(CuentaContable))]
    public class CreateCuentaContableDto
    {
        [Required]
        [MaxLength(20)]
        public string Codigo { get; set; }

        [Required]
        [MaxLength(200)]
        public string Nombre { get; set; }

        [MaxLength(500)]
        public string Descripcion { get; set; }

        public int? CuentaPadreId { get; set; }

        [Required]
        public TipoCuenta TipoCuenta { get; set; }

        [Required]
        public NaturalezaCuenta Naturaleza { get; set; }

        [Required]
        public int Nivel { get; set; }

        public bool PermiteMovimiento { get; set; }
        public bool EsIntegracionAutomatica { get; set; }

        [MaxLength(30)]
        public string ModuloOrigen { get; set; }

        public decimal SaldoInicial { get; set; }
        public bool RequiereCentroCosto { get; set; }
        public bool EsCuentaCierre { get; set; }

        [MaxLength(20)]
        public string CuentaCierreDestino { get; set; }

        public int Orden { get; set; }
    }

    /// <summary>
    /// DTO para actualizar una cuenta contable
    /// </summary>
    [AutoMapTo(typeof(CuentaContable))]
    public class UpdateCuentaContableDto : EntityDto<int>
    {
        [Required]
        [MaxLength(200)]
        public string Nombre { get; set; }

        [MaxLength(500)]
        public string Descripcion { get; set; }

        public bool PermiteMovimiento { get; set; }
        public bool EsIntegracionAutomatica { get; set; }

        [MaxLength(30)]
        public string ModuloOrigen { get; set; }

        public decimal SaldoInicial { get; set; }
        public bool RequiereCentroCosto { get; set; }
        public bool EsCuentaCierre { get; set; }

        [MaxLength(20)]
        public string CuentaCierreDestino { get; set; }

        public int Orden { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// DTO para consulta paginada de cuentas contables
    /// </summary>
    public class PagedCuentaContableRequestDto : PagedAndSortedResultRequestDto
    {
        public string Keyword { get; set; }
        public TipoCuenta? TipoCuenta { get; set; }
        public int? Nivel { get; set; }
        public bool? PermiteMovimiento { get; set; }
        public bool? SoloActivas { get; set; }
    }

    /// <summary>
    /// DTO para selección de cuenta contable (dropdown)
    /// </summary>
    public class CuentaContableSelectDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string CodigoNombre => $"{Codigo} - {Nombre}";
        public TipoCuenta TipoCuenta { get; set; }
        public NaturalezaCuenta Naturaleza { get; set; }
        public bool PermiteMovimiento { get; set; }
    }
}
