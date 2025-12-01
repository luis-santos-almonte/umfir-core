using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.DocumentoMedicoNs.Dto;
using UMFIR.Entidades.GestionDocumentalNs;
using UMFIR.Entidades.PacienteNs;

namespace UMFIR.Entidades.DocumentoMedicoNs
{
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_Pacientes)]
    public class DocumentoMedicoAppService : AsyncCrudAppService<DocumentoMedico, DocumentoMedicoDto, int, PagedDocumentoMedicoResultRequestDto, CreateDocumentoMedicoDto, DocumentoMedicoDto>, IDocumentoMedicoAppService
    {
        private readonly IRepository<DocumentoMedico> _repository;
        private readonly IRepository<Paciente> _pacienteRepository;

        public DocumentoMedicoAppService(
            IRepository<DocumentoMedico> repository,
            IRepository<Paciente> pacienteRepository
        ) : base(repository)
        {
            _repository = repository;
            _pacienteRepository = pacienteRepository;
        }

        [HttpGet]
        public async Task<PagedResultDto<DocumentoMedicoDto>> GetDocumentosConFiltros(PagedDocumentoMedicoResultRequestDto input)
        {
            var query = from doc in _repository.GetAll()
                        join paciente in _pacienteRepository.GetAll() on doc.PacienteId equals paciente.Id into pacientes
                        from paciente in pacientes.DefaultIfEmpty()
                        where doc.IsActive
                        select new DocumentoMedicoDto
                        {
                            Id = doc.Id,
                            CodigoDocumento = doc.CodigoDocumento,
                            PacienteId = doc.PacienteId,
                            CitaId = doc.CitaId,
                            ReclamoSeguroId = doc.ReclamoSeguroId,
                            TipoDocumento = doc.TipoDocumento,
                            Categoria = doc.Categoria,
                            Titulo = doc.Titulo,
                            Descripcion = doc.Descripcion,
                            RutaArchivo = doc.RutaArchivo,
                            NombreArchivo = doc.NombreArchivo,
                            ExtensionArchivo = doc.ExtensionArchivo,
                            TamanoArchivo = doc.TamanoArchivo,
                            MimeType = doc.MimeType,
                            FechaCreacion = doc.FechaCreacion,
                            FechaDocumento = doc.FechaDocumento,
                            CreadoPor = doc.CreadoPor,
                            MedicoResponsable = doc.MedicoResponsable,
                            NivelConfidencialidad = doc.NivelConfidencialidad,
                            RequiereAutorizacion = doc.RequiereAutorizacion,
                            AutorizadoPor = doc.AutorizadoPor,
                            FechaAutorizacion = doc.FechaAutorizacion,
                            EstadoDocumento = doc.EstadoDocumento,
                            EsFirmadoDigitalmente = doc.EsFirmadoDigitalmente,
                            Version = doc.Version,
                            DocumentoPadreId = doc.DocumentoPadreId,
                            Etiquetas = doc.Etiquetas,
                            EsArchivado = doc.EsArchivado,
                            FechaArchivado = doc.FechaArchivado,
                            UbicacionFisica = doc.UbicacionFisica,
                            ContadorAccesos = doc.ContadorAccesos,
                            IsActive = doc.IsActive,
                            NombrePaciente = paciente != null ? paciente.NombresCompleto : ""
                        };

            // Aplicar filtros
            if (input.PacienteId.HasValue)
                query = query.Where(x => x.PacienteId == input.PacienteId.Value);

            if (input.CitaId.HasValue)
                query = query.Where(x => x.CitaId == input.CitaId.Value);

            if (!string.IsNullOrWhiteSpace(input.TipoDocumento))
                query = query.Where(x => x.TipoDocumento == input.TipoDocumento);

            if (!string.IsNullOrWhiteSpace(input.Categoria))
                query = query.Where(x => x.Categoria == input.Categoria);

            if (!string.IsNullOrWhiteSpace(input.EstadoDocumento))
                query = query.Where(x => x.EstadoDocumento == input.EstadoDocumento);

            if (input.FechaDesde.HasValue)
                query = query.Where(x => x.FechaCreacion >= input.FechaDesde.Value);

            if (input.FechaHasta.HasValue)
                query = query.Where(x => x.FechaCreacion <= input.FechaHasta.Value);

            if (!string.IsNullOrWhiteSpace(input.NivelConfidencialidad))
                query = query.Where(x => x.NivelConfidencialidad == input.NivelConfidencialidad);

            if (input.EsArchivado.HasValue)
                query = query.Where(x => x.EsArchivado == input.EsArchivado.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.FechaCreacion)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            return new PagedResultDto<DocumentoMedicoDto>(totalCount, items);
        }

        [HttpGet]
        public async Task<List<DocumentoMedicoDto>> GetDocumentosPorPaciente(int pacienteId)
        {
            var documentos = await _repository.GetAll()
                .Where(x => x.PacienteId == pacienteId && x.IsActive)
                .OrderByDescending(x => x.FechaCreacion)
                .ToListAsync();

            return ObjectMapper.Map<List<DocumentoMedicoDto>>(documentos);
        }

        [HttpGet]
        public async Task<List<DocumentoMedicoDto>> GetDocumentosPorCita(int citaId)
        {
            var documentos = await _repository.GetAll()
                .Where(x => x.CitaId == citaId && x.IsActive)
                .OrderByDescending(x => x.FechaCreacion)
                .ToListAsync();

            return ObjectMapper.Map<List<DocumentoMedicoDto>>(documentos);
        }

        [HttpPost]
        public async Task ArchivarDocumento(int id)
        {
            var documento = await _repository.GetAsync(id);
            documento.EsArchivado = true;
            documento.FechaArchivado = DateTime.Now;
            documento.ModificadoPor = AbpSession.UserId?.ToString();
            documento.FechaModificacion = DateTime.Now;
            await _repository.UpdateAsync(documento);
        }

        [HttpPost]
        public async Task AutorizarDocumento(int id, string autorizadoPor)
        {
            var documento = await _repository.GetAsync(id);
            documento.AutorizadoPor = autorizadoPor;
            documento.FechaAutorizacion = DateTime.Now;
            documento.EstadoDocumento = "Aprobado";
            documento.ModificadoPor = AbpSession.UserId?.ToString();
            documento.FechaModificacion = DateTime.Now;
            await _repository.UpdateAsync(documento);
        }

        [HttpPost]
        public async Task IncrementarContadorAccesos(int id)
        {
            var documento = await _repository.GetAsync(id);
            documento.ContadorAccesos++;
            documento.FechaUltimoAcceso = DateTime.Now;
            await _repository.UpdateAsync(documento);
        }

        public override async Task<DocumentoMedicoDto> CreateAsync(CreateDocumentoMedicoDto input)
        {
            var entity = ObjectMapper.Map<DocumentoMedico>(input);
            entity.FechaCreacion = DateTime.Now;
            entity.CreadoPor = AbpSession.UserId?.ToString();
            entity.IsActive = true;
            entity.TenantId = AbpSession.TenantId ?? 0;
            entity.Version = 1;
            entity.ContadorAccesos = 0;
            entity.EstadoDocumento = "Borrador";
            entity.CodigoDocumento = GenerarCodigoDocumento();

            await _repository.InsertAsync(entity);
            await CurrentUnitOfWork.SaveChangesAsync();

            return ObjectMapper.Map<DocumentoMedicoDto>(entity);
        }

        private string GenerarCodigoDocumento()
        {
            return $"DOC-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
