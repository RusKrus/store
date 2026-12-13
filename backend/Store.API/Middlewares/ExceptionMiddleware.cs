using System.Text.Json;
using Application.Common.Errors;
using Store.API.Contracts.Response;

namespace Store.Api.Middlewares;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IWebHostEnvironment env)
{
  public async Task InvokeAsync(HttpContext context)
  {
    try
    {
      await next(context);
    }
    catch (AppException ex)
    {
      logger.LogWarning(ex, ex.Message);
      await HandleAppException(context, ex);
    }
    catch (Exception ex)
    {
      logger.LogError(ex, ex.Message);
      await HandleServerErrorException(context, ex);
    }
  }

  private async Task HandleServerErrorException(HttpContext context, Exception exception)
  {
    context.Response.StatusCode = 500;
    context.Response.ContentType = "application/json";

    string response;

    if (env.IsDevelopment())
    {
      var messageLines = exception.Message
        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
      var stackTraceLines = exception.StackTrace
        ?.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    
      response = JsonSerializer.Serialize(new ErrorResponseWithSeveralMessages(messageLines, stackTraceLines));
    }
    else
    {
      response = JsonSerializer.Serialize(new ErrorResponse("Internal server error"));
    }

    await context.Response.WriteAsync(response);
  }

  private async Task HandleAppException(HttpContext context, AppException ex)
  {
    context.Response.StatusCode = ex.StatusCode;
    context.Response.ContentType = "application/json";
    var response = new { error = ex.Message };
    await context.Response.WriteAsync(JsonSerializer.Serialize(response));
  }
}