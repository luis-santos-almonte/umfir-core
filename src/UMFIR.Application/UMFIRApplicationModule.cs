using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using UMFIR.Authorization;

namespace UMFIR
{
    [DependsOn(
        typeof(UMFIRCoreModule),
        typeof(AbpAutoMapperModule))]
    public class UMFIRApplicationModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.Authorization.Providers.Add<UMFIRAuthorizationProvider>();
        }

        public override void Initialize()
        {
            var thisAssembly = typeof(UMFIRApplicationModule).GetAssembly();

            IocManager.RegisterAssemblyByConvention(thisAssembly);

            // Register FileScannerRepository
         
            Configuration.Modules.AbpAutoMapper().Configurators.Add(
                // Scan the assembly for classes which inherit from AutoMapper.Profile
                cfg => cfg.AddMaps(thisAssembly)
            );
        }
    }
}
