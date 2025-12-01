using Abp.Modules;
using Abp.Reflection.Extensions;
using Castle.Components.DictionaryAdapter;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System.Runtime.InteropServices;
using UMFIR.Configuration;

namespace UMFIR.Web.Host.Startup
{
    [DependsOn(
       typeof(UMFIRWebCoreModule)) 
 ]
    public class UMFIRWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public UMFIRWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(UMFIRWebHostModule).GetAssembly());
        }
    }
}
