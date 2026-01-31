using ApiTemplate.Borders.Shared;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Trace;

namespace ApiTemplate.Application;

public class TraceableLogger<T>(ILogger<T> logger, Tracer tracer) : ITraceableLogger<T>
{
    public class Scope(ILogger logger, TelemetrySpan span, IDisposable scope) : ITraceableLogger.IScope
    {
        private bool disposed;

        public TelemetrySpan Span   => span;

        ~Scope() => this.Dispose(disposing: false);

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    span.Dispose();
                    scope.Dispose();
                }

                this.disposed = true;
            }
        }

        void IDisposable.Dispose()
        {
            this.Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            logger.Log(logLevel, eventId, state, exception, formatter);

        public bool IsEnabled(LogLevel logLevel) =>
            logger.IsEnabled(logLevel);

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => throw new NotImplementedException();
    }

    public ITraceableLogger.IScope BeginScope(
        string             name,
        SpanKind           kind              = SpanKind.Internal,
        in SpanContext     parentContext     = default,
        SpanAttributes?    initialAttributes = default,
        IEnumerable<Link>? links             = default,
        DateTimeOffset     startTime         = default
    ) => new Scope(logger, tracer.StartActiveSpan(name, kind, parentContext, initialAttributes, links, startTime), logger.BeginScope(name)!);
}
