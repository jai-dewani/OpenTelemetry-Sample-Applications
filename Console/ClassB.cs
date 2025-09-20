using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace OpenTelemetryConsoleLogger
{
    public class ClassB
    {
        private static readonly ActivitySource ActivitySource = new("OpenTelemetryConsoleLogger");

        public void DoWork(ILogger logger)
        {
            using var activity = ActivitySource.StartActivity("ClassB_DoWork");
            var traceId = Activity.Current?.TraceId.ToString() ?? "N/A";
            var spanId = Activity.Current?.SpanId.ToString() ?? "N/A";
            
            System.Console.WriteLine("ClassB: Doing work. TraceId: {0}, SpanId: {1}", traceId, spanId);

            logger.LogWarning("ClassB: Doing work. TraceId: {TraceId}, SpanId: {SpanId}", traceId, spanId);
            
            // Simulate some work
            Thread.Sleep(150);
            
            logger.LogError("ClassB: Work completed");
        }
    }
}
