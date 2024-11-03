using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace UMFIR.Entidades.ComprobanteDetalle.Dto
{
    public class ComprobantesDetallesMapProfile : Profile
    {
        public ComprobantesDetallesMapProfile()
        {
            CreateMap<ComprobantesDetalles, ComprobanteDetalleDto>();
            CreateMap<ComprobanteDetalleDto, ComprobantesDetalles>();
        }
    }
}
