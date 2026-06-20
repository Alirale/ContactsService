using ContactsService.Application.Diagnostics;
using ContactsService.Presentation.Observability;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Sinks.OpenTelemetry;

namespace ContactsService.Presentation.Extensions;

public static class ObservabilityExtensions
{
    public static WebApplicationBuilder AddObservability(this WebApplicationBuilder builder)
    {
        var otlpEndpoint = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] ?? "http://localhost:4317";
        builder.Services.AddSerilog(config => config
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.OpenTelemetry(options =>
            {
                options.Endpoint = otlpEndpoint;
                options.Protocol = OtlpProtocol.Grpc;
                options.ResourceAttributes = new Dictionary<string, object> { ["service.name"] = ContactsTelemetry.ServiceName };
            }));

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(ContactsTelemetry.ServiceName))
            .WithTracing(tracing => tracing
                .AddSource(ApplicationDiagnostics.Name)
                .AddAspNetCoreInstrumentation()
                .AddOtlpExporter())
            .WithMetrics(metrics => metrics
                .AddMeter(ContactsTelemetry.ServiceName)
                .AddMeter(ApplicationDiagnostics.Name)
                .AddAspNetCoreInstrumentation()
                .AddRuntimeInstrumentation()
                .AddProcessInstrumentation()
                .AddOtlpExporter());

        return builder;
    }
}