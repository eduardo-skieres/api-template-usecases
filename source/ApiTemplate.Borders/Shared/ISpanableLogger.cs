using Microsoft.Extensions.Logging;
using OpenTelemetry.Trace;

namespace ApiTemplate.Borders.Shared;

public interface ITraceableLogger
{
    public interface IScope : ILogger, IDisposable
    {
        public TelemetrySpan Span { get; }
    }
}

public interface ITraceableLogger<out T> : ITraceableLogger
{
    public IScope BeginScope(
        string             name,
        SpanKind           kind              = SpanKind.Internal,
        in SpanContext     parentContext     = default,
        SpanAttributes?    initialAttributes = default,
        IEnumerable<Link>? links             = default,
        DateTimeOffset     startTime         = default
    );
}
