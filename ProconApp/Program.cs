using ProconApp.Api.Configurations;
using ProconApp.Configurations;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Mappings;
using ProconApp.Infra.Data.Extensions;
using ProconApp.Infra.Data.Repositories;
using FastReport.Data;

var builder = WebApplication.CreateBuilder(args);

// Configuração do FastReport
FastReport.Utils.RegisteredObjects.AddConnection(typeof(MsSqlDataConnection));

// Add services to the container.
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

// Adiciona AutoMapper
builder.Services.AddAutoMapper(typeof(ProfileMap));
//builder.Services.AddControllers()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
//    });
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();  // Ativa o Swagger
    app.UseSwaggerUI(options =>
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    });
}

app.UseAuthorization(); 

app.UseHttpsRedirection();
app.MapControllers();
app.UseCors(CorsConfiguration.PolicyName);
app.Run();

public partial class Program { }
