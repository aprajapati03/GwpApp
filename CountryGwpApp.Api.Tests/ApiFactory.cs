using System.Net.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using CountryGwpApp.Services.Abstractions;
using CountryGwpApp.Services.Services;
using CountryGwpApp.Data.Abstractions;
using CountryGwpApp.Data.Repositories;
using CountryGwpService.Middleware;
using Microsoft.AspNetCore.Builder;

namespace CountryGwpApp.Api.Tests
{
    public class ApiFactory : IDisposable
    {
        private IHost _host;
        public HttpClient Client { get; }

        public ApiFactory()
        {
            _host = new HostBuilder()
                .ConfigureWebHost(web =>
                {
                    web.UseTestServer();
                    web.ConfigureServices(services =>
                    {
                        services.AddMemoryCache();
                        services.AddControllers().AddApplicationPart(typeof(Controllers.CountryGwpController).Assembly);

                        services.AddSingleton<IGwpRepository, GwpRepository>();
                        services.AddScoped<IGwpService, GwpService>();
                    });
                    web.Configure(app =>
                    {
                        app.UseRouting();
                        app.UseMiddleware<ErrorHandlingMiddleware>();
                        app.UseEndpoints(endpoints =>
                        {
                            endpoints.MapControllers();
                        });
                    });
                })
                .Start();

            Client = _host.GetTestClient();
        }

        public void Dispose()
        {
            Client?.Dispose();
            _host?.Dispose();
        }
    }
}
