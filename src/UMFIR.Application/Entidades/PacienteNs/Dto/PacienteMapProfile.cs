using AutoMapper;

namespace UMFIR.Entidades.PacienteNs.Dto
{
    public class HistorialClinicoActualMapProfile : Profile
    {
        public HistorialClinicoActualMapProfile()
        {
            CreateMap<Paciente, PacienteDto>();
            CreateMap<PacienteDto, Paciente>();
            CreateMap<ExamenFisicoPaciente, ExamenFisicoPacienteDto>();
            CreateMap<ExamenFisicoPacienteDto, ExamenFisicoPaciente>();

        }
    }
}



