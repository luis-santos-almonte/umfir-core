using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using UMFIR.Configuration;
using UMFIR.Web;

namespace UMFIR.EntityFrameworkCore
{
    /* This class is needed to run "dotnet ef ..." commands from command line on development. Not used anywhere else */
    public class UMFIRDbContextFactory : IDesignTimeDbContextFactory<UMFIRDbContext>
    {
        public UMFIRDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<UMFIRDbContext>();
            
            /*
             You can provide an environmentName parameter to the AppConfigurations.Get method. 
             In this case, AppConfigurations will try to read appsettings.{environmentName}.json.
             Use Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") method or from string[] args to get environment if necessary.
             https://docs.microsoft.com/en-us/ef/core/cli/dbcontext-creation?tabs=dotnet-core-cli#args
             */
            var configuration = AppConfigurations.Get(WebContentDirectoryFinder.CalculateContentRootFolder());

            UMFIRDbContextConfigurer.Configure(builder, configuration.GetConnectionString(UMFIRConsts.ConnectionStringName));

            return new UMFIRDbContext(builder.Options);
        }
    }
}
