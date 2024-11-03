using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Identity;
using UMFIR.Authorization;
using UMFIR.Entidades.Comprobante;
using UMFIR.Entidades.ComprobanteDetalle;
using UMFIR.Entidades.ComprobanteDetalle.Dto;

namespace UMFIR.Entidades.ComprobanteDetalle
{
    [AbpAuthorize]
    //[AbpAuthorize(PermissionNames.Pages_ComprobanteDetalles)]
    public class ComprobanteDetalleAppService : AsyncCrudAppService<ComprobantesDetalles, ComprobanteDetalleDto, int, PagedComprobanteDetalleResultRequestDto, ComprobanteDetalleDto, ComprobanteDetalleDto>, IComprobanteDetalleAppService
    {
        private readonly IRepository<ComprobantesDetalles, int> _comprobantesDetallesRepository;
        private readonly IRepository<Comprobantes, int> _comprobantesRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public ComprobanteDetalleAppService(
            IRepository<ComprobantesDetalles, int> comprobantesDetallesesRepository,
            IRepository<Comprobantes,  int> comprobantes,
            IAbpSession abpSession,
            LogInManager logInManager) : base(comprobantesDetallesesRepository)
        {
            _comprobantesDetallesRepository = comprobantesDetallesesRepository;
            _comprobantesRepository = comprobantes;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<ComprobanteDetalleDto> CreateAsync(ComprobanteDetalleDto input)
        {
            CheckCreatePermission();
            var comprobanteDetalle = ObjectMapper.Map<ComprobantesDetalles>(input);

            comprobanteDetalle.IDComprobante = input.IDComprobante;
            comprobanteDetalle.Secuencia = input.Secuencia;
            comprobanteDetalle.NumeroComprobante = input.NumeroComprobante;
            comprobanteDetalle.Estado = input.Estado;
            comprobanteDetalle.FechaImpresion = input.FechaImpresion;
            comprobanteDetalle.IsActive = input.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ComprobantesDetalles), input.Id);
            }

            comprobanteDetalle.TenantId = _abpSession.TenantId.Value;
            comprobanteDetalle.CreatedAt = DateTime.Now;
            comprobanteDetalle.UpdatedAt = DateTime.Now;

            var result = await _comprobantesDetallesRepository.InsertAsync(comprobanteDetalle);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        public override async Task<ComprobanteDetalleDto> UpdateAsync(ComprobanteDetalleDto input)
        {
            CheckUpdatePermission();
            var ComprobanteDetalle = await _comprobantesDetallesRepository.GetAsync(input.Id);
            MapToEntity(input, ComprobanteDetalle);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ComprobanteDetalle);
        }

        public override Task<PagedResultDto<ComprobanteDetalleDto>> GetAllAsync(PagedComprobanteDetalleResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = (
                        from detalles in _comprobantesDetallesRepository.GetAll()
                        join comprobante in _comprobantesRepository.GetAll() on detalles.IDComprobante equals
                            comprobante.Id
                        where comprobante.TenantId == _abpSession.TenantId
                        select new ComprobanteDetalleDto()
                        {
                            Id = detalles.Id,
                            Secuencia = detalles.Secuencia,
                            NumeroComprobante = detalles.NumeroComprobante,
                            Estado = detalles.Estado,
                            FechaImpresion = detalles.FechaImpresion,
                            IsActive = detalles.IsActive,
                            Comprobante = comprobante
                        })
                    .Where(x => x.NumeroComprobante.ToLower().Contains(input.Keyword.ToLower()) ||
                                (x.FechaImpresion.ToString().Contains(input.Keyword)) ||
                                x.Comprobante.TipoComprobante.ToLower().Contains(input.Keyword.ToLower()))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<ComprobanteDetalleDto> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ComprobanteDetalleDto>(query.Count(), ObjectMapper.Map<List<ComprobanteDetalleDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ComprobanteDetalleDto>(0, new List<ComprobanteDetalleDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(ComprobanteDetalleDto updateInput, ComprobantesDetalles entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.IDComprobante = updateInput.IDComprobante;
            entity.Secuencia = updateInput.Secuencia;
            entity.NumeroComprobante = updateInput.NumeroComprobante;
            entity.Estado = updateInput.Estado;
            entity.FechaImpresion = updateInput.FechaImpresion;
            entity.IsActive = updateInput.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ComprobantesDetalles), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var comprobanteDetalle = await _comprobantesDetallesRepository.GetAsync(input.Id);

            comprobanteDetalle.Estado = "Anulado";
            comprobanteDetalle.UpdatedAt = DateTime.Now;

            await _comprobantesDetallesRepository.UpdateAsync(comprobanteDetalle);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
