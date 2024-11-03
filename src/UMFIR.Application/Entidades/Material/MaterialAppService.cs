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
using UMFIR.Entidades.Material;
using UMFIR.Entidades.Material.Dto;

namespace UMFIR.Entidades.Material
{
    [AbpAuthorize]
    //[AbpAuthorize(PermissionNames.Pages_Materiales)]
    public class MaterialAppService : AsyncCrudAppService<Materiales, MaterialDto, int, PagedMaterialResultRequestDto, MaterialDto, MaterialDto>, IMaterialAppService
    {
        private readonly IRepository<Materiales, int> _materialRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public MaterialAppService(
            IRepository<Materiales, int> materialesRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(materialesRepository)
        {
            _materialRepository = materialesRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<MaterialDto> CreateAsync(MaterialDto input)
        {
            CheckCreatePermission();
            var material = ObjectMapper.Map<Materiales>(input);

            material.Descripcion = input.Descripcion;
            material.Precio = input.Precio;
            material.Stock = input.Stock;
            material.AplicaStock = input.AplicaStock;
            material.IsActive = input.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(Materiales), input.Id);
            }

            material.TenantId = _abpSession.TenantId.Value;
            material.CreatedAt = DateTime.Now;
            material.UpdatedAt = DateTime.Now;

            var result = await _materialRepository.InsertAsync(material);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        public override async Task<MaterialDto> UpdateAsync(MaterialDto input)
        {
            CheckUpdatePermission();
            var Material = await _materialRepository.GetAsync(input.Id);
            MapToEntity(input, Material);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(Material);
        }

        public override Task<PagedResultDto<MaterialDto>> GetAllAsync(PagedMaterialResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = _materialRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                        x.Descripcion.ToLower().Contains(input.Keyword.ToLower())
                        || (int.TryParse(input.Keyword, out id) && x.Precio == id)
                        || (int.TryParse(input.Keyword, out id) && x.Id == id)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<Materiales> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<MaterialDto>(query.Count(), ObjectMapper.Map<List<MaterialDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<MaterialDto>(0, new List<MaterialDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(MaterialDto updateInput, Materiales entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.Descripcion = updateInput.Descripcion;
            entity.Precio = updateInput.Precio;
            entity.Stock = updateInput.Stock;
            entity.AplicaStock = updateInput.AplicaStock;
            entity.IsActive = updateInput.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(Materiales), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var material = await _materialRepository.GetAsync(input.Id);
            await _materialRepository.DeleteAsync(material);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
