using Abp.AspNetCore.Dependency;
using Abp.Dependency;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting; 
using System;

using OpenTelemetry;
using OpenTelemetry.Trace;
using Grafana.OpenTelemetry;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Metrics;
using OpenTelemetry.Logs;

namespace UMFIR.Web.Host.Startup
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Linea para evitar problemas con la fecha y hora en la base de datos
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
              var tracerProvider = Sdk.CreateTracerProviderBuilder()
            .UseGrafana()
            .AddConsoleExporter()
            .Build();
                      var meterProvider = Sdk.CreateMeterProviderBuilder()
                        .UseGrafana()
                        .AddConsoleExporter()
                        .Build();
                      var loggerFactory = LoggerFactory.Create(builder =>
                    {
                        builder.AddOpenTelemetry(logging =>
                        {
                            logging.UseGrafana()
                                .AddConsoleExporter();
                        });
                    });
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
