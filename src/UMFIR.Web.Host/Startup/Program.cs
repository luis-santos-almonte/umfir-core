using Abp.AspNetCore.Dependency;
using Abp.Dependency;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using System;

namespace UMFIR.Web.Host.Startup
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Linea para evitar problemas con la fecha y hora en la base de datos
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            var tracerProvider = Sdk.CreateTracerProviderBuilder()
            .AddConsoleExporter()
          .Build();

            CreateHostBuilder(args).Build().Run();
        }

        internal static IHostBuilder CreateHostBuilder(string[] args) =>
            Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                })
                .UseCastleWindsor(IocManager.Instance.IocContainer);
    }
}
