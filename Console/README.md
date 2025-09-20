# OpenTelemetry Console Application with Seq Integration

This console application demonstrates logging in OpenTelemetry format with:
- Dependency Injection
- OpenTelemetry Logging and Tracing
- Unique Trace and Span IDs for each class
- Multiple exporters (Console and Seq)

## Features

- **Dependency Injection**: Uses Microsoft.Extensions.DependencyInjection
- **OpenTelemetry Tracing**: Each class operation creates its own span with unique Span ID
- **OpenTelemetry Logging**: Structured logging with trace correlation
- **Multiple Exporters**: 
  - Console exporter for immediate visibility
  - Seq exporter via OTLP for advanced log analysis
  - Standard Seq logging integration

## Prerequisites

### For Seq Integration

1. **Install Seq**: Download and install Seq from [https://datalust.co/seq](https://datalust.co/seq)
2. **Start Seq**: Run Seq locally (default: http://localhost:5341)
3. **Optional**: Configure API key in Program.cs if authentication is required

## Configuration

### Seq Endpoints
- **Traces**: `http://localhost:5341/ingest/otlp/v1/traces`
- **Logs**: `http://localhost:5341/ingest/otlp/v1/logs`
- **Standard Logging**: `http://localhost:5341`

### Customization
- Update the Seq URL in `Program.cs` if using a different Seq instance
- Add API key in the `X-Seq-ApiKey` header if authentication is required
- Modify log levels and resource information as needed

## Running the Application

```bash
dotnet run
```

## Output

The application will output logs to:
1. **Console**: Immediate feedback with trace and span information
2. **Seq**: Structured logs with full OpenTelemetry context for analysis

## Example Log Output

```
info: OpenTelemetryConsoleLogger.Program[0]
      Application started
info: OpenTelemetryConsoleLogger.ClassA[0]
      ClassA: Doing work. TraceId: 1234567890abcdef1234567890abcdef, SpanId: 1234567890abcdef
info: OpenTelemetryConsoleLogger.ClassA[0]
      ClassA: Work completed
info: OpenTelemetryConsoleLogger.ClassB[0]
      ClassB: Doing work. TraceId: 1234567890abcdef1234567890abcdef, SpanId: abcdef1234567890
info: OpenTelemetryConsoleLogger.ClassB[0]
      ClassB: Work completed
```

## Key Components

- **ActivitySource**: Creates activities for tracing
- **ILogger**: Standard .NET logging with OpenTelemetry integration
- **ClassA & ClassB**: Demonstrate separate spans with unique IDs
- **Dependency Injection**: Clean separation of concerns

## Packages Used

- Microsoft.Extensions.DependencyInjection
- Microsoft.Extensions.Logging
- Microsoft.Extensions.Logging.Console
- OpenTelemetry
- OpenTelemetry.Extensions.Hosting
- OpenTelemetry.Exporter.Console
- OpenTelemetry.Exporter.OpenTelemetryProtocol
- Seq.Extensions.Logging
