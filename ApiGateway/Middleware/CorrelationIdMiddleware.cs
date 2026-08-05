using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Serilog.Context;

namespace ApiGateway.Middleware
{
    public class CorrelationIdMiddleware
    {
        private const string CORRELATIONIDHEADER = "x-correlation-id";
        public readonly RequestDelegate _next;
        public readonly ILogger<CorrelationIdMiddleware> _logger;
        public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
        {
            _logger = logger;
            _next = next;            
        }

        public async Task Invoke(HttpContext context)
        {
            // Generate if not present
            if(!context.Request.Headers.TryGetValue(CORRELATIONIDHEADER, out var correlationId))
            {
                correlationId = Guid.NewGuid().ToString();
                context.Request.Headers[CORRELATIONIDHEADER] = correlationId;
            }

            context.Request.Headers[CORRELATIONIDHEADER] = correlationId;

            // Log for visibility
            using(LogContext.PushProperty("CorrelationId", correlationId))
            {
                _logger.LogInformation($"Correlation Id set: {correlationId}");
                await _next(context);
            }
        }
    }
}