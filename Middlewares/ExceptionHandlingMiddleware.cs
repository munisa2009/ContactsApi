using System.Net;
using System.Text.Json;
using ContactsApi.Exceptions;

namespace ContactsApi.Middleware
{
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
                await _next(context); // Pass control to next middleware
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            int statusCode = (int)HttpStatusCode.InternalServerError;
            string message = "An unexpected error occurred.";
            string type = "https://httpstatuses.com/500";

            switch (exception)
            {
                case CustomNotFoundException notFound:
                    statusCode = notFound.StatusCode;
                    message = notFound.Message;
                    type = "https://httpstatuses.com/404";
                    break;

                case CustomConflictException conflict:
                    statusCode = conflict.StatusCode;
                    message = conflict.Message;
                    type = "https://httpstatuses.com/409";
                    break;

                case CustomBadRequestException badRequest:
                    statusCode = badRequest.StatusCode;
                    message = badRequest.Message;
                    type = "https://httpstatuses.com/400";
                    break;

                // You can add more custom exceptions here
            }

            var result = JsonSerializer.Serialize(new
            {
                status = statusCode,
                title = message,
                type
            });

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            return context.Response.WriteAsync(result);
        }
    }
}
