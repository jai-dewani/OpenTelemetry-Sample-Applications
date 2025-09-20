using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Logs;
using OpenTelemetry.Trace;
using OpenTelemetry.Resources;
using OpenTelemetry.Exporter;
using OpenTelemetry;

namespace OpenTelemetryConsoleLogger
{
    public class Program
    {
        private static readonly ActivitySource ActivitySource = new("OpenTelemetryConsoleLogger");

        public static async Task Main(string[] args)
        {
            // Add tracing provider
            using var tracerProvider = Sdk.CreateTracerProviderBuilder()
                .AddSource("OpenTelemetryConsoleLogger")
                .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("OpenTelemetryConsoleLogger"))
                .AddConsoleExporter()
                .AddOtlpExporter(otlpOptions =>
                {
                    otlpOptions.Endpoint = new Uri("http://localhost:5341/ingest/otlp/v1/traces");
                    otlpOptions.Protocol = OtlpExportProtocol.HttpProtobuf;
                })
                .Build();

            using var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddOpenTelemetry(options =>
                {
                    options.AddConsoleExporter();
                    options.AddOtlpExporter(otlpOptions =>
                    {
                        otlpOptions.Endpoint = new Uri("http://localhost:5341/ingest/otlp/v1/logs");
                        otlpOptions.Protocol = OtlpExportProtocol.HttpProtobuf;
                    });
                    options.IncludeScopes = true;
                    options.IncludeFormattedMessage = true;
                });

                // builder.AddSeq("http://localhost:5341");
            });

            var logger = loggerFactory.CreateLogger<Program>();

            // Log a simple message
            logger.LogInformation("Hello from OpenTelemetry .NET Logs!");
            logger.LogInformation("This log entry should appear in both console and Seq");

            var serviceCollection = new ServiceCollection();

            serviceCollection.AddTransient<ClassA>();
            serviceCollection.AddTransient<ClassB>();

            var serviceProvider = serviceCollection.BuildServiceProvider();

            try
            {
                logger.LogInformation("Application started - this should appear in both console and Seq");

                // Test connectivity to Seq
                using (var httpClient = new HttpClient())
                {
                    try
                    {
                        var response = await httpClient.GetAsync("http://localhost:5341/api");
                        logger.LogInformation("Seq API connectivity test: {StatusCode}", response.StatusCode);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Failed to connect to Seq API at http://localhost:5341");
                    }
                }

                // Create a span for the main work
                using var activity = ActivitySource.StartActivity("MainWork");
                activity?.SetTag("operation", "main-processing");

                logger.LogInformation("Starting main work processing");

                var classA = serviceProvider.GetRequiredService<ClassA>();
                classA.DoWork(logger);

                using (ActivitySource.StartActivity("IntermediateWork"))
                {
                    logger.LogInformation("Continuing with intermediate work");
                }

                var classB = serviceProvider.GetRequiredService<ClassB>();
                classB.DoWork(logger);

                logger.LogInformation("Application completed successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Application failed with error");
            }
            finally
            {
                await Task.Delay(2000); // Give more time for async exports
                ActivitySource.Dispose();
            }
        }
    }
}
