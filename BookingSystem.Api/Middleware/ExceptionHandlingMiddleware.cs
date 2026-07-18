using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace BookingSystem.Api.Middleware
{
    // Middleware to convert exceptions into ProblemDetails responses
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Default to 500
            var code = HttpStatusCode.InternalServerError;
            var title = "An unexpected error occurred.";

            // Map known exception types to status codes
            if (exception is BookingSystem.Api.Exceptions.NotFoundException) code = HttpStatusCode.NotFound;
            else if (exception is BookingSystem.Api.Exceptions.ConflictException) code = HttpStatusCode.Conflict;
            else if (exception is BookingSystem.Api.Exceptions.UnauthorizedException) code = HttpStatusCode.Unauthorized;

            var problem = new
            {
                type = "about:blank",
                title = title,
                status = (int)code,
                detail = exception.Message
            };

            var result = JsonSerializer.Serialize(problem);
            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = (int)code;
            return context.Response.WriteAsync(result);
        }
    }
}
