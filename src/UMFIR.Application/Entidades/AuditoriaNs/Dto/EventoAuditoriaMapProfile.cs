using AutoMapper;
using UMFIR.Entidades.AuditoriaLogNs;

namespace UMFIR.Entidades.AuditoriaNs.Dto
{
    public class EventoAuditoriaMapProfile : Profile
    {
        public EventoAuditoriaMapProfile()
        {
            CreateMap<EventoAuditoria, EventoAuditoriaDto>();
            CreateMap<EventoAuditoriaDto, EventoAuditoria>();
            CreateMap<CreateEventoAuditoriaDto, EventoAuditoria>();
        }
    }
}
