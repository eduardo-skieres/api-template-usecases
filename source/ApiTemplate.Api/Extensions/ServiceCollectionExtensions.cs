using ApiTemplate.Application;
using ApiTemplate.Borders.Repositories;
using ApiTemplate.Borders.Resources;
using ApiTemplate.Borders.Shared;
using ApiTemplate.Borders.UseCases.Director;
using ApiTemplate.Borders.UseCases.Genre;
using ApiTemplate.Borders.UseCases.Movie;
using ApiTemplate.Repositories;
using ApiTemplate.UseCases.Director;
using ApiTemplate.UseCases.Genre;
using ApiTemplate.UseCases.Movie;
using Meta.Localization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace ApiTemplate.Api.Extensions;

public static class ServiceCollectionExtensions
{
    private static void AddActorUseCases(IServiceCollection services)
    {
        services.AddScoped<IActorRepository, ActorRepository>();
        services.AddScoped<IDirectorRepository, DirectorRepository>();
        services.AddScoped<IGenreRepository, GenreRepository>();
        services.AddScoped<IMovieRepository, MovieRepository>();
    }

    private static void AddDirectorUseCases(IServiceCollection services)
    {
        services.AddScoped<ICreateDirectorUseCase,  CreateDirectorUseCase>();
        services.AddScoped<IReadDirectorUseCase,    ReadDirectorUseCase>();
        services.AddScoped<IReadAllDirectorUseCase, ReadAllDirectorUseCase>();
        services.AddScoped<IUpdateDirectorUseCase,  UpdateDirectorUseCase>();
        services.AddScoped<IDeleteDirectorUseCase,  DeleteDirectorUseCase>();
    }

    private static void AddGenreUseCases(IServiceCollection services)
    {
        services.AddScoped<ICreateGenreUseCase,  CreateGenreUseCase>();
        services.AddScoped<IReadGenreUseCase,    ReadGenreUseCase>();
        services.AddScoped<IReadAllGenreUseCase, ReadAllGenreUseCase>();
        services.AddScoped<IUpdateGenreUseCase,  UpdateGenreUseCase>();
        services.AddScoped<IDeleteGenreUseCase,  DeleteGenreUseCase>();
    }

    private static void AddMovieUseCases(IServiceCollection services)
    {
        services.AddScoped<ICreateMovieUseCase,  CreateMovieUseCase>();
        services.AddScoped<IReadMovieUseCase,    ReadMovieUseCase>();
        services.AddScoped<IReadAllMovieUseCase, ReadAllMovieUseCase>();
        services.AddScoped<IUpdateMovieUseCase,  UpdateMovieUseCase>();
        services.AddScoped<IDeleteMovieUseCase,  DeleteMovieUseCase>();
    }

    public static IServiceCollection AddDependencies(this IServiceCollection services)
    {
        AddActorUseCases(services);
        AddDirectorUseCases(services);
        AddGenreUseCases(services);
        AddMovieUseCases(services);

        return services;
    }



    public static IServiceCollection AddKeycloakAuthentication(this IServiceCollection services, IConfigurationSection section)
    {
        var url          = section.GetValue<string>("Url");
        var realm        = section.GetValue<string>("Realm");
        var clientId     = section.GetValue<string>("ClientId");
        var clientSecret = section.GetValue<string>("ClientSecret");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(
                options =>
                {
                    options.Authority                 = url;
                    options.Audience                  = "account";
                    options.RequireHttpsMetadata      = false;
                    options.MetadataAddress           = $"{url}/realms/{realm}/.well-known/openid-configuration";
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer   = true,
                        ValidIssuer      = $"{url}/realms/{realm}",
                        ValidateAudience = true,
                        ValidAudience    = "account",
                        ValidateLifetime = true,
                    };
                }
            );

        return services;
    }

    public static IServiceCollection AddLocalization(this IServiceCollection services, string defaultLocale)
    {
        services.AddSingleton<LocalizationMiddleware>();
        services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>(x => new(defaultLocale));
        services.AddScoped(x => x.GetService<IStringLocalizerFactory>()!.Create(typeof(Program)));
        services.AddScoped<Localizer>();

        return services;
    }

    public static IServiceCollection AddSwaggerGenWithBearerSecurityDefinition(this IServiceCollection services)
    {
        services.AddSwaggerGen(
            static x =>
                x.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        Description = "Insira o token(Bearer {token})",
                        In          = ParameterLocation.Header,
                        Name        = "Authorization",
                        Scheme      = "Bearer",
                        Type        = SecuritySchemeType.ApiKey
                    }
                )
        );

        return services;
    }

    public static IServiceCollection AddOpenTelemetry(this IServiceCollection services, IConfigurationSection section, IHostEnvironment hostEnvironment)
    {
        services.AddSingleton(TracerProvider.Default.GetTracer(hostEnvironment.ApplicationName));
        services.AddTransient(typeof(ITraceableLogger<>), typeof(TraceableLogger<>));

        var telemetryBuilder = services.AddOpenTelemetry()
            .ConfigureResource(
                resource => resource
                    .AddService(hostEnvironment.ApplicationName)
                    .AddAttributes(
                        new Dictionary<string, object>()
                        {
                            ["service.environment"] = hostEnvironment.EnvironmentName,
                        }
                    )
            )
            .WithTracing(
                tracing =>
                {
                    tracing
                        .AddSource(hostEnvironment.ApplicationName)
                        .AddAspNetCoreInstrumentation(
                            option =>
                            {
                                option.EnrichWithHttpRequest = (activity, exception) =>
                                {
                                    activity.SetTag("service.environment", hostEnvironment.EnvironmentName);
                                };
                                option.EnrichWithException = (activity, exception) => activity.SetTag("stackTrace", exception.StackTrace);
                            }
                        )
                        .AddHttpClientInstrumentation(
                            options =>
                            {
                                options.EnrichWithHttpRequestMessage  = (activity, httpRequestMessage)  => activity.SetTag("requestVersion", httpRequestMessage.Version);
                                options.EnrichWithHttpResponseMessage = (activity, httpResponseMessage) => activity.SetTag("responseVersion", httpResponseMessage.Version);
                                options.EnrichWithException           = (activity, exception) => activity.SetTag("stackTrace", exception.StackTrace);
                            }
                        )
                        .AddEntityFrameworkCoreInstrumentation(options => options.EnrichWithIDbCommand = (activity, command) => activity.SetTag("db.command", command.CommandText));
                }
            )
            .WithMetrics(x => x
                .AddMeter("Microsoft.AspNetCore.Diagnostics")
                .AddMeter("Microsoft.AspNetCore.Hosting")
                .AddMeter("Microsoft.AspNetCore.Http.Connections")
                .AddMeter("Microsoft.AspNetCore.RateLimiting")
                .AddMeter("Microsoft.AspNetCore.Routing")
                .AddMeter("Microsoft.AspNetCore.Server.Kestrel")
                .AddMeter("System.Net.Http")
            );

        var exporterEndpoint = section.GetValue<string>("ExporterEndpoint");

        if (!string.IsNullOrEmpty(exporterEndpoint))
        {
            telemetryBuilder.UseOtlpExporter(default, new(exporterEndpoint));
        }

        return services;
    }
}
