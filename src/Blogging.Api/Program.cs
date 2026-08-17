using Blogging.Api.Extensions;
using Blogging.Application;
using Blogging.Infrastructure;
using Blogging.Infrastructure.Persistence;
using Blogging.Infrastructure.Seed;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

const string ServiceName = "Blogging.Api";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiServices(builder.Configuration);
builder.Services.AddObservability(builder.Configuration, ServiceName);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// ── Dedicated schema command: `dotnet Blogging.Api.dll database migrate [--seed]`
// Run as a one-shot job in production so migrations are gated, not tied to boot.
if (args is ["database", "migrate", ..])
{
    await RunDatabaseMigrationAsync(app, seed: args.Contains("--seed"));
    return;
}

// Trust X-Forwarded-* from the ingress/load balancer that terminates TLS.
app.UseForwardedHeaders(new Microsoft.AspNetCore.Builder.ForwardedHeadersOptions
{
    ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor
                       | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto,
});

app.UseExceptionHandler();

// HSTS + HTTPS redirection only when the app is actually served over TLS.
// In containers, TLS terminates at the ingress/load balancer, so this stays
// off (Https:Enabled=false) and the app speaks plain HTTP behind the proxy.
if (app.Configuration.GetValue<bool>("Https:Enabled"))
{
    if (!app.Environment.IsDevelopment())
    {
        app.UseHsts();
    }

    app.UseHttpsRedirection();
}

app.UseCors();

// Swagger: always in Development, otherwise only when explicitly enabled
// (Swagger:Enabled=true) so it stays off by default in production.
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (app.Environment.IsDevelopment())
{
    // Convenience only: never auto-migrate outside Development.
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<BloggingDbContext>();
    await DatabaseInitializer.MigrateAsync(dbContext);
    await DatabaseInitializer.SeedAsync(dbContext);
}

app.MapControllers();

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = registration => registration.Tags.Contains("ready"),
});

app.Run();
return;

static async Task RunDatabaseMigrationAsync(WebApplication app, bool seed)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<BloggingDbContext>();
    await DatabaseInitializer.MigrateAsync(dbContext);
    if (seed)
    {
        await DatabaseInitializer.SeedAsync(dbContext);
    }
}

// Exposed so the integration-test WebApplicationFactory can reference the entry point.
public partial class Program;
