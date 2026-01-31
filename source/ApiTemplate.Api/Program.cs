using ApiTemplate.Api.Extensions;
using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Validators;
using ApiTemplate.Repositories;
using FluentValidation;
using Meta.Localization;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<CinemaArchiveContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddValidatorsFromAssemblyContaining<EntityModelValidator<IEntityModel>>();

builder.Services.AddDependencies();
builder.Services.AddKeycloakAuthentication(builder.Configuration.GetSection("Keycloak"));
builder.Services.AddLocalization("en-US");
builder.Services.AddOpenTelemetry(builder.Configuration.GetSection("Telemetry:Oltp"), builder.Environment);
builder.Services.AddSwaggerGenWithBearerSecurityDefinition();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger(x => x.RouteTemplate = "/openapi/{documentName}.json");
    app.MapScalarApiReference();
}

app.MapPost("/health", () => Results.Ok());

app.UseRequestLocalization(new RequestLocalizationOptions() { DefaultRequestCulture = new(new CultureInfo("pt-BR")) });
app.UseMiddleware<LocalizationMiddleware>();
app.UseCors();
app.UseHttpsRedirection();
app.MapControllers();
app.UseAuthentication();
app.UseAuthorization();

app.Run();
