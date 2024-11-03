using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using UMFIR.EntityFrameworkCore;
using UMFIR.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace UMFIR.Web.Tests
{
    [DependsOn(
        typeof(UMFIRWebMvcModule),
        typeof(AbpAspNetCoreTestBaseModule)
    )]
    public class UMFIRWebTestModule : AbpModule
    {
        public UMFIRWebTestModule(UMFIREntityFrameworkModule abpProjectNameEntityFrameworkModule)
        {
            abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
        } 
        
        public override void PreInitialize()
        {
            Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(UMFIRWebTestModule).GetAssembly());
        }
        
        public override void PostInitialize()
        {
            IocManager.Resolve<ApplicationPartManager>()
                .AddApplicationPartsIfNotAddedBefore(typeof(UMFIRWebMvcModule).Assembly);
        }
    }
}