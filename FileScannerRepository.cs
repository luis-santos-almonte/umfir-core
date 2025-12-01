csharp src/UMFIR.Application/Entidades/DocumentoNs/FileScannerRepository.cs
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using Abp.UI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;
using Tesseract;
using UMFIR.Entidades.DocumentoNs;
using UMFIR.Shared;
using System.Text.Json;

namespace UMFIR.Entidades.DocumentoNs
{
    public class FileScannerRepository : IFileScannerRepository
    {
        private readonly IWebHostEnvironment _env;
        private readonly IRepository<AppDocument> _appDocumentRepository;
        private readonly IRepository<DocumentoEscaneado> _documentoEscaneadoRepository;
        private readonly IAbpSession _abpSession;

        public FileScannerRepository(
            IWebHostEnvironment env,
            IRepository<AppDocument> appDocumentRepository,
            IRepository<DocumentoEscaneado> documentoEscaneadoRepository,
            IAbpSession abpSession)
        {
            _env = env;
            _appDocumentRepository = appDocumentRepository;
            _documentoEscaneadoRepository = documentoEscaneadoRepository;
            _abpSession = abpSession;
        }

        public async Task<DocumentScanResultDto> SaveAndScanAsync(IFormFile file, int relatedEntityId = 0, string relatedEntityType = null)
        {
            if (file == null) throw new ArgumentNullException(nameof(file));

            var folder = Path.Combine(_env.ContentRootPath, "Documents", DateTime.UtcNow.ToString("yyyyMMdd"));
            Directory.CreateDirectory(folder);

            var safeName = $"{Guid.NewGuid():N}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(folder, safeName);

            try
            {
                await using (var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 8192, useAsync: true))
                {
                    await file.CopyToAsync(stream);
                    await stream.FlushAsync();
                }

                // registrar AppDocument
                var appDoc = new AppDocument
                {
                    TenantId = _abpSession.TenantId,
                    ModuleName = relatedEntityType ?? "General",
                    Identifier = relatedEntityId > 0 ? relatedEntityId.ToString() : null,
                    FileName = safeName,
                    OriginalFileName = file.FileName,
                    FilePath = filePath,
                    MimeType = file.ContentType,
                    FileSize = file.Length,
                    UploadDate = DateTime.UtcNow,
                    IsActive = true,
                    RelatedEntityId = relatedEntityId,
                    RelatedEntityType = relatedEntityType
                };

                await _appDocumentRepository.InsertAsync(appDoc);

                // extraer texto según tipo
                string text = null;
                int pageCount = 0;
                if (file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    text = await ExtractTextFromPdfAsync(filePath);
                    pageCount = text?.Split('\f').Length ?? 0;
                }
                else
                {
                    text = await ExtractTextFromImageAsync(filePath);
                    pageCount = 1;
                }

                // extraer campos sencillos (puedes extender)
                var extracted = ExtractSimpleFields(text);

                var documento = new DocumentoEscaneado
                {
                    AppDocumentId = appDoc.Id,
                    FilePath = filePath,
                    OriginalFileName = file.FileName,
                    MimeType = file.ContentType,
                    FileSize = file.Length,
                    ExtractedText = text,
                    ExtractedFieldsJson = JsonSerializer.Serialize(extracted),
                    PageCount = pageCount,
                    EstadoProcesamiento = "Processed",
                    RelatedEntityId = relatedEntityId,
                    RelatedEntityType = relatedEntityType,
                    TenantId = _abpSession.TenantId
                };

                await _documentoEscaneadoRepository.InsertAsync(documento);

                return new DocumentScanResultDto
                {
                    DocumentoEscaneadoId = documento.Id,
                    AppDocumentId = appDoc.Id,
                    FilePath = filePath,
                    ExtractedText = text,
                    PageCount = pageCount,
                    FileSize = file.Length,
                    ExtractedFieldsJson = documento.ExtractedFieldsJson
                };
            }
            catch (Exception ex)
            {
                if (File.Exists(filePath)) { try { File.Delete(filePath); } catch { } }
                throw new UserFriendlyException("Error al guardar/procesar el archivo", ex.Message);
            }
        }

        public async Task<DocumentoEscaneado> GetDocumentoEscaneadoAsync(int id)
        {
            return await _documentoEscaneadoRepository.GetAsync(id);
        }

        public Task<string> ExtractTextFromPdfAsync(string filePath)
        {
            if (!File.Exists(filePath)) throw new UserFriendlyException("Archivo no encontrado");

            var sb = new StringBuilder();
            using (var pdf = PdfDocument.Open(filePath))
            {
                foreach (var page in pdf.GetPages())
                {
                    sb.AppendLine(page.Text);
                    sb.Append('\f');
                }
            }
            return Task.FromResult(sb.ToString());
        }

        public Task<string> ExtractTextFromImageAsync(string filePath)
        {
            if (!File.Exists(filePath)) throw new UserFriendlyException("Archivo no encontrado");

            var tessData = Path.Combine(_env.ContentRootPath, "tessdata");
            if (!Directory.Exists(tessData))
                throw new UserFriendlyException("tessdata no encontrado. Añade los modelos de Tesseract en la carpeta 'tessdata'.");

            using var engine = new TesseractEngine(tessData, "spa", EngineMode.Default);
            using var img = Pix.LoadFromFile(filePath);
            using var page = engine.Process(img);
            var text = page.GetText();
            return Task.FromResult(text);
        }

        // heurística básica: extrae cédula, fecha y nombre
        private object ExtractSimpleFields(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new { };

            string cedula = null;
            var cedMatch = System.Text.RegularExpressions.Regex.Match(text, @"\b\d{3}-\d{7}-\d\b");
            if (cedMatch.Success) cedula = cedMatch.Value;

            string fecha = null;
            var dateMatch = System.Text.RegularExpressions.Regex.Match(text, @"\b(0?[1-9]|[12][0-9]|3[01])[-\/](0?[1-9]|1[012])[-\/](\d{4})\b");
            if (dateMatch.Success) fecha = dateMatch.Value;

            string nombre = null;
            var nameMatch = System.Text.RegularExpressions.Regex.Match(text, @"([A-ZÁÉÍÓÚÑ][a-záéíóúñ]+(?:\s+[A-ZÁÉÍÓÚÑ][a-záéíóúñ]+){1,3})");
            if (nameMatch.Success) nombre = nameMatch.Value.Trim();

            return new { Cedula = cedula, Fecha = fecha, Nombre = nombre };
        }
    }
}