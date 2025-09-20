using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace OpenTelemetryConsoleLogger
{
    public class ClassA
    {
        private static readonly ActivitySource ActivitySource = new("OpenTelemetryConsoleLogger");

        public void DoWork(ILogger logger)
        {
            using var activity = ActivitySource.StartActivity("ClassA_DoWork");
            var traceId = Activity.Current?.TraceId.ToString() ?? "N/A";
            var spanId = Activity.Current?.SpanId.ToString() ?? "N/A";
            
            System.Console.WriteLine("ClassA: Doing work. TraceId: {0}, SpanId: {1}", traceId, spanId);

            logger.LogWarning("ClassA: Doing work. TraceId: {TraceId}, SpanId: {SpanId}", traceId, spanId);
            
            // Simulate some work
            Thread.Sleep(100);
            
            logger.LogCritical("ClassA: Work completed");
        }
    }
}
