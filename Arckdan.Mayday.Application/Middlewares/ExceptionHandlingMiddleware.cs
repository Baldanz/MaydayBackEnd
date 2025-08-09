using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace Arckdan.Mayday.Application.Middlewares;

public class ExceptionHandlingMiddleware
{
    #region attributes

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    #endregion

    #region constructors

    /// <summary>
    /// ExceptionHandlingMiddleware class constructor
    /// </summary>
    /// <param name="next">completion o request process</param>
    /// <param name="logger">exception log intercepted in http pipeline treatment</param>
    public ExceptionHandlingMiddleware(RequestDelegate next, 
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    #endregion

    #region methods

    /// <summary>
    /// Middleware to handle exceptions in the HTTP pipeline.
    /// </summary>
    /// <param name="context">context for http request</param>
    /// <returns>returns the exception validation in hadlers</returns>
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            var erros = ex.Errors.Select(e => new
            {
                Campo = e.PropertyName,
                Erro = e.ErrorMessage
            });

            var resposta = new { Erros = erros };

            await context.Response.WriteAsync(JsonSerializer.Serialize(resposta));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro interno não tratado.");
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await context.Response.WriteAsJsonAsync(new { Erro = "Erro interno inesperado." });
        }
    }

    #endregion
}