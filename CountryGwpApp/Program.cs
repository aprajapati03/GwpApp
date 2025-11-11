using CountryGwpApp.Data.Abstractions;
using CountryGwpApp.Data.Repositories;
using CountryGwpApp.Services.Abstractions;
using CountryGwpApp.Services.Services;
using CountryGwpService.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(opts =>
{
    opts.ListenLocalhost(9091);
});

builder.Services.AddMemoryCache();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IGwpRepository, GwpRepository>();
builder.Services.AddScoped<IGwpService, GwpService>();

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();