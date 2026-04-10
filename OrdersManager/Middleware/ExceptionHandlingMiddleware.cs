using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc;
using OrdersManager.Application.Exceptions;
using System.Collections.Generic;

namespace OrdersManager.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IHostEnvironment _env;
        private readonly JsonSerializerOptions _jsonOptions;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env, IOptions<JsonOptions> jsonOptions)
        {
            _next = next;
            _logger = logger;
            _env = env;
            _jsonOptions = jsonOptions?.Value?.JsonSerializerOptions ?? new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var traceId = context.TraceIdentifier;
                var path = context.Request?.Path.Value;
                var method = context.Request?.Method;

                int statusCode = (int)HttpStatusCode.InternalServerError;
                string errorCode = "InternalError";
                object? extra = null;

                switch (ex)
                {
                    case OrderNotFoundException notFound:
                        statusCode = StatusCodes.Status404NotFound;
                        errorCode = notFound.ErrorCode;
                        extra = new { orderId = notFound.OrderId };
                        break;
                    case OrderValidationException validation:
                        statusCode = StatusCodes.Status400BadRequest;
                        errorCode = validation.ErrorCode;
                        extra = new { errors = validation.Errors };
                        break;
                    case OrderCreationException creation:
                        statusCode = StatusCodes.Status500InternalServerError;
                        errorCode = creation.ErrorCode;
                        break;
                    case OrderRetrievalException retrieval:
                        statusCode = StatusCodes.Status500InternalServerError;
                        errorCode = retrieval.ErrorCode;
                        break;
                    case OrderException orderEx:
                        statusCode = StatusCodes.Status500InternalServerError;
                        errorCode = orderEx.ErrorCode;
                        break;
                }

                _logger.LogError(ex, "{ErrorCode}: Unhandled exception for {Method} {Path} (TraceId: {TraceId})", errorCode, method, path, traceId);

                await HandleExceptionAsync(context, ex, statusCode, errorCode, extra);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex, int statusCode, string errorCode, object? extra)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var includeStack = _env.IsDevelopment();

            var errorPayload = BuildErrorPayload(context, ex, includeStack, errorCode, extra);

            var result = JsonSerializer.Serialize(errorPayload, _jsonOptions);
            await context.Response.WriteAsync(result);
        }

        private static object BuildErrorPayload(HttpContext context, Exception ex, bool includeStack, string errorCode, object? extra)
        {
            object? BuildInner(Exception? e)
            {
                if (e == null) return null;
                var list = new List<object>();
                var ie = e.InnerException;
                while (ie != null)
                {
                    list.Add(new
                    {
                        type = ie.GetType().FullName,
                        message = ie.Message,
                        stackTrace = includeStack ? ie.StackTrace : null
                    });
                    ie = ie.InnerException;
                }
                return list.Count > 0 ? list : null;
            }

            return new
            {
                traceId = context.TraceIdentifier,
                path = context.Request?.Path.Value,
                method = context.Request?.Method,
                error = new
                {
                    code = errorCode,
                    type = ex.GetType().FullName,
                    message = ex.Message,
                    stackTrace = includeStack ? ex.StackTrace : null,
                    innerExceptions = BuildInner(ex),
                    details = extra
                }
            };
        }
    }
}
