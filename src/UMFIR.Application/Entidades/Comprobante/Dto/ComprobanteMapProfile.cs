using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace UMFIR.Entidades.Comprobante.Dto
{
    public class ComprobantesMapProfile : Profile
    {
        public ComprobantesMapProfile()
        {
            CreateMap<Comprobantes, ComprobanteDto>();
            CreateMap<ComprobanteDto, Comprobantes>();
        }
    }
}
