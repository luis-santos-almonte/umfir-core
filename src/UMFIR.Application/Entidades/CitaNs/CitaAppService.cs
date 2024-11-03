using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Linq.Extensions;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using UMFIR.Authorization;
using UMFIR.Editions;
using UMFIR.Entidades.CitaNs.Dto;

namespace UMFIR.Entidades.CitaNs
{
    [AbpAuthorize(PermissionNames.Pages_Citas)]
    public class CitaAppService : AsyncCrudAppService<Cita, CitaDto, int, PagedCitaResultRequestDto, CitaDto, CitaDto>, ICitappService
    {
        private readonly EditionManager _editionManager;
        public CitaAppService(IRepository<Cita> repository, EditionManager editionManager) : base(repository)
        {
            _editionManager = editionManager;
        }



        protected override IQueryable<Cita> CreateFilteredQuery(PagedCitaResultRequestDto input)
        {
            return Repository.GetAll()
                .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.NombreApellido.Contains(input.Keyword) || x.Telefono.Contains(input.Keyword))
                .WhereIf(input.IsActive.HasValue, x => x.IsActive == input.IsActive);
        }

        protected override void MapToEntity(CitaDto updateInput, Cita entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.NombreApellido = updateInput.NombreApellido;
            entity.Telefono = updateInput.Telefono;
            entity.IsActive = updateInput.IsActive;
        }


        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}

