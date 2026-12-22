using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGIAA.Application.Exceptions;

namespace SGIAA.Api.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            AutenticacaoException => (StatusCodes.Status401Unauthorized, "Falha de autenticação"),
            NaoEncontradoException => (StatusCodes.Status404NotFound, "Não encontrado"),
            ConflitoException => (StatusCodes.Status409Conflict, "Conflito"),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Conflito"),
            ValidacaoException => (StatusCodes.Status400BadRequest, "Dados inválidos"),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno do servidor")
        };

        _logger.LogError(exception, "Erro não tratado: {Message}", exception.Message);

        httpContext.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = status == StatusCodes.Status500InternalServerError
                ? null
                : exception is DbUpdateConcurrencyException
                    ? "O registro foi alterado por outra operação. Recarregue os dados e tente novamente."
                    : exception.Message,
            Instance = httpContext.Request.Path,
        };

        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true;
    }
}
