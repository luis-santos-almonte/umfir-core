using AutoMapper;
using UMFIR.Entidades.GestionDocumentalNs;

namespace UMFIR.Entidades.DocumentoMedicoNs.Dto
{
    public class DocumentoMedicoMapProfile : Profile
    {
        public DocumentoMedicoMapProfile()
        {
            CreateMap<DocumentoMedico, DocumentoMedicoDto>();
            CreateMap<DocumentoMedicoDto, DocumentoMedico>();
            CreateMap<CreateDocumentoMedicoDto, DocumentoMedico>();
        }
    }
}
