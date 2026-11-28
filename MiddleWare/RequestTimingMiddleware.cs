using system.Diagnostics;
public class RequestTimigMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimigMiddleware> _logger;
    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimigMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        var StopWatch= Stopwatch.StartNew();
        await _next(context);
        StopWatch.Stop();

        var elapsedmillisecond = StopWatch.EllapsedMilliseconds;
        var logLevel = elapsedmillisecond > 1000 ? LogLevel.Warning : LogLevel.Information;
        _logger.Log(
          logLevel,
                "{Method} {Path} -> {StatusCode} in {ElapsedMilliseconds}ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                elapsedMilliseconds
         )
    }

}