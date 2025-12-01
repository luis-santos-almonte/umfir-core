using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore.Repositories;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.Comprobante.Dto;
using UMFIR.Entidades.ComprobanteDetalle;

namespace UMFIR.Entidades.Comprobante
{ 
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_Comprobantes, PermissionNames.Pages_GrupoFinanzas)]


    public class ComprobanteAppService : AsyncCrudAppService<Comprobantes, ComprobanteDto, int, PagedComprobanteResultRequestDto, ComprobanteDto, ComprobanteDto>, IComprobanteAppService
    {
        private readonly IRepository<Comprobantes, int> _comprobanteRepository;
        private readonly IRepository<ComprobantesDetalles, int> _comprobanteDetalleRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public ComprobanteAppService(
            IRepository<Comprobantes, int> comprobantesRepository,
            IRepository<ComprobantesDetalles, int> comprobantesDetallesRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(comprobantesRepository)
        {
            _comprobanteRepository = comprobantesRepository;
            _comprobanteDetalleRepository = comprobantesDetallesRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<ComprobanteDto> CreateAsync(ComprobanteDto input)
        {
            CheckCreatePermission();
            try
            {
                var comprobante = ObjectMapper.Map<Comprobantes>(input);

                comprobante.TipoComprobante = input.TipoComprobante;
                comprobante.Constante = input.Constante;
                comprobante.Digitos = input.Digitos;
                comprobante.Inicio = input.Inicio;
                comprobante.Fin = input.Fin;
                comprobante.FechaInicio = input.FechaInicio;
                comprobante.FechaFin = input.FechaFin;
                comprobante.IsActive = input.IsActive;

                if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
                {
                    throw new EntityNotFoundException(typeof(Comprobantes), input.Id);
                }

                comprobante.TenantId = _abpSession.TenantId.Value;
                comprobante.CreatedAt = DateTime.Now;
                comprobante.UpdatedAt = DateTime.Now;

                int id = await _comprobanteRepository.InsertAndGetIdAsync(comprobante);

                //await CurrentUnitOfWork.SaveChangesAsync();

                List<ComprobantesDetalles> detallles = new List<ComprobantesDetalles>();

                for (int i = comprobante.Inicio; i <= (comprobante.Fin); i++)
                {
                    int secuencia = i;

                    var comprobanteDetalle = new ComprobantesDetalles();

                    comprobanteDetalle.IDComprobante = id;
                    comprobanteDetalle.Secuencia = secuencia;
                    comprobanteDetalle.NumeroComprobante =
                        $"{comprobante.Constante}{secuencia.ToString().PadLeft(comprobante.Digitos, '0')}";
                    comprobanteDetalle.Estado = "Activo";
                    comprobanteDetalle.FechaImpresion = null;
                    comprobanteDetalle.IsActive = input.IsActive;

                    comprobanteDetalle.TenantId = _abpSession.TenantId.Value;
                    comprobanteDetalle.CreatedAt = DateTime.Now;
                    comprobanteDetalle.UpdatedAt = DateTime.Now;

                    detallles.Add(comprobanteDetalle);
                }

                await _comprobanteDetalleRepository.InsertRangeAsync(detallles);

                await CurrentUnitOfWork.SaveChangesAsync();

                var result = await _comprobanteRepository.GetAsync(id);

                return MapToEntityDto(result);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public override async Task<ComprobanteDto> UpdateAsync(ComprobanteDto input)
        {
            CheckUpdatePermission();
            var Comprobante = await _comprobanteRepository.GetAsync(input.Id);

            MapToEntity(input, Comprobante);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(Comprobante);
        }

        public override Task<PagedResultDto<ComprobanteDto>> GetAllAsync(PagedComprobanteResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = _comprobanteRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                        x.TipoComprobante.ToLower().Contains(input.Keyword.ToLower())
                        || x.Constante.ToLower().Contains(input.Keyword.ToLower())
                        || (int.TryParse(input.Keyword, out id) && x.Id == id)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<Comprobantes> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ComprobanteDto>(query.Count(), ObjectMapper.Map<List<ComprobanteDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ComprobanteDto>(0, new List<ComprobanteDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(ComprobanteDto updateInput, Comprobantes entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.TipoComprobante = updateInput.TipoComprobante;
            entity.Constante = updateInput.Constante;
            entity.Digitos = updateInput.Digitos;
            entity.Inicio = updateInput.Inicio;
            entity.Fin = updateInput.Fin;
            entity.FechaInicio = updateInput.FechaInicio;
            entity.FechaFin = updateInput.FechaFin;
            entity.IsActive = updateInput.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(Comprobantes), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var comprobante = await _comprobanteRepository.GetAsync(input.Id);

            var comprobanteDetalles = _comprobanteDetalleRepository.GetAll()
                .Where(x => x.IsActive && x.Estado.Equals("Activo")).ToList();

            foreach (ComprobantesDetalles detalle in comprobanteDetalles)
            {
                detalle.Estado = "Anulado";
                detalle.UpdatedAt = DateTime.Now;

                await _comprobanteDetalleRepository.UpdateAsync(detalle);
            }

            //await _comprobanteRepository.DeleteAsync(comprobante);
            comprobante.IsActive = false;
            await _comprobanteRepository.UpdateAsync(comprobante);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
