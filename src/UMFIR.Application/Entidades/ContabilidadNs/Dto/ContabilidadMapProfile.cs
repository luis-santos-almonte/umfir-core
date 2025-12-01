using AutoMapper;
using UMFIR.Entidades.ContabilidadNs;

namespace UMFIR.Entidades.ContabilidadNs.Dto
{
    /// <summary>
    /// Perfil de AutoMapper para entidades de contabilidad
    /// </summary>
    public class ContabilidadMapProfile : Profile
    {
        public ContabilidadMapProfile()
        {
            // CuentaContable mappings
            CreateMap<CuentaContable, CuentaContableDto>()
                .ForMember(dest => dest.CuentaPadreCodigo, opt => opt.MapFrom(src => src.CuentaPadre != null ? src.CuentaPadre.Codigo : null))
                .ForMember(dest => dest.CuentaPadreNombre, opt => opt.MapFrom(src => src.CuentaPadre != null ? src.CuentaPadre.Nombre : null))
                .ForMember(dest => dest.TipoCuentaNombre, opt => opt.MapFrom(src => GetTipoCuentaNombre(src.TipoCuenta)))
                .ForMember(dest => dest.NaturalezaNombre, opt => opt.MapFrom(src => GetNaturalezaNombre(src.Naturaleza)));

            CreateMap<CreateCuentaContableDto, CuentaContable>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

            CreateMap<UpdateCuentaContableDto, CuentaContable>();

            CreateMap<CuentaContable, CuentaContableSelectDto>();

            // AsientoContable mappings
            CreateMap<AsientoContable, AsientoContableDto>()
                .ForMember(dest => dest.EstadoNombre, opt => opt.MapFrom(src => GetEstadoAsientoNombre(src.Estado)))
                .ForMember(dest => dest.PeriodoNombre, opt => opt.MapFrom(src => src.PeriodoContable != null ? src.PeriodoContable.Nombre : null));

            // DetalleAsiento mappings
            CreateMap<DetalleAsiento, DetalleAsientoDto>()
                .ForMember(dest => dest.CuentaCodigo, opt => opt.MapFrom(src => src.CuentaContable != null ? src.CuentaContable.Codigo : null))
                .ForMember(dest => dest.CuentaNombre, opt => opt.MapFrom(src => src.CuentaContable != null ? src.CuentaContable.Nombre : null))
                .ForMember(dest => dest.CentroCostoCodigo, opt => opt.MapFrom(src => src.CentroCosto != null ? src.CentroCosto.Codigo : null))
                .ForMember(dest => dest.CentroCostoNombre, opt => opt.MapFrom(src => src.CentroCosto != null ? src.CentroCosto.Nombre : null));

            CreateMap<CreateDetalleAsientoDto, DetalleAsiento>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

            // PeriodoContable mappings
            CreateMap<PeriodoContable, PeriodoContableDto>()
                .ForMember(dest => dest.EstadoNombre, opt => opt.MapFrom(src => GetEstadoPeriodoNombre(src.Estado)))
                .ForMember(dest => dest.TotalAsientos, opt => opt.MapFrom(src => src.Asientos != null ? src.Asientos.Count : 0));

            CreateMap<CreatePeriodoContableDto, PeriodoContable>();

            CreateMap<PeriodoContable, PeriodoContableSelectDto>();

            // CierreContable mappings
            CreateMap<CierreContable, CierreContableDto>()
                .ForMember(dest => dest.TipoCierreNombre, opt => opt.MapFrom(src => GetTipoCierreNombre(src.TipoCierre)))
                .ForMember(dest => dest.EstadoNombre, opt => opt.MapFrom(src => GetEstadoCierreNombre(src.Estado)))
                .ForMember(dest => dest.PeriodoNombre, opt => opt.MapFrom(src => src.PeriodoContable != null ? src.PeriodoContable.Nombre : null));

            // CentroCosto mappings
            CreateMap<CentroCosto, CentroCostoDto>()
                .ForMember(dest => dest.CentroCostoPadreCodigo, opt => opt.MapFrom(src => src.CentroCostoPadre != null ? src.CentroCostoPadre.Codigo : null))
                .ForMember(dest => dest.CentroCostoPadreNombre, opt => opt.MapFrom(src => src.CentroCostoPadre != null ? src.CentroCostoPadre.Nombre : null))
                .ForMember(dest => dest.TipoNombre, opt => opt.MapFrom(src => GetTipoCentroCostoNombre(src.Tipo)));

            CreateMap<CreateCentroCostoDto, CentroCosto>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

            CreateMap<UpdateCentroCostoDto, CentroCosto>();

            CreateMap<CentroCosto, CentroCostoSelectDto>();
        }

        private static string GetTipoCuentaNombre(TipoCuenta tipo)
        {
            return tipo switch
            {
                TipoCuenta.Activo => "Activo",
                TipoCuenta.Pasivo => "Pasivo",
                TipoCuenta.Patrimonio => "Patrimonio",
                TipoCuenta.Ingreso => "Ingreso",
                TipoCuenta.Gasto => "Gasto",
                TipoCuenta.CostosVentas => "Costos de Ventas",
                TipoCuenta.Orden => "Orden",
                _ => tipo.ToString()
            };
        }

        private static string GetNaturalezaNombre(NaturalezaCuenta naturaleza)
        {
            return naturaleza switch
            {
                NaturalezaCuenta.Deudora => "Deudora",
                NaturalezaCuenta.Acreedora => "Acreedora",
                _ => naturaleza.ToString()
            };
        }

        private static string GetEstadoAsientoNombre(EstadoAsiento estado)
        {
            return estado switch
            {
                EstadoAsiento.Borrador => "Borrador",
                EstadoAsiento.Contabilizado => "Contabilizado",
                EstadoAsiento.Aprobado => "Aprobado",
                EstadoAsiento.Anulado => "Anulado",
                _ => estado.ToString()
            };
        }

        private static string GetEstadoPeriodoNombre(EstadoPeriodo estado)
        {
            return estado switch
            {
                EstadoPeriodo.Abierto => "Abierto",
                EstadoPeriodo.EnCierre => "En Cierre",
                EstadoPeriodo.Cerrado => "Cerrado",
                EstadoPeriodo.Reabierto => "Reabierto",
                _ => estado.ToString()
            };
        }

        private static string GetTipoCierreNombre(TipoCierre tipo)
        {
            return tipo switch
            {
                TipoCierre.Mensual => "Mensual",
                TipoCierre.Anual => "Anual",
                TipoCierre.Especial => "Especial",
                _ => tipo.ToString()
            };
        }

        private static string GetEstadoCierreNombre(EstadoCierre estado)
        {
            return estado switch
            {
                EstadoCierre.Pendiente => "Pendiente",
                EstadoCierre.EnProceso => "En Proceso",
                EstadoCierre.Completado => "Completado",
                EstadoCierre.Error => "Error",
                EstadoCierre.Revertido => "Revertido",
                _ => estado.ToString()
            };
        }

        private static string GetTipoCentroCostoNombre(TipoCentroCosto tipo)
        {
            return tipo switch
            {
                TipoCentroCosto.Administrativo => "Administrativo",
                TipoCentroCosto.Operativo => "Operativo",
                TipoCentroCosto.Ventas => "Ventas",
                TipoCentroCosto.Departamento => "Departamento",
                TipoCentroCosto.Proyecto => "Proyecto",
                _ => tipo.ToString()
            };
        }
    }
}
