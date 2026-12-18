using OrderManagement.Api;
using OrderManagement.Api.HealthChecks;
using OrderManagement.Api.OpenApi;
using OrderManagement.Application;
using OrderManagement.Infrastructure;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, logger) => logger
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services));

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApi();

var app = builder.Build();

await app.Services.InitializeDatabaseAsync(app.Lifetime.ApplicationStopping);

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseSerilogRequestLogging(options => options.GetLevel = (httpContext, _, exception) =>
    exception is not null || httpContext.Response.StatusCode >= StatusCodes.Status500InternalServerError
        ? LogEventLevel.Error
        : httpContext.Request.Path.StartsWithSegments(HealthCheckExtensions.BasePath)
            ? LogEventLevel.Verbose
            : LogEventLevel.Information);

app.UseApiDocumentation();
app.MapControllers();
app.MapApiHealthChecks();

await app.RunAsync();

/// <summary>Entry point; public so integration tests can host the app with WebApplicationFactory.</summary>
public partial class Program
{
}
