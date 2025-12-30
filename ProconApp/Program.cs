using ProconApp.Api.Configurations;
using ProconApp.Configurations;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Mappings;
using ProconApp.Infra.Data.Extensions;
using ProconApp.Infra.Data.Repositories;
using FastReport.Data;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);
// Carrega appsettings.json + appsettings.{Ambiente}.json (ex: Production, Development, etc.)
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Log pra confirmar qual arquivo está sendo usado
Console.WriteLine($">>> Ambiente atual: {builder.Environment.EnvironmentName}");


// Configuração do FastReport
FastReport.Utils.RegisteredObjects.AddConnection(typeof(MsSqlDataConnection));

// ===== Logging =====
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);
// ===================

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddEntityFramework(builder.Configuration);
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Configuração de segurança, Cors e outras dependências
SwaggerConfiguration.Configure(builder.Services);
DependencyInjectionConfiguration.Configure(builder.Services);
JwtConfiguration.Configure(builder.Services);
CorsConfiguration.Configure(builder.Services);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(300); // qualquer IP da máquina
});

// Adiciona AutoMapper
builder.Services.AddAutoMapper(typeof(ProfileMap));

var app = builder.Build();

// Configure o pipeline HTTP
// Rodando no IIS, habilitamos Swagger para todos os ambientes
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "ProconApp API V1");
});

// ======= Ajuste para IIS .NET 9 =======
// Comentei UseHttpsRedirection enquanto não tiver HTTPS configurado no IIS
// app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAuthorization();
app.UseCors(CorsConfiguration.PolicyName);

app.MapControllers();
app.Run();

// Para testes e integração com WebApplicationFactory
public partial class Program { }
