using AutoMapper;
using UMFIR.Entidades.ReclamosFacturacionNs;

namespace UMFIR.Entidades.CuentaPorCobrarSeguroNs.Dto
{
    public class CuentaPorCobrarSeguroMapProfile : Profile
    {
        public CuentaPorCobrarSeguroMapProfile()
        {
            CreateMap<CuentaPorCobrarSeguro, CuentaPorCobrarSeguroDto>();
            CreateMap<CuentaPorCobrarSeguroDto, CuentaPorCobrarSeguro>();
            CreateMap<CreateCuentaPorCobrarSeguroDto, CuentaPorCobrarSeguro>();
        }
    }
}
