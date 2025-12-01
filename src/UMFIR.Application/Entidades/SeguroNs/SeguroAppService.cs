using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Abp.UI;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.SeguroNs.Dto;

namespace UMFIR.Entidades.SeguroNs
{

     [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_GrupoFinanzas, PermissionNames.Pages_Seguros)]

    public class SeguroAppService : AsyncCrudAppService<Seguros, SeguroDto, int, PagedSeguroResultRequestDto, SeguroDto, SeguroDto>, ISeguroAppService
    {

        private readonly IRepository<Seguros, int> _seguroRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        public SeguroAppService(
            IRepository<Seguros, int> segurosRepository,
             IRepository<Seguros> segurosRepository1,
            IAbpSession abpSession,
           LogInManager logInManager) : base(segurosRepository)
        {
            _seguroRepository = segurosRepository1;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public async Task<Seguros> Registrar(Seguros entity)
        {


            var seguro = _seguroRepository.GetAll()
                                            .Where(x => x.RNC == entity.RNC)
                                            .AsNoTracking()
                                            .FirstOrDefault();

            if (seguro.Id != entity.Id && (seguro != null && seguro.Id > 0))
            {
                throw new UserFriendlyException("Seguros existe", "Este código de paciente ya esta en uso");
            }

            seguro.TenantId = _abpSession.TenantId.Value;
            seguro.UserName = _abpSession.UserId.ToString();
            seguro.IsActive = true;
            seguro.Fecha = DateTime.Now;

            await _seguroRepository.InsertOrUpdateAsync(entity);
            seguro = _seguroRepository.GetAll()
                                          .Where(x => x.RNC == entity.RNC)
                                          .AsNoTracking()
                                          .FirstOrDefault();


            //var listaHistorialClinicoActual = _historialRepository.GetAll()
            //                      .Where(x => x.IdPaciente == entity.Id)
            //                      .ToList();

            //foreach (var item in listaHistorialClinicoActual)
            //{
            //    _historialRepository.Delete(item);
            //}
            //var lista = new List<HistorialClinicoActual>();
            //foreach (var item in entity.ListaHistClinicaActuals)
            //{
            //    item.IdPaciente = entity.Id;
            //    await _historialRepository.InsertOrUpdateAsync(item);
            //    lista.Add(item);
            //}
            //paciente.ListaHistClinicaActuals = lista;


            return seguro;
        }

        public Task<Seguros> getIdentificacion(string cIdentificacion)
        {
            var result = new Seguros();
            if (!String.IsNullOrEmpty(cIdentificacion))
            {
                result = Repository.GetAll()
                                          .Where(x => x.RNC == cIdentificacion)
                                          .FirstOrDefault();

            }

            return Task.FromResult(result);
        }
        public Task<Seguros> getSeguroRiesgoLaboralId(int nTenantId)
        {
            var result = new Seguros();
             
                result = Repository.GetAll()
                                          .Where(x => x.esRiesgoLaboral == true && x.TenantId==nTenantId)
                                          .FirstOrDefault();

             

            return Task.FromResult(result);
        }

        public Task<Seguros> Obtener(int id)
        {
            var result = new Seguros();
            if (id > 0)
            {
                //var listaHistorialClinicoActual = _historialRepository.GetAll()
                //               .Where(x => x.IdPaciente == id)
                //               .ToList();
                result = Repository.GetAll()
                                           .Where(x => x.Id == id)
                                           .FirstOrDefault();
                //result.ListaHistClinicaActuals= listaHistorialClinicoActual;
            }

            return Task.FromResult(result);
        }
        public override async Task<SeguroDto> CreateAsync(SeguroDto input)
        {
            CheckCreatePermission();
            var seguro = ObjectMapper.Map<Seguros>(input);
            seguro.TenantId = 0;
            seguro.UserName = _abpSession.GetUserId().ToString();
            seguro.IsActive = true;
            seguro.Fecha = DateTime.Now;
            seguro.Descripcion = input.Descripcion;
            seguro.Direccion = input.Direccion;
            seguro.Contacto = input.Contacto;
            seguro.Correo = input.Correo;
            seguro.Telefono = input.Telefono;
            seguro.esRiesgoLaboral =  input.esRiesgoLaboral;
            var result = await _seguroRepository.InsertAsync(seguro);
            //var lista = new List<HistorialClinicoActual>();
            //if (!input.ListaHistClinicaActuals.IsNullOrEmpty())
            //{
            //    foreach (var item in input.ListaHistClinicaActuals)
            //    {
            //        item.IdPaciente = input.Id;
            //        await _historialRepository.InsertAsync(item);
            //        lista.Add(item);
            //    }
            //}
            //else {
            //    HistorialClinicoActual hca = new ();
            //    hca.IdPaciente = input.Id;
            //    hca.FechaCreacion = DateTime.Now;
            //    hca.EnfermedadActual = string.Empty;
            //    hca.MotivoConsulta = string.Empty;
            //    await _historialRepository.InsertAsync(hca);
            //    lista.Add(hca);
            //}


            //result.ListaHistClinicaActuals = lista;
            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }
        public override async Task<SeguroDto> UpdateAsync(SeguroDto input)
        {
            CheckUpdatePermission();
            var Seguro = await _seguroRepository.GetAsync(input.Id);
            MapToEntity(input, Seguro);

            //var lista = new List<HistorialClinicoActual>();
            //foreach (var item in input.ListaHistClinicaActuals)
            //{
            //    if (item.IdPaciente == input.Id) { 
            //      await _historialRepository.UpdateAsync(item);
            //    }
            //    lista.Add(item);
            //}
            //paciente.ListaHistClinicaActuals = lista;

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(Seguro);
        }
        public override Task<PagedResultDto<SeguroDto>> GetAllAsync(PagedSeguroResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {


                var query = _seguroRepository.GetAll()
                                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.Descripcion.Contains(input.Keyword)
                                                                                     || x.RNC.Contains(input.Keyword)
                                                                                      || x.Id == int.Parse(input.Keyword))
                                     .ToList();




                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<Seguros> lista = query
                   .Skip(input.SkipCount)
                   .Take(input.MaxResultCount)
                   .ToList();


                var result = new PagedResultDto<SeguroDto>(query.Count(), ObjectMapper.Map<List<SeguroDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<SeguroDto>(0, new List<SeguroDto>());
                return Task.FromResult(result);
            }
        }

        protected override IQueryable<Seguros> CreateFilteredQuery(PagedSeguroResultRequestDto input)
        {

            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                return (IQueryable<Seguros>)Repository.GetAll()
                                          .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => x.Descripcion.Contains(input.Keyword) || x.RNC.Contains(input.Keyword))
                                          ;



                // return (IQueryable<Paciente>)result.ToList();
            }
            catch (Exception e)
            {
                Seguros _pac = new();

                return (IQueryable<Seguros>)_pac;
            }





        }




        protected override void MapToEntity(SeguroDto updateInput, Seguros entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.Descripcion = updateInput.Descripcion;
            entity.Telefono = updateInput.Telefono;
            entity.Correo = updateInput.Correo;
            entity.RNC = updateInput.RNC;
            entity.UserName = _abpSession.UserId.Value.ToString();
            entity.TenantId = 1;// _abpSession.TenantId.Value;
            entity.IsActive = updateInput.IsActive;
            entity.Fecha = DateTime.Now;
            entity.Correo = updateInput.Correo;
            entity.Direccion = updateInput.Direccion;
            entity.esRiesgoLaboral = updateInput.esRiesgoLaboral;
            //if (updateInput.ListaHistClinicaActuals.Count()> 0) { 
            //entity.ListaHistClinicaActuals = updateInput.ListaHistClinicaActuals;
            //}
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var seguro = await _seguroRepository.GetAsync(input.Id);
            await _seguroRepository.DeleteAsync(seguro);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }


    }
}
