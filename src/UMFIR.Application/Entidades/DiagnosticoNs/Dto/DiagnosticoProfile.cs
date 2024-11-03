using AutoMapper;
using UMFIR.Entidades.AntecedenteFamiliarNs;
using UMFIR.Entidades.AntecedentePersonalPatologicoNs;
using UMFIR.Entidades.AntecedentePersonalPatologicoNs.Dto;
using UMFIR.Entidades.AntecedentHeredoFamiliarNs;
using UMFIR.Entidades.DiagnosticoNs;
using UMFIR.Entidades.DiagnosticoNs.Dto;

namespace UMFIR.Entidades.DiagnosticoNs.Dto
{

    public class DiagnosticoProfile : Profile
    {
        public DiagnosticoProfile()
        {
            CreateMap<Diagnostico, DiagnosticoDto>();
            CreateMap<DiagnosticoDto, Diagnostico>();
        }
    }
}




