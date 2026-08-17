using Asp.Versioning;
using Blogging.Api.Serialization;
using Blogging.Api.Validation;
using Blogging.Infrastructure.Persistence;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Blogging.Api.Extensions;

public static class ApiServicesExtensions
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Strategy-backed formatters + global validation filter.
        services.AddControllers(options =>
        {
            options.AddPayloadFormatters();
            options.Filters.Add<ValidationFilter>();
        });

        services.AddValidatorsFromAssemblyContaining<CreatePostApiRequestValidator>();

        // RFC 9457 ProblemDetails for every error path (including framework 4xx).
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = ctx =>
            {
                ctx.ProblemDetails.Instance = ctx.HttpContext.Request.Path;
                ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
            };
        });
        services.AddExceptionHandler<GlobalExceptionHandler>();

        // API versioning (URL segment + header), ready for the JSON→XML evolution.
        services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = ApiVersionReader.Combine(
                    new HeaderApiVersionReader("X-Api-Version"),
                    new QueryStringApiVersionReader("api-version"));
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
            });

        // Liveness (process up) vs readiness (can reach the database).
        services.AddHealthChecks()
            .AddDbContextCheck<BloggingDbContext>("database", tags: new[] { "ready" });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Blogging API",
                Version = "v1",
            });
        });

        // Locked-down CORS: allow explicit origins from config, nothing by default.
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        services.AddCors(options =>
            options.AddDefaultPolicy(policy =>
            {
                if (allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
                }
            }));

        return services;
    }
}
