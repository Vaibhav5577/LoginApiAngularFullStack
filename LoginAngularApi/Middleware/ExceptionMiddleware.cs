using LoginAngularApi.Middleware.Exceptions;
using LoginAngularApi.Models.Common;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace LoginAngularApi.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context,Exception exception)
        {
            var response = new ErrorResponse();

            switch (exception)
            {
                case ValidationException:
                    context.Response.StatusCode = 400;
                    response.Message = exception.Message;
                    break;

                case UnauthorizedException:
                    context.Response.StatusCode = 401;
                    response.Message = exception.Message;
                    break;

                case NotFoundException:
                    context.Response.StatusCode = 404;
                    response.Message = exception.Message;
                    break;

                case ConflictException:
                    context.Response.StatusCode = 409;
                    response.Message = exception.Message;
                    break;

                default:
                    context.Response.StatusCode = 500;
                    response.Message =
                        "Internal Server Error";
                    break;
            }

            response.StatusCode = context.Response.StatusCode;

            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
